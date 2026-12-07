namespace AdventOfCode2026.Days;

public static class Day3
{
    public static object Solve1(string[] input)
    {
        var grid = input.Select(row => row.Select(_ => _ is '#').ToArray()).ToArray();

        var result = 0;
        for (var i = 0; i < grid.Length; i++)
        {
            for (var j = i + 1; j < grid.Length; j++)
            {
                for (var k = 0; k < grid.Length - (j - i); k++)
                {
                    if (grid[i][k] && grid[j][k] && grid[i][k + j - i] && grid[j][k + j - i])
                    {
                        result++;
                    }
                }
            }
        }

        return result;
    }

    public static object Solve2(string[] input)
    {
        var grid = input.Select(row => row.Select(_ => _ is '#').ToArray()).ToArray();

        var points = new List<(int i, int j)>();
        for (var i = 0; i < grid.Length; i++)
        {
            for (var j = 0; j < grid[0].Length; j++)
            {
                if (grid[i][j]) points.Add((i, j));
            }
        }

        var result = 0;
        for (var i = 0; i < points.Count; i++)
        {
            for (var j = i + 1; j < points.Count; j++)
            {
                var p1 = points[i];
                var p2 = points[j];

                if (p2.j <= p1.j) continue;

                bool IsAPoint(int i, int j) => i >= 0 && i < grid.Length && j >= 0 && j < grid[i].Length && grid[i][j];

                var p3 = (i: p1.i + p2.j - p1.j, j: p1.j + p1.i - p2.i);
                if (!IsAPoint(p3.i, p3.j)) continue;

                var p4 = (i: p3.i + p2.i - p1.i, j: p3.j + p2.j - p1.j);
                if (IsAPoint(p4.i, p4.j)) result++;
            }
        }

        return result;
    }
}
