using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public sealed class SceneFlow : MonoBehaviour
{
    [SerializeField] private LevelDataSO[] levels;
    [SerializeField] private LevelDataSO level;
    private bool transitioning;
    private string message;
    private void Awake()
    {
        if (GameManager.Instance == null) new GameObject("GameManager").AddComponent<GameManager>();
        if (level != null)
        {
            GameManager.Instance.SetCurrentLevel(level);
            Camera.main.backgroundColor = level.EnvironmentTheme == LevelTheme.EarthOrbit
                ? new Color(0.03f, 0.09f, 0.17f) : level.EnvironmentTheme == LevelTheme.AsteroidBelt
                ? new Color(0.12f, 0.08f, 0.04f) : new Color(0.08f, 0.02f, 0.14f);
        }
    }
    private IEnumerator Start()
    {
        if (level == null) yield break;
        var waves = GetComponent<WaveController>();
        var pool = GetComponent<PoolService>();
        var player = FindAnyObjectByType<PlayerCombat>();
        while (GameManager.Instance.TryGetCurrentWave(out var wave))
        {
            yield return waves.Execute(wave, pool, player.transform);
            if (GameManager.Instance.Lives <= 0) yield break;
            if (!GameManager.Instance.TryAdvanceWave()) break;
            yield return new WaitForSeconds(1);
        }
        if (GameManager.Instance.Lives <= 0) yield break;
        transitioning = true;
        message = "Level complete";
        player.enabled = false;
        player.GetComponent<PlayerController>().enabled = false;
        yield return new WaitForSeconds(2);
        pool.ReturnAll();
        int index = System.Array.IndexOf(levels, level);
        if (index + 1 < levels.Length) SceneManager.LoadScene(levels[index + 1].SceneName);
        else SceneManager.LoadScene("MainMenu");
    }
    private void OnGUI()
    {
        if (level == null)
        {
            GUI.Label(new Rect(30, 25, 500, 35), "Chicken Shooter - Part 1 functional build");
            GUI.Label(new Rect(30, 65, 600, 50), "WASD / arrows: move    Space: fire    X: bomb\nTemporary chicken and egg artwork");
            if (GUI.Button(new Rect(30, 135, 220, 45), "New Game"))
            {
                GameManager.Instance.ResetPlayerRun();
                SceneManager.LoadScene(levels[0].SceneName);
            }
        }
        else if (transitioning) GUI.Label(new Rect(30, 30, 300, 40), message);
    }
}
