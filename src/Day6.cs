namespace AdventOfCode2026;

public class Day6 : ISolution
{
    public static int Number => 6;

    public static string Name => "Obscured Airfield";

    public static IEnumerable<object> Run()
    {
        var lines = Utils.ReadInput("day6.txt");
        var lightMap = ParseManual(lines);

        // Part 1
        yield return GetCenterLight(lightMap);

        // Part 2
        yield return GetLightPosition(lightMap, 2026);
    }

    private static Dictionary<int, HashSet<int>> ParseManual(IEnumerable<string> manual)
    {
        var lightMap = new Dictionary<int, HashSet<int>>();

        foreach (var instruction in manual)
        {
            var parts = instruction.Split('-');
            var lightId = int.Parse(parts[0]);
            var connections = parts[1].Split(',').Select(int.Parse);
            foreach (var connection in connections)
            {
                AddConnection(lightId, connection);
                AddConnection(connection, lightId);
            }
        }

        return lightMap;

        void AddConnection(int from, int to)
        {
            if (!lightMap.TryGetValue(from, out var neighbors))
            {
                lightMap[from] = neighbors = [];
            }
            neighbors.Add(to);
        }
    }

    private static int GetCenterLight(Dictionary<int, HashSet<int>> lightMap)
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

    private static (int X, int Y) GetLightPosition(Dictionary<int, HashSet<int>> lightMap, int targetId)
    {
        var knownCoordinates = new Dictionary<int, (int X, int Y)>
        {
            { 1, (47, 30) },
            { 2, (29, 59) },
            { 3, (56, 35) },
        };

        var targetCandidates = GetCandidatePositions(lightMap, knownCoordinates, targetId);

        foreach (var light in lightMap.Keys.Where(id => !knownCoordinates.ContainsKey(id)))
        {
            var points = GetCandidatePositions(lightMap, knownCoordinates, light);
            if (points.Count != 1)
            {
                continue;
            }

            var knownPoint = points.Single();
            knownCoordinates.Add(light, knownPoint);

            var distanceToTarget = ManhattanDistance(lightMap, light, targetId);
            targetCandidates.RemoveWhere(point => ManhattanDistance(knownPoint, point) != distanceToTarget);

            if (targetCandidates.Count == 1)
            {
                return targetCandidates.Single();
            }
        }

        return targetCandidates.Single();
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

    private static HashSet<(int X, int Y)> GetPositionsAtDistance((int X, int Y) center, int distance)
    {
        var positions = new HashSet<(int X, int Y)>();
        for (var dx = -distance; dx <= distance; dx++)
        {
            var dy = distance - Math.Abs(dx);
            positions.Add((center.X + dx, center.Y + dy));
            positions.Add((center.X + dx, center.Y - dy));
        }
        return positions;
    }

    private static HashSet<(int X, int Y)> GetCandidatePositions(
        Dictionary<int, HashSet<int>> lightMap,
        Dictionary<int, (int X, int Y)> knownPositions,
        int targetId
    )
    {
        var (firstId, firstPos) = knownPositions.First();
        var candidates = GetPositionsAtDistance(firstPos, ManhattanDistance(lightMap, firstId, targetId));

        foreach (var (knownId, knownPos) in knownPositions.Skip(1))
        {
            var distance = ManhattanDistance(lightMap, knownId, targetId);
            candidates.RemoveWhere(pos => ManhattanDistance(knownPos, pos) != distance);
        }

        return candidates;
    }
}
