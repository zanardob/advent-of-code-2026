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

        foreach (var instruction in lines)
        {
            ParseInstruction(instructions, instruction);
        }

        foreach (var (location, instruction) in GetDerivedInstructions(instructions).ToList())
        {
            AddInstruction(instructions, location, instruction);
        }

        return instructions;
    }

    private static void ParseInstruction(
        Dictionary<string, List<(string Method, object[] Args)>> instructions,
        string instruction
    )
    {
        var parts = instruction.Split(' ');
        var location = parts[0];

        if (instruction.Contains(" at "))
        {
            var coordinates = ParseCoordinates(parts[3]);
            AddInstruction(instructions, location, (nameof(KnownCoordinates), [coordinates]));
        }
        else if (instruction.Contains(" from "))
        {
            var from = parts[4];
            var translation = ParseCoordinates(parts[2]);
            var reverseTranslation = (-1 * translation.X, -1 * translation.Y);
            AddInstruction(instructions, location, (nameof(Translation), [from, translation]));
            AddInstruction(instructions, from, (nameof(Translation), [location, reverseTranslation]));
        }
        else if (instruction.Contains(" between "))
        {
            var pointA = parts[3];
            var pointB = parts[5];
            AddInstruction(instructions, location, (nameof(Between), [pointA, pointB]));
            AddInstruction(instructions, pointA, (nameof(ReverseBetween), [pointB, location]));
            AddInstruction(instructions, pointB, (nameof(ReverseBetween), [pointA, location]));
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
                var edgeA = (string)instruction[0];
                var edgeB = (string)instruction[1];

                var translationsFromA = instructions[edgeA].Where(i => i.Method == nameof(Translation));
                var translationsFromB = instructions[edgeB].Where(i => i.Method == nameof(Translation));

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
                    var matchingReverseBetweens = instructions[pair.FromA]
                        .Where(i => i.Method == nameof(ReverseBetween))
                        .Where(i => (string)i.Args[0] == pair.FromB)
                        .Select(i => (string)i.Args[1]);

                    foreach (var midpoint in matchingReverseBetweens)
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

    private static (int X, int Y)? Between(Dictionary<string, (int X, int Y)> known, string edgeA, string edgeB) =>
        known.TryGetValue(edgeA, out var a) && known.TryGetValue(edgeB, out var b)
            ? ((a.X + b.X) / 2, (a.Y + b.Y) / 2)
            : null;

    private static (int X, int Y)? ReverseBetween(
        Dictionary<string, (int X, int Y)> known,
        string otherRightLocation,
        string leftLocation
    ) =>
        known.TryGetValue(otherRightLocation, out var otherRight) && known.TryGetValue(leftLocation, out var left)
            ? (2 * left.X - otherRight.X, 2 * left.Y - otherRight.Y)
            : null;

    private static (int X, int Y) ParseCoordinates(string coordinates)
    {
        var parts = coordinates.Split(',').Select(int.Parse).ToList();
        return (parts[0], parts[1]);
    }
}
