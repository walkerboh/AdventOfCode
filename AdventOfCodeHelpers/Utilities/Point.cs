namespace AdventOfCodeHelpers.Utilities;

public readonly record struct Point(int X, int Y)
{
    public static Vector operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
    public static Vector operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);

    public static Point operator +(Point a, Vector b) => new(a.X + b.X, a.Y + b.Y);
    public static Point operator -(Point a, Vector b) => new(a.X - b.X, a.Y - b.Y);

    public bool InBounds(int maxX, int maxY) => X >= 0 && X < maxX && Y >= 0 && Y < maxY;

    public Point GetMidpoint(Point other)
    {
        var diff = this - other;
        return other + (diff / 2);
    }
}
