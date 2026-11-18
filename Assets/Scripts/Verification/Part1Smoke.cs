using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;

public sealed class Part1Smoke : MonoBehaviour
{
    private bool failed;
    private int checks;
    private float deadline;
    private void Awake() { deadline = Time.realtimeSinceStartup + 160; }
    private void Update()
    {
        if (Time.realtimeSinceStartup < deadline) return;
        Debug.LogError("PART1_SMOKE_TIMEOUT");
        Application.Quit(1);
    }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Install()
    {
        if (!Environment.GetCommandLineArgs().Contains("-part1Smoke")) return;
        var go = new GameObject("Part1 automated verification");
        DontDestroyOnLoad(go);
        go.AddComponent<Part1Smoke>();
    }
    private void Check(bool condition, string name)
    {
        checks++;
        if (!condition) failed = true;
        Debug.Log((condition ? "PASS " : "FAIL ") + name);
    }
    private IEnumerator Start()
    {
        Application.logMessageReceived += OnLog;
        yield return null;
        Check(SceneManager.GetActiveScene().name == "MainMenu", "MainMenu entry");
        GameManager.Instance.ResetPlayerRun();
        SceneManager.LoadScene("Level1");
        yield return null;
        yield return null;
        var flow = FindAnyObjectByType<SceneFlow>();
        flow.StopAllCoroutines();
        var pool = FindAnyObjectByType<PoolService>();
        pool.ReturnAll();
        var player = FindAnyObjectByType<PlayerCombat>();
        var gm = GameManager.Instance;
        var wave = gm.CurrentLevelData.Waves[0];
        Check(gm.Lives == 3 && gm.Bombs == 2 && gm.WeaponPowerLevel == 1, "Starting state");
        var keyboard = InputSystem.AddDevice<Keyboard>();
        var start = player.transform.position;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.D));
        yield return new WaitForSeconds(0.3f);
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        yield return null;
        Check(player.transform.position.x > start.x + 0.5f, "Keyboard movement integration");
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Space));
        yield return new WaitForSeconds(0.7f);
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        yield return null;
        Check(FindObjectsByType<PlayerProjectile>().Length >= 2, "Space hold firing");
        pool.ReturnAll();
        yield return new WaitForSeconds(0.6f);
        gm.UpgradeWeapon();
        Check(player.Fire() == 2, "Double pattern event selection");
        pool.ReturnAll();
        yield return new WaitForSeconds(0.6f);
        gm.UpgradeWeapon();
        Check(player.Fire() == 3, "Spread pattern event selection");
        pool.ReturnAll();
        var item = pool.Rent(wave.EnemyPrefab, new Vector3(0, 3), go => go.GetComponent<ChickenController>().Initialize(pool, wave, Vector2.up, player.transform, FindAnyObjectByType<WaveController>().EggPrefab, FindAnyObjectByType<WaveController>().GiftPrefab));
        int returns = 0;
        item.Returned += () => returns++;
        item.Return();
        item.Return();
        Check(returns == 1, "Idempotent pool return");
        var refs = FindAnyObjectByType<WaveController>();
        var reused = pool.Rent(wave.EnemyPrefab, new Vector3(0, 3), go => go.GetComponent<ChickenController>().Initialize(pool, wave, Vector2.up, player.transform, refs.EggPrefab, refs.GiftPrefab));
        Check(reused == item && reused.GetComponent<ChickenController>().Health == wave.EnemyHealth, "Pool reuse and health reset");
        var asteroid = pool.Rent(gm.CurrentLevelData.Waves[2].AsteroidPrefab, new Vector3(-3, 3), go => go.GetComponent<AsteroidController>().Initialize(pool, gm.CurrentLevelData.Waves[2]));
        pool.Rent(refs.EggPrefab, new Vector3(2, 2), go => go.GetComponent<EggProjectile>().Initialize(pool, 1));
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.X));
        yield return null;
        yield return null;
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        yield return null;
        Check(gm.Bombs == 1 && FindObjectsByType<ChickenController>().Length == 0 && FindObjectsByType<EggProjectile>().Length == 0, "X bomb clears chickens and eggs");
        Check(asteroid.IsRented, "Bomb leaves asteroid encounter intact");
        Check(player.UseBomb() && !player.UseBomb() && gm.Bombs == 0, "Bomb inventory floor");
        pool.ReturnAll();
        pool.Rent(refs.EggPrefab, player.transform.position, go => go.GetComponent<EggProjectile>().Initialize(pool, 0));
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        Check(gm.Lives == 2 && gm.WeaponPowerLevel == 2 && player.Invulnerable, "Egg collision life loss and downgrade");
        Check(!player.ReceiveHit() && gm.Lives == 2, "Invulnerability rejects repeated hit");
        pool.Rent(refs.GiftPrefab, player.transform.position);
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        Check(gm.WeaponPowerLevel == 3, "Gift collision upgrades weapon");
        pool.ReturnAll();
        pool.Rent(refs.EggPrefab, new Vector3(0, 1), go => go.GetComponent<EggProjectile>().Initialize(pool, 0));
        pool.Rent(player.CurrentWeapon.ProjectilePrefab, new Vector3(0, 0.5f), go => go.GetComponent<PlayerProjectile>().Initialize(Vector2.up, 5, 10));
        yield return new WaitForSeconds(0.3f);
        Check(FindObjectsByType<EggProjectile>().Length == 0, "Laser destroys egg through physics");
        var fastWave = Instantiate(wave);
        void Tune(string field, object value) => typeof(WaveDataSO).GetField(field, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).SetValue(fastWave, value);
        Tune("movementSpeed", 30f);
        Tune("eggThrowInterval", 0.1f);
        Tune("diveChance", 0f);
        Tune("diveInterval", 0.1f);
        var bird = pool.Rent(wave.EnemyPrefab, new Vector3(0, 3.1f), go => go.GetComponent<ChickenController>().Initialize(pool, fastWave, new Vector2(0, 3), player.transform, refs.EggPrefab, refs.GiftPrefab));
        yield return new WaitForSeconds(0.8f);
        Check(bird.GetComponent<ChickenController>().InFormation && FindObjectsByType<EggProjectile>().Length > 0, "Curved entry settles and drops eggs");
        Tune("diveChance", 1f);
        yield return new WaitForSeconds(0.25f);
        Check(bird.GetComponent<ChickenController>().Diving, "Formation chicken starts dive");
        int eggsBeforeDive = FindObjectsByType<EggProjectile>().Length;
        yield return new WaitForSeconds(0.2f);
        Check(FindObjectsByType<EggProjectile>().Length <= eggsBeforeDive, "Diving suppresses egg dropping");
        pool.ReturnAll();
        Destroy(fastWave);
        var escaped = pool.Rent(gm.CurrentLevelData.Waves[2].AsteroidPrefab, new Vector3(0, -8), go => go.GetComponent<AsteroidController>().Initialize(pool, gm.CurrentLevelData.Waves[2]));
        yield return new WaitForFixedUpdate();
        yield return new WaitForFixedUpdate();
        Check(!escaped.IsRented, "Escaped asteroid recycles");
        InputSystem.QueueStateEvent(keyboard, new KeyboardState(Key.Space));
        yield return null;
        SceneManager.LoadScene("Level1");
        yield return null;
        yield return new WaitForSeconds(0.15f);
        Check(FindObjectsByType<PlayerProjectile>().Length > 0, "Held Space resumes after scene transition");
        InputSystem.QueueStateEvent(keyboard, new KeyboardState());
        yield return null;
        flow = FindAnyObjectByType<SceneFlow>();
        flow.StopAllCoroutines();
        pool = FindAnyObjectByType<PoolService>();
        pool.ReturnAll();
        gm.ResetPlayerRun();
        gm.AddScore(123);
        gm.UpgradeWeapon();
        var campaign = (LevelDataSO[])typeof(SceneFlow).GetField("levels", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).GetValue(flow);
        int expectedScore = 123 + campaign.SelectMany(l => l.Waves).Sum(w => w.Type == WaveType.Asteroid ? w.AsteroidCount * 50 : w.EnemyCount * w.DefeatScore);
        var managerId = gm.GetEntityId();
        SceneManager.LoadScene("Level1");
        yield return null;
        yield return null;
        Time.timeScale = 8;
        float timeout = Time.realtimeSinceStartup + 100;
        bool saw2 = false;
        bool saw3 = false;
        int completedRounds = 0;
        Action<int> round = n => completedRounds++;
        GameEvents.RoundChanged += round;
        while (Time.realtimeSinceStartup < timeout)
        {
            var scene = SceneManager.GetActiveScene().name;
            if (scene == "Level2") saw2 = true;
            if (scene == "Level3") saw3 = true;
            if (scene == "MainMenu") break;
            foreach (var target in FindObjectsByType<HealthTarget>()) target.Damage(float.MaxValue);
            yield return null;
        }
        GameEvents.RoundChanged -= round;
        Time.timeScale = 1;
        Check(saw2 && saw3 && SceneManager.GetActiveScene().name == "MainMenu", "All waves and cross-scene progression");
        Check(gm.GetEntityId() == managerId && gm.Score >= 123 && gm.WeaponPowerLevel >= 2, "In-memory state survives levels");
        Check(gm.Score == expectedScore, "Every configured spawn resolved exactly once");
        Check(completedRounds >= 21, "Round change events delivered across levels");
        gm.ResetPlayerRun();
        gm.TryLoseLife();
        gm.TryLoseLife();
        gm.TryLoseLife();
        Check(!gm.TryLoseLife() && gm.Lives == 0 && gm.WeaponPowerLevel == 1, "Lives and power floors");
        InputSystem.RemoveDevice(keyboard);
        Debug.Log("PART1_SMOKE_" + (failed ? "FAIL" : "PASS") + " checks=" + checks);
        Application.Quit(failed ? 1 : 0);
    }
    private void OnLog(string message, string trace, LogType type)
    {
        if (type == LogType.Exception || type == LogType.Error) failed = true;
    }
}

