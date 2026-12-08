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
        yield return GetCoordinates(instructions, coordinates, "SHOVEL");

        // Part 2
        yield return GetCoordinates(instructions, coordinates, "X");
    }

    private static Dictionary<string, List<Instruction>> ParseInstructions(IEnumerable<string> lines)
    {
        var instructions = new Dictionary<string, List<Instruction>>();

        foreach (var line in lines)
        {
            foreach (var (location, instruction) in GetInstructions(line).ToList())
            {
                AddInstruction(location, instruction);
            }
        }

        foreach (var (location, instruction) in GetDerivedInstructions(instructions).ToList())
        {
            AddInstruction(location, instruction);
        }

        return instructions;

        void AddInstruction(string location, Instruction instruction)
        {
            if (!instructions.TryAdd(location, [instruction]))
            {
                instructions[location].Add(instruction);
            }
        }
    }

    private static IEnumerable<(string Location, Instruction Instruction)> GetInstructions(string line)
    {
        var parts = line.Split(' ');
        var location = parts[0];

        if (line.Contains(" at "))
        {
            var coordinates = ParseCoordinates(parts[3]);

            yield return (location, new KnownCoordinates(coordinates));
        }
        else if (line.Contains(" from "))
        {
            var from = parts[4];
            var offset = ParseCoordinates(parts[2]);
            var reverseOffset = (-offset.X, -offset.Y);

            yield return (location, new Translation(from, offset));
            yield return (from, new Translation(location, reverseOffset));
        }
        else if (line.Contains(" between "))
        {
            var pointA = parts[3];
            var pointB = parts[5];

            yield return (location, new Between(pointA, pointB));
            yield return (pointA, new ReverseBetween(pointB, location));
            yield return (pointB, new ReverseBetween(pointA, location));
        }
    }

    private static (int X, int Y) ParseCoordinates(string coordinates)
    {
        var parts = coordinates.Split(',').Select(int.Parse).ToList();
        return (parts[0], parts[1]);
    }

    private static IEnumerable<(string Location, Instruction Instruction)> GetDerivedInstructions(
        Dictionary<string, List<Instruction>> instructions
    )
    {
        foreach (var (location, locationInstructions) in instructions)
        {
            // If two instructions for this point share a translation or midpoint, their other points have the same coordinates.
            var equalLocationPairs = FindEqualLocationPairs(
                    locationInstructions.OfType<Translation>(),
                    i => i.Offset,
                    i => i.From
                )
                .Concat(
                    FindEqualLocationPairs(
                        locationInstructions.OfType<ReverseBetween>(),
                        i => i.OtherEnd,
                        i => i.Midpoint
                    )
                )
                .Concat(
                    FindEqualLocationPairs(
                        locationInstructions.OfType<ReverseBetween>(),
                        i => i.Midpoint,
                        i => i.OtherEnd
                    )
                );

            foreach (var (locationA, locationB) in equalLocationPairs)
            {
                yield return (locationA, new Alias(locationB));
                yield return (locationB, new Alias(locationA));
            }

            foreach (var (pointA, pointB) in locationInstructions.OfType<Between>())
            {
                var translationsFromA = instructions[pointA].OfType<Translation>();
                var translationsFromB = instructions[pointB].OfType<Translation>();

                // If both endpoints have the same offset from two other points, the four points form a parallelogram.
                // The midpoints of those two segments share that offset.
                var matchingPairs = translationsFromA.Join(
                    translationsFromB,
                    a => a.Offset,
                    b => b.Offset,
                    (a, b) => (FromA: a.From, FromB: b.From, a.Offset)
                );

                foreach (var (fromA, fromB, offset) in matchingPairs)
                {
                    var midpoints = instructions[fromA]
                        .OfType<ReverseBetween>()
                        .Where(i => i.OtherEnd == fromB)
                        .Select(i => i.Midpoint);

                    foreach (var midpoint in midpoints)
                    {
                        yield return (location, new Translation(midpoint, offset));
                    }
                }
            }
        }
    }

    private static IEnumerable<(string LocationA, string LocationB)> FindEqualLocationPairs<TInstruction, TKey>(
        IEnumerable<TInstruction> instructions,
        Func<TInstruction, TKey> groupKey,
        Func<TInstruction, string> targetLocation
    ) =>
        instructions
            .GroupBy(groupKey)
            .Where(group => group.Count() > 1)
            .Select(group => (targetLocation(group.First()), targetLocation(group.ElementAt(1))));

    private static (int X, int Y) GetCoordinates(
        Dictionary<string, List<Instruction>> instructions,
        Dictionary<string, (int X, int Y)> coordinates,
        string target
    )
    {
        while (!coordinates.ContainsKey(target))
        {
            foreach (var (location, locationInstructions) in instructions)
            {
                if (coordinates.ContainsKey(location))
                {
                    continue;
                }

                foreach (var instruction in locationInstructions)
                {
                    if (Evaluate(instruction, coordinates) is { } position)
                    {
                        coordinates[location] = position;
                        break;
                    }
                }
            }
        }

        return coordinates[target];
    }

    private static (int X, int Y)? Evaluate(Instruction instruction, Dictionary<string, (int X, int Y)> known) =>
        instruction switch
        {
            KnownCoordinates(var coordinates) => coordinates,
            Alias(var from) => known.TryGetValue(from, out var c) ? c : null,
            Translation(var from, var offset) => known.TryGetValue(from, out var c)
                ? (c.X + offset.X, c.Y + offset.Y)
                : null,
            Between(var pointA, var pointB) => known.TryGetValue(pointA, out var a)
            && known.TryGetValue(pointB, out var b)
                ? ((a.X + b.X) / 2, (a.Y + b.Y) / 2)
                : null,
            ReverseBetween(var otherEnd, var midpoint) => known.TryGetValue(otherEnd, out var other)
            && known.TryGetValue(midpoint, out var mid)
                ? (2 * mid.X - other.X, 2 * mid.Y - other.Y)
                : null,
            _ => null,
        };

    // csharpier-ignore-start
    private abstract record Instruction;

    private sealed record KnownCoordinates((int X, int Y) Coordinates) : Instruction;
    private sealed record Alias(string From) : Instruction;
    private sealed record Translation(string From, (int X, int Y) Offset) : Instruction;
    private sealed record Between(string PointA, string PointB) : Instruction;
    private sealed record ReverseBetween(string OtherEnd, string Midpoint) : Instruction;
    // csharpier-ignore-end
}
