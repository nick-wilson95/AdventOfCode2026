namespace AdventOfCode2026.Days;

public static class Day1
{
    public static object Solve1(string[] input) => input
        .GroupBy(_ => _)
        .OrderByDescending(_ => _.Count())
        .Take(3)
        .Select(_ => int.Parse(_.Key))
        .Aggregate(1, (a, b) => a * b);

    public static object Solve2(string[] input) => input
        .GroupBy(_ => _)
        .OrderBy(_ => _.Count())
        .Take(3)
        .Select(_ => int.Parse(_.Key))
        .Aggregate(1, (a, b) => a * b);
}
