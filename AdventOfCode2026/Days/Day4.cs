namespace AdventOfCode2026.Days;

public static class Day4
{
    private static bool TryChunkSize(string input, int chunkSize)
    {
        var pattern = new char?[chunkSize];
        var chunks = input.Chunk(chunkSize);
        foreach (var chunk in chunks)
        {
            for (var j = 0; j < chunk.Length; j++)
            {
                if (chunk[j] is '?') continue;
                if (pattern[j] is char c && c != chunk[j]) return false;
                pattern[j] = chunk[j];
            }
        }

        return true;
    }

    public static object Solve1(string[] input)
    {
        static int Solve(string input)
        {
            for (var i = 1; true; i++)
            {
                if (TryChunkSize(input, i)) return i;
            }
        }

        return input.Sum(Solve);
    }

    public static object Solve2(string[] input)
    {
        var concat = string.Join("", input);

        for (var i = 1; true; i++)
        {
            if (TryChunkSize(concat, i)) return i;
        }
    }
}
