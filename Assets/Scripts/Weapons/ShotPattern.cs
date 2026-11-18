using UnityEngine;

public static class ShotPattern
{
    public static Vector2[] Directions(ProjectilePattern pattern)
    {
        if (pattern == ProjectilePattern.Double) return new[] { Vector2.up, Vector2.up };
        if (pattern == ProjectilePattern.Spread)
            return new[] { new Vector2(-0.28f, 1).normalized, Vector2.up, new Vector2(0.28f, 1).normalized };
        return new[] { Vector2.up };
    }
    public static float Offset(ProjectilePattern pattern, int index)
    {
        return pattern == ProjectilePattern.Double ? (index == 0 ? -0.22f : 0.22f) : 0;
    }
}
