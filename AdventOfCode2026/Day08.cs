namespace AdventOfCode2026;

internal class Day08 : CustomDay
{
    private readonly string seed;
    private readonly int start;
    private readonly int length;

    public Day08()
    {
        var lines = GetInputLines();
        seed = lines[0][6..];
        start = int.Parse(lines[1][16..]) - 1;
        length = int.Parse(lines[2][17..]);
    }

    public override ValueTask<string> Solve_1()
    {
        var phrase = $"{seed}";
        var index = 1;
        while(phrase.Length < start + 1 + length)
        {
            var extra = phrase[(index - 1)..((index - 1) + index)];
            phrase = $"{phrase}{new string([.. extra.Reverse()])}";
            index++;
        }

        return new(phrase[(start)..(start + length)]);
    }

    public override ValueTask<string> Solve_2()
    {
        return new();
    }
}
