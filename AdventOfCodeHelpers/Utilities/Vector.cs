namespace AdventOfCodeHelpers.Utilities;

public readonly record struct Vector(int X, int Y)
{
    public static Vector operator /(Vector v, int scale) => new(v.X / scale, v.Y / scale);

    public static Vector operator -(Vector v) => new(-v.X, -v.Y);

    public readonly Vector TurnRight() => new(Y, -X);
    public readonly Vector TurnLeft() => new(-Y, X);
}
