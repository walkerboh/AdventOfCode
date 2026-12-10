using AdventOfCodeHelpers.Utilities;
using Microsoft.Z3;
using System.Text.RegularExpressions;

namespace AdventOfCode2026
{
    internal partial class Day07 : CustomDay
    {
        [GeneratedRegex(@"^(\w+) is at (\d+),(\d+)$")]
        private static partial Regex CoordRegex();

        [GeneratedRegex(@"^(\w+) is (\+?-?\d+),(\+?-?\d+) from (\w+)$")]
        private static partial Regex MoveRegex();

        [GeneratedRegex(@"^(\w+) is between (\w+) and (\w+)$")]
        private static partial Regex BetweenRegex();

        private readonly List<ILocation> locations = [];

        public Day07()
        {
            var lines = GetInputLines();

            foreach(var line in lines)
            {
                locations.Add(line switch
                {
                    _ when CoordRegex().IsMatch(line) => ParseCood(CoordRegex().Match(line)),
                    _ when MoveRegex().IsMatch(line) => ParseMove(MoveRegex().Match(line)),
                    _ when BetweenRegex().IsMatch(line) => ParseBetween(BetweenRegex().Match(line)),
                    _ => throw new Exception("Whatcha got there instructions?")
                });
            }
        }

        private static Coord ParseCood(Match match) => new (match.Groups[1].Value, new Point(int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value)));

        private static Move ParseMove(Match match) => new(match.Groups[1].Value, match.Groups[4].Value, new Vector(int.Parse(match.Groups[2].Value), int.Parse(match.Groups[3].Value)));

        private static Between ParseBetween(Match match) => new(match.Groups[1].Value, match.Groups[2].Value, match.Groups[3].Value);

        public override ValueTask<string> Solve_1()
        {
            return new(locations.Single(l => l.Identifier == "SHOVEL").GetLoc(locations).ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            using Context ctx = new();
            using Solver solver = ctx.MkSolver();

            Dictionary<string, (RealExpr X, RealExpr Y)> vars = [];

            foreach(var loc in locations)
            {
                if(loc is Coord coord)
                {
                    // Create variables to represent the X and Y coordinates for each identifier
                    if (!vars.ContainsKey(coord.Identifier))
                    {
                        vars.Add(coord.Identifier, (ctx.MkRealConst($"{coord.Identifier}X"), ctx.MkRealConst($"{coord.Identifier}Y")));
                    }

                    // Make the X and Y identifier variable to the known X and Y values
                    solver.Add(ctx.MkEq(vars[coord.Identifier].X, ctx.MkReal(coord.Point.X)));
                    solver.Add(ctx.MkEq(vars[coord.Identifier].Y, ctx.MkReal(coord.Point.Y)));
                }
                else if(loc is Move move)
                {
                    if (!vars.ContainsKey(move.Identifier))
                    {
                        vars.Add(move.Identifier, (ctx.MkRealConst($"{move.Identifier}X"), ctx.MkRealConst($"{move.Identifier}Y")));
                    }
                    if (!vars.ContainsKey(move.Other))
                    {
                        vars.Add(move.Other, (ctx.MkRealConst($"{move.Other}X"), ctx.MkRealConst($"{move.Other}Y")));
                    }

                    // Make the identifier as a result of the move equal to the other X and Y + the known distances
                    solver.Add(ctx.MkEq(vars[move.Identifier].X, vars[move.Other].X + ctx.MkReal(move.Vector.X)));
                    solver.Add(ctx.MkEq(vars[move.Identifier].Y, vars[move.Other].Y + ctx.MkReal(move.Vector.Y)));
                }
                else if (loc is Between between)
                {
                    if (!vars.ContainsKey(between.Identifier))
                    {
                        vars.Add(between.Identifier, (ctx.MkRealConst($"{between.Identifier}X"), ctx.MkRealConst($"{between.Identifier}Y")));
                    }
                    if (!vars.ContainsKey(between.A))
                    {
                        vars.Add(between.A, (ctx.MkRealConst($"{between.A}X"), ctx.MkRealConst($"{between.A}Y")));
                    }
                    if (!vars.ContainsKey(between.B))
                    {
                        vars.Add(between.B, (ctx.MkRealConst($"{between.B}X"), ctx.MkRealConst($"{between.B}Y")));
                    }

                    // Make the identifiers value equal to half the sum of the other two points
                    solver.Add(ctx.MkEq(vars[between.Identifier].X * 2, vars[between.A].X + vars[between.B].X));
                    solver.Add(ctx.MkEq(vars[between.Identifier].Y * 2, vars[between.A].Y + vars[between.B].Y));
                }
            }

            if(solver.Check() == Status.SATISFIABLE)
            {
                var m = solver.Model;
                var x = m.Evaluate(vars["X"].X);
                var y = m.Evaluate(vars["X"].Y);

                return new($"{x},{y}");
            }

            throw new Exception("Unsolveable");
        }

        interface ILocation
        {
            string Identifier { get; }
            Point GetLoc(List<ILocation> locations);
        }

        class Coord(string identifier, Point p) : ILocation
        {
            public string Identifier { get; } = identifier;
            public Point Point => p;

            public Point GetLoc(List<ILocation> locations) => p;
        }

        class Move(string identifier, string other, Vector v) : ILocation
        {
            public string Identifier { get; } = identifier;
            public string Other => other;
            public Vector Vector => v;

            public Move Flip() => new(other, Identifier, -v);

            public Point GetLoc(List<ILocation> locations)
            {
                return locations.Single(l => l.Identifier == other).GetLoc(locations) + v;
            }
        }

        class Between(string identifier, string a, string b) : ILocation
        {
            public string Identifier { get; } = identifier;
            public string A => a;
            public string B => b;

            public Point GetLoc(List<ILocation> locations)
            {
                return locations.Single(l => l.Identifier == a).GetLoc(locations).GetMidpoint(locations.Single(l => l.Identifier == b).GetLoc(locations));
            }
        }
    }
}
