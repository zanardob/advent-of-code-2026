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
            var forwardNeighbours = connections.Except([sideA, sideB]).ToList();
            (sideA, sideB) = (forwardNeighbours[0], forwardNeighbours[1]);

            current = lightMap[sideA].Intersect(lightMap[sideB]).Single(id => id != current);
            connections = lightMap[current];

            diagonal.Add(current);
        } while (connections.Count > 2);

        return diagonal[diagonal.Count / 2];
    }

    private static (int X, int Y) GetLightPosition(Dictionary<int, HashSet<int>> lightMap, int targetId)
    {
        var knownPositions = new Dictionary<int, (int X, int Y)>
        {
            { 1, (47, 30) },
            { 2, (29, 59) },
            { 3, (56, 35) },
        };

        var targetCandidates = GetCandidatePositions(lightMap, knownPositions, targetId);

        foreach (var light in lightMap.Keys.Where(id => !knownPositions.ContainsKey(id)))
        {
            var candidates = GetCandidatePositions(lightMap, knownPositions, light);
            if (candidates.Count != 1)
            {
                continue;
            }

            var position = candidates.Single();
            knownPositions.Add(light, position);

            var distanceToTarget = ManhattanDistance(lightMap, light, targetId);
            targetCandidates.RemoveWhere(pos => ManhattanDistance(position, pos) != distanceToTarget);

            if (targetCandidates.Count == 1)
            {
                return targetCandidates.Single();
            }
        }

        return targetCandidates.Single();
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

                foreach (var connection in lightMap[light])
                {
                    if (visited.Add(connection))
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
}
