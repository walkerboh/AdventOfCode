namespace AdventOfCodeHelpers;

public static class Algorithms
{
    public static IEnumerable<T> BFS<T>(T root, Func<T, IEnumerable<T>> getNeighbors, int depth)
    {
        HashSet<T> visited = [root];
        List<T> currentLevel = [root];

        for (var level = 0; level < depth && currentLevel.Count > 0; level++)
        {
            List<T> nextLevel = [];

            foreach (var node in currentLevel)
            {
                foreach (var neighbor in getNeighbors(node) ?? [])
                {
                    if (visited.Add(neighbor))
                    {
                        nextLevel.Add(neighbor);
                    }
                }
            }

            currentLevel = nextLevel;
        }

        return currentLevel;
    }
}
