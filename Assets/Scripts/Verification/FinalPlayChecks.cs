#if UNITY_EDITOR
using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class FinalPlayChecks : MonoBehaviour
{
    private bool failed;
    private float deadline;
    private int count;
    private static string testCheckpoint;

    public static void Launch(string file)
    {
        Application.runInBackground = true;
        EditorApplication.isPaused = false;
        Debug.Log("HW3_PLAY_STARTED");
        RunCheckpoint.TestPath = file;
        testCheckpoint = file;
        var host = new GameObject("HW3 Play Mode tests");
        DontDestroyOnLoad(host);
        host.AddComponent<FinalPlayChecks>();
    }

    private void Awake()
    {
        deadline = Time.realtimeSinceStartup + 130;
        Application.logMessageReceived += Observe;
    }

    private void OnDestroy() => Application.logMessageReceived -= Observe;
    private void Observe(string message, string trace, LogType type)
    {
        if (trace.Contains("UnityEditor.Search.SearchDatabase")) return;
        if (type is LogType.Error or LogType.Exception or LogType.Assert) failed = true;
    }

    private void Update()
    {
        if (Time.realtimeSinceStartup > deadline)
        {
            Debug.LogError("HW3_PLAY_TIMEOUT");
            EditorApplication.Exit(1);
        }
    }

    private void Check(bool ok, string name)
    {
        count++;
        failed |= !ok;
        Debug.Log((ok ? "HW3_PASS " : "HW3_FAIL ") + name);
    }

    private static SceneFlow Flow() => FindAnyObjectByType<SceneFlow>();
    private static Button Button(string name) => FindObjectsByType<Button>().Single(b => b.name == name);

    private IEnumerator Start()
    {
        yield return null;
        yield return null;
        Check(SceneManager.GetActiveScene().name == "MainMenu" && !Button("Continue").interactable, "Menu and missing-save Continue");
        var slider = FindAnyObjectByType<Slider>();
        float initialVolume = GamePresentation.Volume;
        slider.value = 0.27f;
        Check(Mathf.Abs(GamePresentation.Volume - 0.27f) < 0.01f, "Volume slider updates saved master setting");
        slider.value = initialVolume;
        Button("New Game").onClick.Invoke();

        yield return new WaitUntil(() => SceneManager.GetActiveScene().name == "Level1");
        yield return null;
        yield return null;
        var game = GameManager.Instance;
        var player = FindAnyObjectByType<PlayerCombat>();
        var pool = FindAnyObjectByType<PoolService>();
        var waves = FindAnyObjectByType<WaveController>();
        var settings = Instantiate(InputSystem.settings);
        settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings = settings;
        var keyboard = InputSystem.AddDevice<Keyboard>();
        yield return null;
        Check(FindObjectsByType<AudioSource>().Any(a => a.loop && a.clip == game.CurrentLevelData.BackgroundMusic) &&
            GameObject.Find("Ship exhaust").TryGetComponent<ParticleSystem>(out _) &&
            GameObject.Find("Near stars") != null && GameObject.Find("Distant stars") != null,
            "Stage music, exhaust and both parallax layers connected");
        var originalPosition = player.transform.position;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D, Key.Space));
        InputSystem.Update();
        yield return new WaitForSeconds(0.78f);
        Check(player.transform.position.x > originalPosition.x + 0.5f, $"Movement from synthetic D ({player.transform.position.x:F2})");
        Check(FindObjectsByType<PlayerProjectile>().Length > 1, "Held Space fires repeated volleys");
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        yield return null;

        pool.Rent(waves.GiftPrefab, player.transform.position);
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        Check(game.WeaponPowerLevel == 2, "Trigger weapon upgrade");
        pool.ReturnAll();
        int scoreBeforeFood = game.Score;
        var item = pool.Rent(waves.FoodPrefab, player.transform.position);
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        Check(game.Food == 1 && game.Score == scoreBeforeFood + 25 && !item.IsRented, "Food collision and pooling");
        for (int i = 1; i < GameManager.FoodGoal; i++) game.CollectFood(25);
        Check(game.Food == 0 && game.Bombs == 3, "Food meter grants bomb");
        pool.Rent(waves.EggPrefab, player.transform.position, go => go.GetComponent<EggProjectile>().Initialize(pool, 0));
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        Check(game.Lives == 2 && game.WeaponPowerLevel == 1 && player.Invulnerable && !player.ReceiveHit(), "Egg hit, downgrade and invulnerability");
        yield return null;
        Check(GameObject.Find("Life 1").GetComponent<Image>().color.a == 1 &&
            GameObject.Find("Life 3").GetComponent<Image>().color.a < 0.5f, "HUD life icons update after damage");
        Flow().TogglePause();
        yield return null;
        Check(Time.timeScale == 0 && Button("Resume") != null, "Pause overlay");
        Button("Resume").onClick.Invoke();
        Check(Time.timeScale == 1, "Resume button");
        var levels = Enumerable.Range(1, 3).Select(n => AssetDatabase.LoadAssetAtPath<LevelDataSO>($"Assets/ScriptableObjects/Levels/Level{n}_Data.asset")).ToArray();
        var checkpoint = game.Capture();
        checkpoint.round = 2;
        checkpoint.food = 4;
        checkpoint.weapon = 2;
        Check(RunCheckpoint.Write(checkpoint), "Isolated checkpoint write");
        Flow().MainMenu();
        yield return new WaitUntil(() => SceneManager.GetActiveScene().name == "MainMenu");
        yield return null;
        Check(Button("Continue").interactable, "Continue enabled");
        Button("Continue").onClick.Invoke();
        yield return new WaitUntil(() => SceneManager.GetActiveScene().name == "Level1");
        yield return null;
        Check(game.CurrentRoundNumber == 3 && game.Lives == 2 && game.WeaponPowerLevel == 2 && game.Food == 4 &&
            game.Score == checkpoint.score && game.Bombs == checkpoint.bombs, "Continue restores every statistic and round");
        game.TryLoseLife();
        game.TryLoseLife();
        yield return null;
        Check(Flow().Defeated && Time.timeScale == 0 && RunCheckpoint.TryRead(levels, out var retry) && retry.round == 0 && retry.lives == 3, "Game Over immediately writes retry checkpoint");
        Button("Retry Round 1").onClick.Invoke();
        yield return new WaitUntil(() => !Flow().Defeated && GameManager.Instance.Lives == 3);
        yield return null;
        Check(game.CurrentRoundNumber == 1 && game.Lives == 3, "Retry in current stage");
        Flow().MainMenu();
        yield return new WaitUntil(() => SceneManager.GetActiveScene().name == "MainMenu");
        yield return null;
        Button("New Game").onClick.Invoke();
        yield return new WaitUntil(() => SceneManager.GetActiveScene().name == "Level1");
        yield return null;
        Check(game.Score == 0 && game.Food == 0 && game.Lives == 3 && game.Bombs == 2, "New Game resets run");
        game.CollectFood(25);
        game.UpgradeWeapon();
        RunCheckpoint outgoing = game.Capture();
        int stageStarts = 1;
        GameEvents.RoundChanged += RecordRound;
        void RecordRound(int _) => stageStarts++;
        Time.timeScale = 6;
        for (int stage = 1; stage <= 3; stage++)
        {
            yield return new WaitUntil(() => SceneManager.GetActiveScene().name == "Level" + stage);
            Time.timeScale = 6;
            var flow = Flow();
            Check(game.Lives == outgoing.lives && game.Score == outgoing.score && game.Bombs == outgoing.bombs &&
                game.WeaponPowerLevel == outgoing.weapon && game.Food == outgoing.food, "Stats persist at stage start " + stage);
            while (flow.Boss == null)
            {
                foreach (var target in FindObjectsByType<HealthTarget>()) target.Damage(float.MaxValue);
                yield return null;
            }
            var boss = flow.Boss;
            Check(RunCheckpoint.TryRead(levels, out var auto) && auto.level == stage &&
                auto.round == levels[stage - 1].Waves.Length - 1, "Automatic round checkpoint " + stage);
            Check(game.CurrentRoundNumber == levels[stage - 1].Waves.Length, "Boss gate after last ordinary wave " + stage);
            var combat = FindAnyObjectByType<PlayerCombat>();
            typeof(PlayerCombat).GetField("invulnerableUntil", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(combat, Time.time + 60);
            yield return new WaitUntil(() => boss.State == StageBoss.Phase.Barrage);
            yield return new WaitUntil(() => FindObjectsByType<EggProjectile>().Length > 0);
            yield return new WaitUntil(() => boss.State == StageBoss.Phase.Dive);
            Check(flow.Boss == boss && boss.Alive, "Barrage projectiles and dive " + stage);
            game.AddBombs(1);
            float health = boss.Health;
            Check(combat.UseBomb() && Mathf.Abs(health - boss.Health - boss.MaxHealth * 0.18f) < 0.01f && FindObjectsByType<EggProjectile>().Length == 0,
                "Boss bomb percentage and egg clear " + stage);
            boss.Damage(boss.Health - boss.MaxHealth * 0.29f);
            yield return new WaitUntil(() => boss.State == StageBoss.Phase.Enraged);
            yield return new WaitUntil(() => FindObjectsByType<ChickenController>().Length > 0);
            Check(boss.Alive && flow.Boss == boss, "Rage and minions " + stage);
            game.AddBombs(1);
            combat.UseBomb();
            Check(FindObjectsByType<ChickenController>().Length == 0, "Bomb clears summoned chickens " + stage);
            boss.Damage(float.MaxValue);
            if (stage < 3)
            {
                yield return new WaitUntil(() => flow.Message != null);
                outgoing = game.Capture();
            }
            else
            {
                yield return new WaitUntil(() => flow.Victory);
                yield return null;
            }
        }

        GameEvents.RoundChanged -= RecordRound;
        Check(stageStarts == 22, "All 22 round starts");
        Check(game.Score >= 3000 && Flow().Victory && !RunCheckpoint.TryRead(levels, out _) && Button("Main Menu") != null, "Victory, persistent score and checkpoint reset");
        File.WriteAllText(testCheckpoint, "{ incomplete json");
        Check(!RunCheckpoint.TryRead(levels, out _), "Malformed JSON rejected");
        var invalid = new RunCheckpoint { version = 99 };
        RunCheckpoint.Write(invalid);
        Check(!RunCheckpoint.TryRead(levels, out _), "Invalid checkpoint rejected");
        RunCheckpoint.Clear();
        InputSystem.RemoveDevice(keyboard);
        Time.timeScale = 1;
        Debug.Log($"HW3_PLAY_{(failed ? "FAIL" : "PASS")} checks={count}");
        EditorApplication.Exit(failed ? 1 : 0);
    }
}
#endif
