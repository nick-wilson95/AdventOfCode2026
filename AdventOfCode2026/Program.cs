using AdventOfCode2026.Days;

Solve(3, Day3.Solve1, Day3.Solve2);

static void Solve(int day, Func<string[], object> solver1, Func<string[], object> solver2)
{
    var input = File.ReadAllLines($"./Input/day{day}.txt");

    Console.WriteLine(solver1(input));

    Console.WriteLine(solver2(input));
}