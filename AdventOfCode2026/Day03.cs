using AdventOfCodeHelpers.Utilities;

namespace AdventOfCode2026
{
    internal class Day03 : CustomDay
    {
        private readonly Grid<char> Trees;

        public Day03()
        {
            Trees = new(GetInputLines());
        }

        public override ValueTask<string> Solve_1()
        {
            var squares = 0;

            for(var i = 0; i < Trees.Height - 1; i++)
            {
                for(var j = 0; j < Trees.Width - 1; j++)
                {
                    if (Trees[i][j] == '#')
                    {
                        for(var dist = 1; dist + i < Trees.Height; dist++)
                        {
                            if(j+dist >= Trees.Width)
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

            for (var i = 0; i < Trees.Height - 1; i++)
            {
                for (var j = 0; j < Trees.Width - 1; j++)
                {
                    if (Trees[i][j] == '#')
                    {
                        var start = new Point(i, j);
                        for (var dist = 1; dist + i < Trees.Height; dist++)
                        {
                            for (var skew = 0; skew < dist; skew++)
                            {
                                var vec = new Vector(skew, dist - skew);
                                var corner1 = start + vec;
                                vec = vec.TurnRight();
                                var corner2 = corner1 + vec;
                                vec = vec.TurnRight();
                                var corner3 = corner2 + vec;

                                if (!Trees.ArePointsInGrid(corner1, corner2, corner3))
                                {
                                    continue;
                                }

                                if (Trees[corner1.X][corner1.Y] == '#'
                                    && Trees[corner2.X][corner2.Y] == '#'
                                    && Trees[corner3.X][corner3.Y] == '#')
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
}
