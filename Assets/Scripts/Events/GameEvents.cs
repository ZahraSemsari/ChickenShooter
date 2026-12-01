
using System;

public static class GameEvents
{
    public static event Action<int> ScoreChanged;
    public static event Action<int> FoodChanged;
    public static event Action<GameCue, UnityEngine.Vector3> Cue;
    public static void RaiseFoodChanged(int value) => FoodChanged?.Invoke(value);
    public static void Play(GameCue cue, UnityEngine.Vector3 position) => Cue?.Invoke(cue, position);

    public static event Action<int> LivesChanged;
    public static event Action PlayerDamaged;

    public static event Action<int> WeaponLevelChanged;

    public static event Action<int> BombsChanged;

    public static event Action<int> RoundChanged;


    public static void RaiseScoreChanged(int newScore)
    {
        ScoreChanged?.Invoke(newScore);
    }

    public static void RaiseLivesChanged(int currentLives)
    {
        LivesChanged?.Invoke(currentLives);
    }

    public static void RaisePlayerDamaged()
    {
        PlayerDamaged?.Invoke();
    }

    public static void RaiseWeaponLevelChanged(int newLevel)
    {
        WeaponLevelChanged?.Invoke(newLevel);
    }

    public static void RaiseBombsChanged(int currentBombs)
    {
        BombsChanged?.Invoke(currentBombs);
    }

    public static void RaiseRoundChanged(int currentRound)
    {
        RoundChanged?.Invoke(currentRound);
    }
}
