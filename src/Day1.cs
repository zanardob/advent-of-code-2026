namespace AdventOfCode2026;

// -- Day 1: Dusty Shed ---
public static class Day1
{
    public static void Run()
    {
        var lines = Utils.ReadInput("day1.txt");
        var ids = lines.Select(int.Parse);

        var idFrequencies = new Dictionary<int, int>();

        foreach (var id in ids)
        {
            if (!idFrequencies.TryAdd(id, 1))
            {
                idFrequencies[id]++;
            }
        }

        var mostFrequent = idFrequencies
            .OrderByDescending(pair => pair.Value)
            .Take(3)
            .Select(pair => pair.Key)
            .ToList();
        var part1Result = mostFrequent.Aggregate(1, (acc, curr) => acc * curr);
        Console.WriteLine(part1Result);

        var leastFrequent = idFrequencies
            .OrderBy(pair => pair.Value)
            .Take(3)
            .Select(pair => pair.Key)
            .ToList();
        var part2Result = leastFrequent.Aggregate(1, (acc, curr) => acc * curr);
        Console.WriteLine(part2Result);
    }
}
