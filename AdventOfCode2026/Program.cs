using AdventOfCode2026.Days;

Solve(4, Day4.Solve1, Day4.Solve2);

static void Solve(int day, Func<string[], object> solver1, Func<string[], object> solver2)
{
    var input = File.ReadAllLines($"./Input/day{day}.txt");

    Console.WriteLine(solver1(input));

    Console.WriteLine(solver2(input));
}