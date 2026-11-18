
using UnityEngine;

[DefaultExecutionOrder(-200)]
[DisallowMultipleComponent]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }


    [Header("Level Progress")]

    [SerializeField]
    private LevelDataSO currentLevelData;

    [SerializeField, Min(0)]
    private int currentWaveIndex = 0;


    [Header("Player State")]

    [SerializeField, Min(0)]
    private int score = 0;

    [SerializeField, Min(0)]
    private int lives = 3;

    [SerializeField, Min(0)]
    private int bombs = 2;

    [SerializeField, Range(1, 3)]
    private int weaponPowerLevel = 1;



    public LevelDataSO CurrentLevelData => currentLevelData;

    public int CurrentWaveIndex => currentWaveIndex;

    public int CurrentRoundNumber => currentWaveIndex + 1;

    public int Score => score;

    public int Lives => lives;

    public int Bombs => bombs;

    public int WeaponPowerLevel => weaponPowerLevel;


    private void Awake()
    {

        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);
    }


    private void Start()
    {

        PublishCurrentState();
    }


    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }



    private void PublishCurrentState()
    {
        GameEvents.RaiseScoreChanged(score);

        GameEvents.RaiseLivesChanged(lives);

        GameEvents.RaiseBombsChanged(bombs);

        GameEvents.RaiseWeaponLevelChanged(weaponPowerLevel);

        GameEvents.RaiseRoundChanged(CurrentRoundNumber);
    }



    public void SetCurrentLevel(LevelDataSO levelData)
    {
        if (levelData == null)
        {
            Debug.LogError("Level Data is null!");
            return;
        }

        currentLevelData = levelData;

        currentWaveIndex = 0;

        GameEvents.RaiseRoundChanged(CurrentRoundNumber);

        Debug.Log("Current Level: " + levelData.SceneName);
    }



    public bool TryGetCurrentWave(out WaveDataSO wave)
    {
        wave = null;

        if (currentLevelData == null)
            return false;

        WaveDataSO[] waves = currentLevelData.Waves;

        if (waves == null ||
            currentWaveIndex < 0 ||
            currentWaveIndex >= waves.Length)
        {
            return false;
        }

        wave = waves[currentWaveIndex];

        return wave != null;
    }



    public bool TryAdvanceWave()
    {
        if (currentLevelData == null)
        {
            Debug.LogWarning("No level selected!");
            return false;
        }

        WaveDataSO[] waves = currentLevelData.Waves;

        if (waves == null ||
            currentWaveIndex + 1 >= waves.Length)
        {
            return false;
        }

        currentWaveIndex++;

        GameEvents.RaiseRoundChanged(CurrentRoundNumber);

        return true;
    }


   

    public void AddScore(int amount)
    {
        if (amount <= 0)
            return;

        score += amount;

        GameEvents.RaiseScoreChanged(score);
    }


    public bool TryLoseLife()
    {
        if (lives <= 0)
            return false;

        lives--;

        DowngradeWeapon();

        GameEvents.RaisePlayerDamaged();

        GameEvents.RaiseLivesChanged(lives);

        return true;
    }



    public bool TryUseBomb()
    {
        if (bombs <= 0)
            return false;

        bombs--;

        GameEvents.RaiseBombsChanged(bombs);

        return true;
    }


    public void AddBombs(int amount)
    {
        if (amount <= 0)
            return;

        bombs += amount;

        GameEvents.RaiseBombsChanged(bombs);
    }




    public void UpgradeWeapon()
    {
        if (weaponPowerLevel >= 3)
            return;

        weaponPowerLevel++;

        GameEvents.RaiseWeaponLevelChanged(weaponPowerLevel);
    }


    public void DowngradeWeapon()
    {
        if (weaponPowerLevel <= 1)
            return;

        weaponPowerLevel--;

        GameEvents.RaiseWeaponLevelChanged(weaponPowerLevel);
    }



    public void ResetPlayerRun()
    {
        score = 0;

        lives = 3;

        bombs = 2;

        weaponPowerLevel = 1;

        currentWaveIndex = 0;

        PublishCurrentState();
    }
}
