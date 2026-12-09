namespace AdventOfCodeHelpers.Utilities;

public class ManipulatableGrid<T>(int Size)
{
    private T[,] _data = new T[Size, Size];

    public T this[int x, int y]
    {
        get => _data[x, y];
        set => _data[x, y] = value;
    }

    public T this[Point p]
    {
        get => _data[p.X, p.Y];
        set => _data[p.X, p.Y] = value;
    }

    public bool IsPointInGrid(int x, int y) => x >= 0 && x < Size && y >= 0 && y < Size;
    public bool IsPointInGrid(Point p) => p.InBounds(Size, Size);
    public bool ArePointsInGrid(params Point[] p) => p.All(IsPointInGrid);

    public Point FindCoord(T value)
    {
        for (var x = 0; x < Size; x++)
        {
            for (var y = 0; y < Size; y++)
            {
                if (_data[x, y]?.Equals(value) ?? false)
                {
                    return new(x, y);
                }
            }
        }

        throw new KeyNotFoundException($"{value} not found in grid");
    }

    public void RotateClockwise() => Transform((_, y, size) => size - 1 - y, (x, _, _) => x);
    public void FlipHorizontal() => Transform((x, _, size) => size - 1 - x, (_, y, _) => y);
    public void FlipVertical() => Transform((x, _, _) => x, (_, y, size) => size - 1 - y);
    public void FlipDiagonal() => Transform((_, y, _) => y, (x, _, _) => x);

    delegate int TransformFunc(int x, int y, int size);

    private void Transform(TransformFunc xTransform, TransformFunc yTransform)
    {
        var newGrid = new T[Size, Size];

        for (var x = 0; x < Size; x++)
        {
            for (var y = 0; y < Size; y++)
            {
                newGrid[xTransform(x, y, Size), yTransform(x, y, Size)] = _data[x, y];
            }
        }

        _data = newGrid;
    }
}
