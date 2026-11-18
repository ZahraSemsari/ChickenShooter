using UnityEngine;

public static class FormationCalculator
{
    public static Vector2 Position(WaveFormation formation, int index, int count, Vector2 spacing, float halfWidth)
    {
        int columns = Mathf.Min(6, count);
        int row = index / columns;
        int column = index % columns;
        float x = (column - (Mathf.Min(columns, count - row * columns) - 1) * 0.5f) * spacing.x;
        float y = 3.5f - row * spacing.y;
        if (formation == WaveFormation.VShape)
        {
            x = (index - (count - 1) * 0.5f) * Mathf.Min(spacing.x, (halfWidth * 2 - 2) / Mathf.Max(1, count - 1));
            y = 2 + Mathf.Abs(x) * 0.35f;
        }
        else if (formation == WaveFormation.Diagonal) y -= x * 0.2f;
        else if (formation == WaveFormation.Line)
        {
            x = (index - (count - 1) * 0.5f) * Mathf.Min(spacing.x, (halfWidth * 2 - 2) / Mathf.Max(1, count - 1));
            y = 3;
        }
        return new Vector2(Mathf.Clamp(x, -halfWidth + 1, halfWidth - 1), Mathf.Clamp(y, 0.6f, 4));
    }
}
