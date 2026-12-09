namespace AdventOfCodeHelpers.Utilities;

public readonly record struct Vector(int X, int Y)
{
    public readonly Vector TurnRight() => new(Y, -X);
    public readonly Vector TurnLeft() => new(-Y, X);
}
