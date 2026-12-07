using System.Collections.Frozen;

namespace AdventOfCode2026.Days;

public static class Day6
{
    public static FrozenDictionary<int, HashSet<int>> ParseInput(string[] input)
    {
        Dictionary<int, HashSet<int>> edges = [];
        void AddEdge(int a, int b)
        {
            if (!edges.TryGetValue(a, out HashSet<int>? set))
            {
                edges[a] = [b];
            }
            else
            {
                set.Add(b);
            }
        }

        foreach (var line in input)
        {
            var parts = line.Split('-', ',').Select(int.Parse).ToArray();

            foreach (var node in parts[1..])
            {
                AddEdge(node, parts[0]);
                AddEdge(parts[0], node);
            }
        }

        return edges.ToFrozenDictionary();
    }

    public static object Solve1(string[] input)
    {
        var edgeLookup = ParseInput(input);

        HashSet<int> seen = [];
        var check = edgeLookup.Where(_ => _.Value.Count is 2).Select(_ => _.Key).ToArray();

        while (check.Length > 1)
        {
            seen.UnionWith(check);
            check = check.SelectMany(_ => edgeLookup[_]).Distinct().Where(_ => !seen.Contains(_)).ToArray();
        }

        return check.Single();
    }

    public static object Solve2(string[] input)
    {
        var edgeLookup = ParseInput(input);

        var size = (int)Math.Sqrt(edgeLookup.Count);
        var grid = Enumerable.Range(0, size).Select(_ => Enumerable.Range(0, size).ToArray()).ToArray();

        var firstcorner = edgeLookup.First(_ => _.Value.Count is 2);

        grid[0][0] = firstcorner.Key;
        grid[0][1] = firstcorner.Value.First();
        grid[1][0] = firstcorner.Value.Last();

        HashSet<int> seen = [firstcorner.Key, firstcorner.Value.First(), firstcorner.Value.Last()];

        for (var i = 2; i < size; i++)
        {
            grid[i][0] = edgeLookup[grid[i - 1][0]].First(_ => !seen.Contains(_) && edgeLookup[_].Count < 4);
            seen.Add(grid[i][0]);
        }

        for (var j = 2; j < size; j++)
        {
            grid[0][j] = edgeLookup[grid[0][j-1]].First(_ => !seen.Contains(_) && edgeLookup[_].Count < 4);
            seen.Add(grid[0][j]);
        }

        for (var i = 1; i < size; i++)
        {
            for (var j = 1; j < size; j++)
            {
                var left = grid[i][j-1];
                var below = grid[i-1][j];
                grid[i][j] = edgeLookup[left].Intersect(edgeLookup[below]).Single(_ => !seen.Contains(_));
                seen.Add(grid[i][j]);

                if (grid[i][j] is 1 or 2 or 3 or 2026)
                {
                    Console.WriteLine($"id: {grid[i][j]}, i: {i}, j: {j}");
                    // I did the rest by hand - fortunately I landed on the correct reflection/rotation, and only had to translate each point
                }
            }
        }

        return 0;
    }
}
