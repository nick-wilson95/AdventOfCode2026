using System.Collections.Frozen;
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Days;

public static class Day7
{
    public static object Solve1(string[] input)
    {
        var instructions = input
            .Select(_ => _.Split(" is "))
            .GroupBy(_ => _[0])
            .ToDictionary(_ => _.Key, _ => _.Select(_ => _[1]))
            .ToFrozenDictionary();

        Dictionary<string, (int x, int y)> locations = [];

        (int x, int y) CalculateLocation(string id)
        {
            if (locations.TryGetValue(id, out var value)) return value;

            var instruction = instructions[id].First();

            if (instruction.Contains("at"))
            {
                var coords = instruction[3..].Split(',').Select(int.Parse).ToArray();

                locations[id] = (coords[0], coords[1]);
            }
            else if (instruction.Contains("from"))
            {
                var parts = instruction.Split(" from ");
                var (x, y) = CalculateLocation(parts[1]);
                var offset = parts[0].Split(',').Select(int.Parse).ToArray();

                locations[id] = (x + offset[0], y + offset[1]);
            }
            else
            {
                var ids = instruction[8..].Split(" and ").ToArray();
                var loc0 = CalculateLocation(ids[0]);
                var loc1 = CalculateLocation(ids[1]);

                locations[id] = ((loc0.x + loc1.x) / 2, (loc0.y + loc1.y) / 2);
            }

            return locations[id];
        }

        return CalculateLocation("SHOVEL");
    }

    public static object Solve2(string[] input)
    {
        Dictionary<string, (int x, int y)> locations = [];
        List<(string id0, int offsetX, int offsetY, string id1)> offsets = [];
        List<(string id0, string id1, string id2)> betweens = [];

        foreach (var line in input)
        {
            var lineParts = line.Split(" is ").ToArray();

            var id = lineParts[0];
            var instruction = lineParts[1];

            if (instruction.Contains("at"))
            {
                var coords = instruction[3..].Split(',').Select(int.Parse).ToArray();
                locations[id] = (coords[0], coords[1]);
                continue;
            }
            else if (instruction.Contains("from"))
            {
                var parts = instruction.Split(" from ");
                var offset = parts[0].Split(',').Select(int.Parse).ToArray();

                offsets.Add((id, offset[0], offset[1], parts[1]));
            }
            else
            {
                var ids = instruction[8..].Split(" and ").ToArray();
                betweens.Add((id, ids[0], ids[1]));
            }
        }

        while (true)
        {
            var before = offsets.Count;
            for (var i = offsets.Count - 1; i >= 0; i--)
            {
                var (id1, offsetX, offsetY, id2) = offsets[i];
                if (locations.ContainsKey(id2))
                {
                    locations[id1] = (locations[id2].x + offsetX, locations[id2].y + offsetY);
                    offsets.RemoveAt(i);
                }
                else if (locations.ContainsKey(id1))
                {
                    locations[id2] = (locations[id1].x - offsetX, locations[id1].y - offsetY);
                    offsets.RemoveAt(i);
                }
            }
            if (offsets.Count == before) break;
        }

        Dictionary<string, HashSet<string>> groups = [];
        void MergeGroups(string id1, string id2)
        {
            var group1 = groups[id1];
            var group2 = groups[id2];

            if (group1!.Contains(id2)) return;

            group1.UnionWith(group2!);
            foreach (var member in group2!)
            {
                groups[member] = group1;
            }
        }

        foreach (var (id0, _, _, id1) in offsets)
        {
            var isMember0 = groups.ContainsKey(id0);
            var isMember1 = groups.ContainsKey(id1);

            if (isMember0 && isMember1)
            {
                MergeGroups(id0, id1);
            }
            else if (isMember0)
            {
                groups[id0]!.Add(id1);
                groups[id1] = groups[id0];
            }
            else if (isMember1)
            {
                groups[id1]!.Add(id0);
                groups[id0] = groups[id1];
            }
            else
            {
                groups[id0] = [id0, id1];
                groups[id1] = groups[id0];
            }
        }

        while (!locations.ContainsKey("X"))
        {
            for (var i = betweens.Count; i >= 0; i--)
            {
                var (b1, b2, b3) = betweens[i];
            }
        }

        return locations["X"];
    }
}
