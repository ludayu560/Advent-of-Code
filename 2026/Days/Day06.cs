namespace AdventOfCode2026.Days;

internal sealed class Day06 : IPuzzle
{
    public object Part1(string input)
    {
        List<string> lines = Utils.SplitLines(input);
        Dictionary<int, HashSet<int>> map = [];

        foreach (string line in lines)
        {
            string[] parts = line.Split('-', 2);
            int light = int.Parse(parts[0]);
            HashSet<int> neighbors = GetNeighbors(light);

            foreach (string connection in parts[1].Split(','))
            {
                int neighbor = int.Parse(connection);
                neighbors.Add(neighbor);
                GetNeighbors(neighbor).Add(light);
            }
        }

        return FindCenter(map);

        HashSet<int> GetNeighbors(int light)
        {
            if (!map.TryGetValue(light, out var neighbors))
            {
                neighbors = [];
                map.Add(light, neighbors);
            }

            return neighbors;
        }
    }

    public object Part2(string input)
    {
        return new NotImplementedException();
    }

    private static int FindCenter(Dictionary<int, HashSet<int>> graph)
    {
        if (graph.Count == 1)
            return graph.Keys.Single();

        var queue = new Queue<int>();
        var distances = new Dictionary<int, int>();

        // find corners
        foreach (var (light, neighbors) in graph)
        {
            if (neighbors.Count == 2)
            {
                distances.Add(light, 0);
                queue.Enqueue(light);
            }
        }

        while (queue.TryDequeue(out int light))
        {
            int nextDistance = distances[light] + 1;

            foreach (int neighbor in graph[light])
            {
                // Add the distance and enqueue only on the first visit.
                if (distances.TryAdd(neighbor, nextDistance))
                    queue.Enqueue(neighbor);
            }
        }

        return distances.MaxBy(entry => entry.Value).Key;
    }
}
