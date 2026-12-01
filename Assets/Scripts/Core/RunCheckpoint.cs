using System;
using System.IO;
using UnityEngine;

[Serializable]
public sealed class RunCheckpoint
{
    public int version;
    public int level;
    public int round;
    public int lives;
    public int score;
    public int bombs;
    public int weapon;
    public int food;

    private static string SavePath => Path.Combine(Application.persistentDataPath, "savegame.json");
    public static string TestPath { private get; set; }
    private static string FilePath => TestPath ?? SavePath;

    public static bool TryRead(LevelDataSO[] levels, out RunCheckpoint value)
    {
        value = null;
        try
        {
            if (!File.Exists(FilePath)) return false;
            var data = JsonUtility.FromJson<RunCheckpoint>(File.ReadAllText(FilePath));
            var levelData = data == null ? null : Array.Find(levels, entry => entry.LevelNumber == data.level);
            if (data == null || data.version != 1 || levelData == null || data.round < 0 ||
                data.round >= levelData.Waves.Length || data.lives < 1 || data.lives > 3 ||
                data.score < 0 || data.bombs < 0 || data.weapon < 1 || data.weapon > 3 ||
                data.food < 0 || data.food >= GameManager.FoodGoal) return false;
            value = data;
            return true;
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException || error is ArgumentException)
        {
            return false;
        }
    }

    public static bool Write(RunCheckpoint data)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
            string temp = FilePath + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(data, true));
            if (File.Exists(FilePath)) File.Replace(temp, FilePath, null);
            else File.Move(temp, FilePath);
            return true;
        }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
        {
            Debug.LogWarning("Checkpoint could not be written: " + error.Message);
            return false;
        }
    }

    public static bool Clear()
    {
        try { File.Delete(FilePath); return true; }
        catch (Exception error) when (error is IOException || error is UnauthorizedAccessException)
        {
            Debug.LogWarning("Checkpoint could not be cleared: " + error.Message);
            return false;
        }
    }
}
