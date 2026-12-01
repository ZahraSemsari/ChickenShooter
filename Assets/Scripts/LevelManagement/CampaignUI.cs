using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

[RequireComponent(typeof(SceneFlow))]
public sealed class CampaignUI : MonoBehaviour
{
    private SceneFlow flow;
    private RectTransform root;
    private Font font;
    private GameObject menu, hud, pause, defeat, victory, bossPanel;
    private Text stats, bossLabel, notice, finalScore;
    private Image food, bossHealth;
    private readonly Image[] lifeIcons = new Image[3];
    private int score, lives, bombs, round, power, foodCount;

    private void Start()
    {
        flow = GetComponent<SceneFlow>();
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var canvas = new GameObject("Campaign screen", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas.transform.SetParent(transform, false);
        canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvas.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        root = (RectTransform)canvas.transform;
        var events = new GameObject("Menu input", typeof(EventSystem));
        events.transform.SetParent(transform, false);
        events.AddComponent<InputSystemUIInputModule>().AssignDefaultActions();

        if (flow.Level == null)
        {
            menu = Panel("Main menu", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(420, 405)).gameObject;
            Label(menu.transform, "Chicken Shooter", 0, 154, 36);
            Label(menu.transform, "WASD / arrows   |   Space fire   |   X bomb", 0, 109, 16);
            Button(menu, "New Game", 57, flow.NewGame);
            Button(menu, "Continue", 4, flow.ContinueGame).interactable = flow.CanContinue;
            Label(menu.transform, "Master volume", 0, -51, 19);
            AddVolume(menu.transform);
            Button(menu, "Exit", -143, Exit);
            return;
        }

        hud = Panel("HUD", new Vector2(0.5f, 1), new Vector2(0, -48), new Vector2(810, 72)).gameObject;
        stats = Label(hud.transform, "", 0, 14, 23);
        var ship = FindAnyObjectByType<PlayerCombat>().GetComponent<SpriteRenderer>().sprite;
        for (int i = 0; i < lifeIcons.Length; i++)
        {
            var icon = Rect(hud.transform, "Life " + (i + 1), Vector2.one * 0.5f,
                new Vector2(-352 + i * 28, -18), new Vector2(24, 20)).gameObject.AddComponent<Image>();
            icon.sprite = ship;
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            lifeIcons[i] = icon;
        }
        food = Bar(hud, -18, 240, new Color(1, 0.65f, 0.25f));
        Label(hud.transform, "Food", -162, -18, 15);
        bossPanel = Panel("Boss health", new Vector2(0.5f, 1), new Vector2(0, -121), new Vector2(540, 58)).gameObject;
        bossLabel = Label(bossPanel.transform, "", 0, 12, 18);
        bossHealth = Bar(bossPanel, -14, 480, new Color(1, 0.26f, 0.4f));
        notice = Label(root, "", 0, 95, 38);
        pause = Modal("Paused", out _);
        Button(pause, "Resume", 2, flow.TogglePause);
        Button(pause, "Main Menu", -59, flow.MainMenu);
        defeat = Modal("Game Over", out _);
        Button(defeat, "Retry Round 1", 2, flow.Retry);
        Button(defeat, "Main Menu", -59, flow.MainMenu);
        victory = Modal("Victory", out finalScore);
        Button(victory, "Main Menu", -59, flow.MainMenu);
        var game = GameManager.Instance;
        score = game.Score; lives = game.Lives; bombs = game.Bombs; power = game.WeaponPowerLevel;
        round = game.CurrentRoundNumber; foodCount = game.Food;
        GameEvents.ScoreChanged += OnScore;
        GameEvents.LivesChanged += OnLives;
        GameEvents.BombsChanged += OnBombs;
        GameEvents.RoundChanged += OnRound;
        GameEvents.WeaponLevelChanged += OnPower;
        GameEvents.FoodChanged += OnFood;
        Refresh();
        Update();
    }

    private void OnDestroy()
    {
        GameEvents.ScoreChanged -= OnScore; GameEvents.LivesChanged -= OnLives;
        GameEvents.BombsChanged -= OnBombs; GameEvents.RoundChanged -= OnRound;
        GameEvents.WeaponLevelChanged -= OnPower; GameEvents.FoodChanged -= OnFood;
    }

    private void OnScore(int value) { score = value; Refresh(); }
    private void OnLives(int value) { lives = value; Refresh(); }
    private void OnBombs(int value) { bombs = value; Refresh(); }
    private void OnRound(int value) { round = value; Refresh(); }
    private void OnPower(int value) { power = value; Refresh(); }
    private void OnFood(int value) { foodCount = value; Refresh(); }
    private void Refresh()
    {
        stats.text = $"Level {flow.Level.LevelNumber}  |  Round {round}/{flow.Level.Waves.Length}     Lives {lives}     Score {score}     Bombs {bombs}     Power {power}";
        for (int i = 0; i < lifeIcons.Length; i++)
            lifeIcons[i].color = i < lives ? Color.white : new Color(1, 1, 1, 0.15f);
        food.rectTransform.localScale = new Vector3(foodCount / (float)GameManager.FoodGoal, 1, 1);
    }

    private void Update()
    {
        if (hud == null) return;
        pause.SetActive(flow.Paused); defeat.SetActive(flow.Defeated); victory.SetActive(flow.Victory);
        bossPanel.SetActive(flow.Boss != null);
        if (flow.Boss != null)
        {
            bossLabel.text = $"{flow.Boss.BossName}  |  {flow.Boss.State}";
            bossHealth.rectTransform.localScale = new Vector3(flow.Boss.Health / flow.Boss.MaxHealth, 1, 1);
        }
        notice.text = flow.Message ?? "";
        finalScore.text = $"Final score  {score}";
    }

    private RectTransform Rect(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var r = new GameObject(name, typeof(RectTransform)).GetComponent<RectTransform>();
        r.SetParent(parent, false);
        r.anchorMin = r.anchorMax = anchor;
        r.anchoredPosition = position;
        r.sizeDelta = size;
        return r;
    }

    private RectTransform Panel(string name, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var r = Rect(root, name, anchor, position, size);
        r.gameObject.AddComponent<Image>().color = new Color(0.025f, 0.065f, 0.13f, 0.96f);
        return r;
    }

    private Text Label(Transform parent, string value, float x, float y, int size)
    {
        var r = Rect(parent, "Label", new Vector2(0.5f, 0.5f), new Vector2(x, y), new Vector2(800, 45));
        var text = r.gameObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = new Color(0.92f, 0.96f, 1);
        text.raycastTarget = false;
        text.text = value;
        return text;
    }

    private Button Button(Component panel, string title, float y, Action click) => Button(panel.gameObject, title, y, click);
    private Button Button(GameObject panel, string title, float y, Action click)
    {
        var r = Rect(panel.transform, title, Vector2.one * 0.5f, Vector2.up * y, new Vector2(265, 44));
        var image = r.gameObject.AddComponent<Image>();
        image.color = new Color(0.15f, 0.39f, 0.58f);
        var button = r.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(() => click());
        Label(r, title, 0, 0, 20);
        return button;
    }

    private Image Bar(GameObject panel, float y, float width, Color color)
    {
        var track = Rect(panel.transform, "Meter", Vector2.one * 0.5f, Vector2.up * y, new Vector2(width, 12));
        track.gameObject.AddComponent<Image>().color = new Color(0.16f, 0.23f, 0.32f);
        var fill = Rect(track, "Fill", new Vector2(0, 0.5f), Vector2.zero, new Vector2(width, 12));
        fill.pivot = new Vector2(0, 0.5f);
        var image = fill.gameObject.AddComponent<Image>();
        image.color = color;
        return image;
    }

    private GameObject Modal(string title, out Text subtitle)
    {
        var panel = Panel(title, Vector2.one * 0.5f, Vector2.zero, new Vector2(400, 260));
        Label(panel, title, 0, 87, 32);
        subtitle = Label(panel, "", 0, 43, 20);
        return panel.gameObject;
    }

    private static void Exit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }

    private void AddVolume(Component panel)
    {
        var track = Rect(panel.transform, "Master Volume", Vector2.one * 0.5f, Vector2.down * 86, new Vector2(250, 20));
        track.gameObject.AddComponent<Image>().color = new Color(0.18f, 0.28f, 0.39f);
        var area = Rect(track, "Handle area", Vector2.one * 0.5f, Vector2.zero, new Vector2(230, 20));
        var handle = Rect(area, "Handle", Vector2.one * 0.5f, Vector2.zero, new Vector2(20, 26));
        var image = handle.gameObject.AddComponent<Image>();
        image.color = new Color(0.42f, 0.85f, 1);
        var slider = track.gameObject.AddComponent<Slider>();
        slider.handleRect = handle;
        slider.targetGraphic = image;
        slider.value = GamePresentation.Volume;
        slider.onValueChanged.AddListener(GamePresentation.SetVolume);
    }
}

