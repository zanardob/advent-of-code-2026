namespace AdventOfCode2026;

public class Day6 : ISolution
{
    public static int Number => 6;

    public static string Name => "Obscured Airfield";

    public static IEnumerable<int> Run()
    {
        var lines = Utils.ReadInput("day6.txt");
        var lightMap = ParseManual(lines);
        var lightCoordinates = new Dictionary<int, (int X, int Y)>
        {
            { 1, (47, 30) },
            { 2, (29, 59) },
            { 3, (56, 35) },
        };

        // Part 1
        yield return GetMiddleConnection(lightMap);

        foreach (var light in lightMap.Keys.Where(id => id > 3))
        {
            var points = PointsSameDistanceFromKnown(lightMap, lightCoordinates, light);
            if (points.Count == 1 && PointsSameDistanceFromKnown(lightMap, lightCoordinates, 2026).Count > 1)
            {
                lightCoordinates.Add(light, points.Single());
            }
        }

        var narrowedCandidates = PointsSameDistanceFromKnown(lightMap, lightCoordinates, 2026);
        Console.WriteLine(narrowedCandidates.Single());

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

    private static int ManhattanDistance(Dictionary<int, HashSet<int>> lightMap, int lightA, int lightB)
    {
        var distance = 1;

        var visited = new HashSet<int> { lightA };
        var currentLights = lightMap[lightA];
        while (true)
        {
            var nextLights = new HashSet<int>();

            foreach (var light in currentLights)
            {
                if (light == lightB)
                {
                    return distance;
                }

                visited.Add(light);

                foreach (var connection in lightMap[light])
                {
                    if (!visited.Contains(connection))
                    {
                        nextLights.Add(connection);
                    }
                }
            }

            currentLights = nextLights;
            distance++;
        }
    }

    private static int ManhattanDistance((int X, int Y) pointA, (int X, int Y) pointB) =>
        Math.Abs(pointA.X - pointB.X) + Math.Abs(pointA.Y - pointB.Y);

    private static HashSet<(int X, int Y)> PointsAtDistance((int X, int Y) start, int distance)
    {
        var points = new HashSet<(int X, int Y)>();
        for (var i = -distance; i <= distance; i++)
        {
            for (var j = -distance; j <= distance; j++)
            {
                var candidatePoint = (start.X + i, start.Y + j);
                if (ManhattanDistance(start, candidatePoint) == distance)
                {
                    points.Add(candidatePoint);
                }
            }
        }
        return points;
    }

    private static HashSet<(int X, int Y)> PointsSameDistanceFromKnown(
        Dictionary<int, HashSet<int>> lightMap,
        Dictionary<int, (int X, int Y)> lightCoordinates,
        int targetId
    )
    {
        var first = lightCoordinates.First();
        var firstDistance = ManhattanDistance(lightMap, first.Key, targetId);

        var distancesToTarget = lightCoordinates
            .Where(light => light.Key != first.Key)
            .ToDictionary(light => light.Key, light => ManhattanDistance(lightMap, light.Key, targetId));

        var candidates = PointsAtDistance(first.Value, firstDistance);
        foreach (var distance in distancesToTarget)
        {
            candidates = candidates
                .Where(point => ManhattanDistance(lightCoordinates[distance.Key], point) == distance.Value)
                .ToHashSet();
        }

        return candidates;
    }
}
