namespace AdventOfCode2026
{
    internal class Day03 : CustomDay
    {
        private readonly List<List<char>> Trees;

        public Day03()
        {
            Trees = [.. GetInputLines().Select(x => x.ToList())];
        }

        public override ValueTask<string> Solve_1()
        {
            var squares = 0;

            for(var i = 0; i < Trees.Count - 1; i++)
            {
                for(var j = 0; j < Trees[0].Count - 1; j++)
                {
                    if (Trees[i][j] == '#')
                    {
                        for(var dist = 1; dist + i < Trees.Count; dist++)
                        {
                            if(j+dist >= Trees.Count)
                            {
                                break;
                            }

                            if (Trees[i + dist][j] == '#' 
                                && Trees[i][j+dist] == '#' 
                                && Trees[i + dist][j+dist] == '#')
                            {
                                squares++;
                            }    
                        }
                    }
                }
            }

            return new(squares.ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            var squares = 0;
            var height = Trees.Count;
            var width = Trees[0].Count;

            for (var i = 0; i < height - 1; i++)
            {
                for (var j = 0; j < width - 1; j++)
                {
                    if (Trees[i][j] == '#')
                    {
                        var start = new Point(i, j);
                        for (var dist = 1; dist + i < Trees.Count; dist++)
                        {
                            for(var skew = 0; skew < dist; skew++)
                            {
                                var vec = new Vector(skew, dist - skew);
                                var corner1 = start + vec;
                                vec = vec.RotateRight;
                                var corner2 = corner1 + vec;
                                vec = vec.RotateRight;
                                var corner3 = corner2 + vec;

                                if (!corner1.InBound(height, width) || !corner2.InBound(height, width) || !corner3.InBound(height, width))
                                {
                                    continue;
                                }

                                if (Trees[corner1.I][corner1.J] == '#'
                                    && Trees[corner2.I][corner2.J] == '#'
                                    && Trees[corner3.I][corner3.J] == '#')
                                {
                                    squares++;
                                }
                            }
                        }
                    }
                }
            }

            return new(squares.ToString());
        }
    }

    internal record struct Point(int I, int J)
    {
        public static Point operator +(Point p, Vector v) => new(p.I + v.I, p.J + v.J);
        public bool InBound(int height, int width) => I >= 0 && I < height && J >= 0 && J < width;
    }

    internal record struct Vector(int I, int J)
    {
        public readonly Vector RotateRight => new(J, -I);
    }
}
