namespace AdventOfCode2026.Days;

public static class Day2
{
    private readonly static Dictionary<char, int> Map = new()
    {
        ['r'] = 0,
        ['o'] = 1,
        ['y'] = 2,
        ['g'] = 3,
        ['b'] = 4,
        ['v'] = 5,
    };

    public static int DistanceTo(int from, char colour)
    {
        var movement = Map[colour] - from % 6;
        return movement <= 0 ? movement + 6 : movement;
    }

    public static object Solve1(string[] input)
    {
        var program = input.Single();

        var distance = 0;

        foreach (var colour in program)
        {
            distance += DistanceTo(distance, colour);
        }

        return distance;
    }

    public static object Solve2(string[] input)
    {
        var colours = input.Single().GroupBy(_ => _).ToDictionary(_ => _.Key, _ => _.Count());

        var distance = 0;
        while (colours.Count > 0)
        {
            var (colour, count) = colours.MaxBy(_ => DistanceTo(distance, _.Key));

            distance += DistanceTo(distance, colour);
            distance += (count - 1) * 6;

            colours.Remove(colour);
        }

        return distance;
    }
}
