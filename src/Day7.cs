using System.Reflection;

namespace AdventOfCode2026;

public class Day7 : ISolution
{
    public static int Number => 7;

    public static string Name => "Lava Flows";

    public static IEnumerable<object> Run()
    {
        var lines = Utils.ReadInput("day7.txt");
        var instructions = ParseInstructions(lines);
        var coordinates = new Dictionary<string, (int X, int Y)>();

        // Part 1
        PopulateCoordinates(instructions, coordinates, "SHOVEL");
        yield return coordinates["SHOVEL"];

        // Part 2
        PopulateCoordinates(instructions, coordinates, "X");
        yield return coordinates["X"];
    }

    private static Dictionary<string, List<(string Method, object[] Args)>> ParseInstructions(IEnumerable<string> lines)
    {
        var instructions = new Dictionary<string, List<(string Method, object[] Args)>>();

        foreach (var line in lines)
        {
            foreach (var (location, instruction) in GetInstructions(line).ToList())
            {
                AddInstruction(instructions, location, instruction);
            }
        }

        foreach (var (location, instruction) in GetDerivedInstructions(instructions).ToList())
        {
            AddInstruction(instructions, location, instruction);
        }

        return instructions;
    }

    private static IEnumerable<(string Location, (string Method, object[] Args) Instruction)> GetInstructions(
        string line
    )
    {
        var parts = line.Split(' ');
        var location = parts[0];

        if (line.Contains(" at "))
        {
            var coordinates = ParseCoordinates(parts[3]);
            yield return (location, (nameof(KnownCoordinates), [coordinates]));
        }
        else if (line.Contains(" from "))
        {
            var from = parts[4];
            var translation = ParseCoordinates(parts[2]);
            var reverseTranslation = (-1 * translation.X, -1 * translation.Y);

            yield return (location, (nameof(Translation), [from, translation]));
            yield return (from, (nameof(Translation), [location, reverseTranslation]));
        }
        else if (line.Contains(" between "))
        {
            var pointA = parts[3];
            var pointB = parts[5];

            yield return (location, (nameof(Between), [pointA, pointB]));
            yield return (pointA, (nameof(ReverseBetween), [pointB, location]));
            yield return (pointB, (nameof(ReverseBetween), [pointA, location]));
        }
    }

    private static IEnumerable<(string Location, (string Method, object[] Args) Instruction)> GetDerivedInstructions(
        Dictionary<string, List<(string Method, object[] Args)>> instructions
    )
    {
        foreach (var (location, rules) in instructions)
        {
            // If two instructions for this point share a translation or midpoint, their other points have the same coordinates.
            var equalLocationPairs = FindEqualLocationPairs(rules, nameof(Translation), 1, 0)
                .Concat(FindEqualLocationPairs(rules, nameof(ReverseBetween), 0, 1))
                .Concat(FindEqualLocationPairs(rules, nameof(ReverseBetween), 1, 0));

            foreach (var (locationA, locationB) in equalLocationPairs)
            {
                yield return (locationA, (nameof(Alias), [locationB]));
                yield return (locationB, (nameof(Alias), [locationA]));
            }

            var betweenInstructions = rules
                .Where(instruction => instruction.Method == nameof(Between))
                .Select(instruction => instruction.Args);

            foreach (var instruction in betweenInstructions)
            {
                var pointA = (string)instruction[0];
                var pointB = (string)instruction[1];

                var translationsFromA = instructions[pointA].Where(i => i.Method == nameof(Translation));
                var translationsFromB = instructions[pointB].Where(i => i.Method == nameof(Translation));

                // If both endpoints have the same offset from two other points, the four points form a parallelogram.
                // The midpoints of those two segments share that offset.
                var matchingPairs = translationsFromA.Join(
                    translationsFromB,
                    a => a.Args[1],
                    b => b.Args[1],
                    (a, b) => (FromA: (string)a.Args[0], FromB: (string)b.Args[0], Offset: a.Args[1])
                );

                foreach (var pair in matchingPairs)
                {
                    var midpoints = instructions[pair.FromA]
                        .Where(i => i.Method == nameof(ReverseBetween))
                        .Where(i => (string)i.Args[0] == pair.FromB)
                        .Select(i => (string)i.Args[1]);

                    foreach (var midpoint in midpoints)
                    {
                        yield return (location, (nameof(Translation), [midpoint, pair.Offset]));
                    }
                }
            }
        }
    }

    private static void PopulateCoordinates(
        Dictionary<string, List<(string Method, object[] Args)>> instructions,
        Dictionary<string, (int X, int Y)> coordinates,
        string location
    )
    {
        while (!coordinates.ContainsKey(location))
        {
            foreach (var (loc, locationInstructions) in instructions)
            {
                if (coordinates.ContainsKey(loc))
                {
                    continue;
                }

                foreach (var instruction in locationInstructions)
                {
                    var (methodName, args) = instruction;
                    var method = typeof(Day7).GetMethod(methodName, BindingFlags.Static | BindingFlags.NonPublic)
                        ?? throw new InvalidOperationException($"Method {methodName} not found!");
                    var coordinate = ((int X, int Y)?)method.Invoke(null, [coordinates, .. args]);

                    if (coordinate is not { } position)
                    {
                        continue;
                    }

                    coordinates[loc] = position;
                    break;
                }
            }
        }
    }

    private static IEnumerable<(string LocationA, string LocationB)> FindEqualLocationPairs(
        IEnumerable<(string Method, object[] Args)> instructions,
        string methodName,
        int groupIndex,
        int targetIndex
    )
    {
        return instructions
            .Where(instruction => instruction.Method == methodName)
            .Select(instruction => instruction.Args)
            .GroupBy(args => args[groupIndex])
            .Where(group => group.Count() > 1)
            .Select(group => ((string)group.First()[targetIndex], (string)group.ElementAt(1)[targetIndex]));
    }

    private static void AddInstruction(
        Dictionary<string, List<(string Method, object[] Args)>> instructions,
        string location,
        (string Method, object[] Args) instruction
    )
    {
        if (!instructions.TryAdd(location, [instruction]))
        {
            instructions[location].Add(instruction);
        }
    }

    private static (int X, int Y)? KnownCoordinates(
        Dictionary<string, (int X, int Y)> known,
        (int X, int Y) coordinates
    ) => coordinates;

    private static (int X, int Y)? Translation(
        Dictionary<string, (int X, int Y)> known,
        string from,
        (int X, int Y) translation
    ) => known.TryGetValue(from, out var c) ? (c.X + translation.X, c.Y + translation.Y) : null;

    private static (int X, int Y)? Alias(Dictionary<string, (int X, int Y)> known, string from) =>
        known.TryGetValue(from, out var c) ? c : null;

    private static (int X, int Y)? Between(Dictionary<string, (int X, int Y)> known, string pointA, string pointB) =>
        known.TryGetValue(pointA, out var a) && known.TryGetValue(pointB, out var b)
            ? ((a.X + b.X) / 2, (a.Y + b.Y) / 2)
            : null;

    private static (int X, int Y)? ReverseBetween(
        Dictionary<string, (int X, int Y)> known,
        string otherEnd,
        string midpoint
    ) =>
        known.TryGetValue(otherEnd, out var other) && known.TryGetValue(midpoint, out var mid)
            ? (2 * mid.X - other.X, 2 * mid.Y - other.Y)
            : null;

    private static (int X, int Y) ParseCoordinates(string coordinates)
    {
        var parts = coordinates.Split(',').Select(int.Parse).ToList();
        return (parts[0], parts[1]);
    }
}
