using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public sealed class SceneFlow : MonoBehaviour
{
    [SerializeField] private LevelDataSO[] levels;
    [SerializeField] private LevelDataSO level;
    private static RunCheckpoint pending;
    private GameManager game;
    private PlayerCombat player;
    private PoolService pool;
    private bool ending;
    public StageBoss Boss { get; private set; }
    public bool Paused { get; private set; }
    public bool Defeated { get; private set; }
    public bool Victory { get; private set; }
    public string Message { get; private set; }
    public LevelDataSO Level => level;
    public bool CanContinue => RunCheckpoint.TryRead(levels, out _);

    private void Awake()
    {
        Time.timeScale = 1;
        if (GameManager.Instance == null) new GameObject("GameManager").AddComponent<GameManager>();
        game = GameManager.Instance;
        if (level == null) return;
        if (pending != null && pending.level == level.LevelNumber) game.Restore(pending, level);
        else game.SetCurrentLevel(level);
        pending = null;
    }

    private void OnEnable() => GameEvents.LivesChanged += OnLivesChanged;
    private void OnDisable() => GameEvents.LivesChanged -= OnLivesChanged;

    private IEnumerator Start()
    {
        if (level == null) yield break;
        var waves = GetComponent<WaveController>();
        pool = GetComponent<PoolService>();
        player = FindAnyObjectByType<PlayerCombat>();
        RunCheckpoint.Write(game.Capture());
        while (game.TryGetCurrentWave(out var wave))
        {
            yield return waves.Execute(wave, pool, player.transform);
            if (Defeated) yield break;
            if (!game.TryAdvanceWave())
            {
                var item = pool.Rent(level.BossPrefab, new Vector3(0, 6), go =>
                    go.GetComponent<StageBoss>().Initialize(pool, waves, wave, player.transform));
                Boss = item.GetComponent<StageBoss>();
                yield return new WaitUntil(() => !item.IsRented);
                Boss = null;
                break;
            }

            RunCheckpoint.Write(game.Capture());
            yield return new WaitForSeconds(0.75f);
        }

        ending = true;
        EnablePlayer(false);
        pool.ReturnAll();
        int index = Array.IndexOf(levels, level);
        if (index + 1 == levels.Length)
        {
            RunCheckpoint.Clear();
            Victory = true;
            yield break;
        }

        Message = "Level complete";
        var next = levels[index + 1];
        pending = game.Capture();
        pending.level = next.LevelNumber;
        pending.round = 0;
        RunCheckpoint.Write(pending);
        yield return new WaitForSeconds(2);
        Load(next.SceneName);
    }

    private void Update()
    {
        if (level != null && !ending && !Defeated && Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            TogglePause();
    }

    public void TogglePause()
    {
        if (level == null || ending || Defeated) return;
        Paused = !Paused;
        Time.timeScale = Paused ? 0 : 1;
        EnablePlayer(!Paused);
    }

    private void EnablePlayer(bool value)
    {
        if (player == null) return;
        player.enabled = value;
        player.GetComponent<PlayerController>().enabled = value;
    }

    private void OnLivesChanged(int lives)
    {
        if (level == null || lives != 0 || Defeated || ending) return;
        Defeated = true;
        RunCheckpoint.Write(game.Capture(true));
        StopAllCoroutines();
        EnablePlayer(false);
        Time.timeScale = 0;
    }

    public void NewGame()
    {
        RunCheckpoint.Clear();
        game.ResetPlayerRun();
        pending = null;
        Load(levels[0].SceneName);
    }

    public void ContinueGame()
    {
        if (!RunCheckpoint.TryRead(levels, out pending)) return;
        Load(Array.Find(levels, entry => entry.LevelNumber == pending.level).SceneName);
    }

    public void Retry()
    {
        if (!Defeated) return;
        pending = game.Capture(true);
        Load(level.SceneName);
    }

    public void MainMenu()
    {
        pending = null;
        Load("MainMenu");
    }

    private static void Load(string scene)
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(scene);
    }
}
