namespace AdventOfCode2026
{
    internal class Day02 : CustomDay
    {
        private readonly IEnumerable<char> Program;
        private readonly Dictionary<char, Dictionary<char, int>> Distances = [];
        private readonly string Waypoints = "roygbvroygbv";
        private readonly string Longest = "rvbgto";

        public Day02()
        {
            Program = GetInputString().ToCharArray();
            var letters = Waypoints.Distinct().ToList();

            foreach(var c in letters)
            {
                Distances[c] = [];

                foreach(var d in letters)
                {
                    var start = Waypoints.IndexOf(c);
                    var end = Waypoints.IndexOf(d, start + 1);

                    Distances[c][d] = end - start;
                }
            }
        }

        public override ValueTask<string> Solve_1()
        {
            var cur = 'r';
            var total = 0;

            foreach(var c in Program)
            {
                total += Distances[cur][c];
                cur = c;
            }

            return new(total.ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            var sorted = Program.OrderBy(Longest.IndexOf);
            var cur = 'r';
            var total = 0;

            foreach(var c in sorted)
            {
                total += Distances[cur][c];
                cur = c;
            }

            return new(total.ToString());
        }
    }
}
