namespace AdventOfCode2026;

internal class Day04 : CustomDay
{
    private readonly List<string> Barcodes;

    public Day04()
    {
        Barcodes = [.. GetInputLines()];
    }

    public override ValueTask<string> Solve_1()
    {
        var total = 0;

        code: foreach (var code in Barcodes)
        {
            length: for (var length = 1; length < code.Length; length++)
            {
                var chunks = code.Chunk(length).ToList();

                for (var i = 0; i < length; i++)
                {
                    var letters = chunks.Select(c => c.Length <= i ? '?' : c[i]).Distinct().Where(c => c != '?');

                    if(letters.Count() > 1)
                    {
                        continue length;
                    }
                }

                total += length;
                continue code;
            }

            total += code.Length;
        }

        return new(total.ToString());
    }

    public override ValueTask<string> Solve_2()
    {
        var total = 0;

        var code = string.Join(string.Empty, Barcodes);

        length: for (var length = 1; length < code.Length; length++)
        {
            var chunks = code.Chunk(length).ToList();

            for (var i = 0; i < length; i++)
            {
                var letters = chunks.Select(c => c.Length <= i ? '?' : c[i]).Distinct().Where(c => c != '?');

                if (letters.Count() > 1)
                {
                    continue length;
                }
            }

            total = length;
            break;
        }

        if (total == 0)
        {
            total = code.Length;
        }

        return new(total.ToString());
    }
}
