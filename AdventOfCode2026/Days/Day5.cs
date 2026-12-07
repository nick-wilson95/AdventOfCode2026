namespace AdventOfCode2026.Days;

public static class Day5
{
    private static int Apply(string button, int number) => button switch
    {
        "bksp" => number / 10,
        "oct" => int.Parse(Convert.ToString(number, 8)),
        ['*', var c] => number * (c - '0'),
        ['/', var c] => number / (c - '0'),
        [var c1, '-', '>', var c2] => int.Parse(number.ToString().Replace(c1, c2)),
        var x => number * 10 + int.Parse(x)
    };

    public static object Solve1(string[] input)
    {
        var buttons = input.Single().Split(' ').Select(_ => _[1..^1]).ToArray();

        HashSet<int> attainable = [0];
        for (var i = 0; i < 3; i++)
        {
            foreach (var number in attainable.ToArray())
            {
                foreach (var button in buttons)
                {
                    attainable.Add(Apply(button, number));
                }
            }
        }

        return attainable.Sum();
    }

    public static object Solve2(string[] input)
    {
        var buttons = input.Single().Split(' ').Select(_ => _[1..^1]).ToArray();

        HashSet<int> attainable = [];
        HashSet<int> check = [0];

        while (check.Count > 0)
        {
            var checkCopy = check.ToArray();
            attainable.UnionWith(check);
            check.Clear();

            foreach (var number in checkCopy)
            {
                foreach (var button in buttons)
                {
                    var result = Apply(button, number);
                    if (result > 9999) continue;
                    if (attainable.Contains(result)) continue;

                    check.Add(result);
                }
            }
        }

        return attainable.Sum();
    }
}
