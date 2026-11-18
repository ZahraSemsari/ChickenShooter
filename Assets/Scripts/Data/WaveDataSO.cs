
using UnityEngine;

public enum WaveType
{
    Chicken,
    Asteroid
}

public enum WaveFormation
{
    Grid,
    VShape,
    Diagonal,
    Line
}

[CreateAssetMenu(
    fileName = "NewWaveData",
    menuName = "Chicken Shooter/Wave Data"
)]

public class WaveDataSO : ScriptableObject
{
    [Header("Wave Type")]

    [SerializeField]
    private WaveType waveType = WaveType.Chicken;


    [Header("Enemy Settings")]

    [SerializeField]
    private GameObject enemyPrefab;

    [SerializeField, Min(1)]
    private int enemyCount = 8;

    [SerializeField, Min(0f)]
    private float movementSpeed = 2f;

    [SerializeField, Min(0.1f)]
    private float eggThrowInterval = 3f;


    [Header("Asteroid Settings")]

    [SerializeField]
    private GameObject asteroidPrefab;

    [SerializeField, Min(1)]
    private int asteroidCount = 5;

    [SerializeField, Min(1f)]
    private float asteroidHealth = 30f;

    [SerializeField, Min(0f)]
    private float asteroidMovementSpeed = 2f;


    [Header("Formation Settings")]

    [SerializeField]
    private WaveFormation formation = WaveFormation.Grid;


    [SerializeField, Min(1)] private float enemyHealth = 10;
    [SerializeField, Min(0)] private int defeatScore = 100;
    [SerializeField, Range(0, 1)] private float giftChance = 0.15f;
    [SerializeField, Min(0.05f)] private float spawnInterval = 0.18f;
    [SerializeField, Min(0.1f)] private float eggSpeed = 2.5f;
    [SerializeField, Range(0, 0.9f)] private float eggTimingVariation = 0.25f;
    [SerializeField, Min(1)] private float diveInterval = 7;
    [SerializeField, Min(0)] private float diveSpeed = 5;
    [SerializeField, Range(0, 1)] private float diveChance = 0.25f;
    [SerializeField] private Vector2 entryBend = new Vector2(-3, 2);
    [SerializeField] private Vector2 formationSpacing = new Vector2(1.1f, 0.7f);
    public float EnemyHealth => enemyHealth;
    public int DefeatScore => defeatScore;
    public float GiftChance => giftChance;
    public float SpawnInterval => spawnInterval;
    public float EggSpeed => eggSpeed;
    public float EggTimingVariation => eggTimingVariation;
    public float DiveInterval => diveInterval;
    public float DiveSpeed => diveSpeed;
    public float DiveChance => diveChance;
    public Vector2 EntryBend => entryBend;
    public Vector2 FormationSpacing => formationSpacing;


    public WaveType Type => waveType;

    public GameObject EnemyPrefab => enemyPrefab;

    public int EnemyCount => enemyCount;

    public float MovementSpeed => movementSpeed;

    public float EggThrowInterval => eggThrowInterval;

    public GameObject AsteroidPrefab => asteroidPrefab;

    public int AsteroidCount => asteroidCount;

    public float AsteroidHealth => asteroidHealth;

    public float AsteroidMovementSpeed => asteroidMovementSpeed;

    public WaveFormation Formation => formation;
}
