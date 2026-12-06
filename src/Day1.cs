namespace AdventOfCode2026;

public class Day1 : ISolution
{
    public static int Number => 1;

    public static string Name => "Dusty Shed";

    public static IEnumerable<object> Run()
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

        // Part 1
        var mostFrequent = idFrequencies
            .OrderByDescending(pair => pair.Value)
            .Take(3)
            .Select(pair => pair.Key)
            .ToList();
        var part1Result = mostFrequent.Aggregate(1, (acc, curr) => acc * curr);
        yield return part1Result;

        // Part 2
        var leastFrequent = idFrequencies.OrderBy(pair => pair.Value).Take(3).Select(pair => pair.Key).ToList();
        var part2Result = leastFrequent.Aggregate(1, (acc, curr) => acc * curr);
        yield return part2Result;
    }
}
