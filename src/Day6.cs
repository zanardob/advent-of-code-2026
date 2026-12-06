namespace AdventOfCode2026;

public class Day6 : ISolution
{
    public static int Number => 6;

    public static string Name => "Obscured Airfield";

    public static IEnumerable<int> Run()
    {
        var lines = Utils.ReadInput("day6.txt");
        var lightMap = ParseManual(lines);

        // Part 1
        yield return GetMiddleConnection(lightMap);

        // Part 2
        yield return 0;
    }

    private static Dictionary<int, HashSet<int>> ParseManual(IEnumerable<string> manual)
    {
        var lightMap = new Dictionary<int, HashSet<int>>();
        foreach (var instruction in manual)
        {
            var lightId = int.Parse(instruction.Split("-")[0]);
            var connections = instruction.Split("-")[1].Split(",").Select(int.Parse).ToHashSet();

            if (!lightMap.TryAdd(lightId, connections))
            {
                foreach (var connection in connections)
                {
                    lightMap[lightId].Add(connection);
                }
            }

            foreach (var connection in connections)
            {
                if (!lightMap.TryAdd(connection, [lightId]))
                {
                    lightMap[connection].Add(lightId);
                }
            }
        }

        return lightMap;
    }

    private static int GetMiddleConnection(Dictionary<int, HashSet<int>> lightMap)
    {
        // Start from an edge and walk diagonally
        var current = lightMap.First(light => light.Value.Count == 2).Key;
        var connections = lightMap[current];
        var sideA = -1;
        var sideB = -1;

        var diagonal = new List<int> { current };

        do
        {
            var forwardNeighbours = connections.Where(id => id != sideA && id != sideB).ToList();
            sideA = forwardNeighbours.First();
            sideB = forwardNeighbours.Last();

            current = lightMap[sideA].Intersect(lightMap[sideB]).Single(id => id != current);
            connections = lightMap[current];

            diagonal.Add(current);
        } while (connections.Count > 2);

        return diagonal[diagonal.Count / 2];
    }
}
