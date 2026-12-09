using AdventOfCodeHelpers.Utilities;

namespace AdventOfCode2026
{
    internal class Day06 : CustomDay
    {
        public Dictionary<int, List<int>> Connections = [];
        public int Size;

        public Day06()
        {
            var lights = GetInputLines();

            foreach (var line in lights)
            {
                var split = line.Split('-');
                var start = int.Parse(split[0]);
                var connected = split[1].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(int.Parse);

                Connections.GetOrCreate(start).AddRange(connected);
                foreach (var connect in connected)
                {
                    Connections.GetOrCreate(connect).Add(start);
                }
            }

            Size = (int)Math.Sqrt(Connections.Count);
        }

        public override ValueTask<string> Solve_1()
        {
            var corners = Connections.Where(x => x.Value.Count == 2).ToList();
            var dist = Size - 1;

            List<int> candidates = [];

            foreach (var corner in corners)
            {
                candidates.AddRange(Algorithms.BFS(corner.Key, x => Connections[x], dist));
            }

            return new(candidates.GroupBy(x => x).Single(x => x.Count() == 4).Key.ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            var graph = new ManipulatableGrid<int>(Size);
            var corner = Connections.First(x => x.Value.Count == 2);

            graph[0, 0] = corner.Key;
            graph[0, 1] = corner.Value[0];
            graph[1, 0] = corner.Value[1];

            for (var x = 2; x < Size; x++)
            {
                graph[x, 0] = Connections[graph[x - 1, 0]].Single(n => Connections[n].Count <= 3 && n != graph[x - 2, 0]);
            }

            for (var y = 2; y < Size; y++)
            {
                graph[0, y] = Connections[graph[0, y - 1]].Single(n => Connections[n].Count <= 3 && n != graph[0, y - 2]);
            }

            for (var x = 1; x < Size; x++)
            {
                for (var y = 1; y < Size; y++)
                {
                    graph[x, y] = Connections[graph[x - 1, y]].Intersect(Connections[graph[x, y - 1]]).Single(c => c != graph[x - 1, y - 1]);
                }
            }

            var target1 = new Point(47, 30);
            var target2 = new Point(29, 59);
            var target3 = new Point(56, 35);

            var coord1 = graph.FindCoord(1);
            var coord2 = graph.FindCoord(2);
            var coord3 = graph.FindCoord(3);

            var finalTarget = graph.FindCoord(2026);

            // try flip verts, flip hor, flip diagonal in all combos true/false
            var bools = new[] { false, true};

            foreach (var diag in bools)
            {
                foreach (var hori in bools)
                {
                    foreach (var vert in bools)
                    {
                        var new1 = OrientPoint(coord1, diag, hori, vert);
                        var new2 = OrientPoint(coord2, diag, hori, vert);
                        var new3 = OrientPoint(coord3, diag, hori, vert);

                        var match2 = (new2 - new1) == (target2 - target1);
                        var match3 = (new3 - new1) == (target3 - target1);

                        if(match2 && match3)
                        {
                            var finalTargetOrient = OrientPoint(finalTarget, diag, hori, vert);
                            var endPoint = target1 + (finalTargetOrient - new1);
                            return new(endPoint.ToString());
                        }
                    }
                }
            }

            return new("No match found");
        }

        private Point OrientPoint(Point p, bool diag, bool hori, bool vert)
        {
            var x = vert ? -p.X : p.X;
            var y = hori ? -p.Y : p.Y;
            return diag ? new Point(y, x) : new Point(x, y);
        }
    }
}
