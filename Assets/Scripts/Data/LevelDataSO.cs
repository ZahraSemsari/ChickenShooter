
using UnityEngine;

public enum LevelTheme
{
    EarthOrbit,
    AsteroidBelt,
    DeepGalaxy
}

[CreateAssetMenu(
    fileName = "NewLevelData",
    menuName = "Chicken Shooter/Level Data"
)]

public class LevelDataSO : ScriptableObject
{
    [Header("Level Information")]

    [SerializeField, Min(1)]
    private int levelNumber = 1;

    [SerializeField]
    private string sceneName;


    [Header("Environment Settings")]

    [SerializeField]
    private LevelTheme environmentTheme;

    [SerializeField]
    private AudioClip backgroundMusic;


    [Header("Wave Configuration")]

    [SerializeField]
    private WaveDataSO[] waves;


    [SerializeField] private GameObject bossPrefab;
    public GameObject BossPrefab => bossPrefab;

    public int LevelNumber => levelNumber;

    public string SceneName => sceneName;

    public LevelTheme EnvironmentTheme => environmentTheme;

    public AudioClip BackgroundMusic => backgroundMusic;

    public WaveDataSO[] Waves => waves;
}
