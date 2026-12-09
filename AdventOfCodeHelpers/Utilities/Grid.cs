namespace AdventOfCodeHelpers.Utilities;

public class Grid<T>
{
    private readonly List<List<T>> _data;

    public int Height { get; init; }
    public int Width { get; init; }

    public Grid(IEnumerable<string> data)
    {
        if(data.Any(d => d.Length != data.ElementAt(0).Length))
        {
            throw new Exception("Rows do not form an even grid");
        }    

        _data = [.. data.Select(x => x.Cast<T>().ToList())];
        Height = _data.Count;
        Width = _data[0].Count;
    }

    public List<T> this[int i]
    {
        get => _data[i];
        set => _data[i] = value;
    }

    public bool IsPointInGrid(int x, int y) => x >= 0 && x < Height && y >= 0 && y < Width;
    public bool IsPointInGrid(Point p) => p.InBounds(Height, Width);
    public bool ArePointsInGrid(params Point[] p) => p.All(IsPointInGrid);
}
