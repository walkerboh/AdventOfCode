namespace AdventOfCode2026
{
    internal class Day01 : CustomDay
    {
        private readonly List<IGrouping<int, int>> GroupedContainers;

        public Day01()
        {
            GroupedContainers = [.. GetInputLines().Select(int.Parse).GroupBy(x => x)];
        }

        public override ValueTask<string> Solve_1()
        {
            return new(CalcIds(GroupedContainers.OrderByDescending(x => x.Count()).Take(3)));
        }

        public override ValueTask<string> Solve_2()
        {
            return new(CalcIds(GroupedContainers.OrderBy(x => x.Count()).Take(3)));
        }

        private static string CalcIds(IEnumerable<IGrouping<int, int>> input) => input.Aggregate(1, (tot, cur) => tot * cur.Key).ToString();
    }
}
