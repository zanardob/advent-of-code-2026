using System.Reflection;

namespace AdventOfCode2026;

public class Day7 : ISolution
{
    public static int Number => 7;

    public static string Name => "Lava Flows";

    private static Dictionary<string, List<(string Method, object[] Args)>> _locationInstructions = [];
    private static Dictionary<string, (int X, int Y)> _locationCoordinates = [];

    public static IEnumerable<object> Run()
    {
        _locationInstructions.Clear();
        _locationCoordinates.Clear();

        var lines = Utils.ReadInput("day7.txt");
        PopulateObjects(lines);

        // Part 1
        PopulateCoordinates("SHOVEL");
        yield return _locationCoordinates["SHOVEL"];

        // Part 2
        PopulateCoordinates("X");
        yield return _locationCoordinates["X"];
    }

    private static void PopulateObjects(string[] instructions)
    {
        var rightReferences = new Dictionary<string, List<string>>();
        foreach (var instruction in instructions)
        {
            var references = ParseInstruction(instruction);
            foreach (var reference in references)
            {
                if (!rightReferences.TryGetValue(reference, out var value))
                {
                    rightReferences.Add(reference, [instruction]);
                }
                else
                {
                    value.Add(instruction);
                }
            }
        }

        foreach (var (location, reverseInstructions) in rightReferences)
        {
            foreach (var instruction in reverseInstructions)
            {
                ParseReverseInstruction(instruction, location);
            }
        }

        DeriveInstructions();
    }

    private static void DeriveInstructions()
    {
        var derivedInstructions = new List<(string Location, (string Method, object[] Args) Instruction)>();

        foreach (var locationInstructions in _locationInstructions)
        {
            // The reverse pass mirrors each reference under the referenced location, so a shared
            // endpoint or offset always appears as two instructions under the same key. Scanning
            // one location at a time finds every equality.
            var equalLocationPairs = FindEqualLocationPairs(locationInstructions.Value, nameof(Translation), 2, 1)
                .Concat(FindEqualLocationPairs(locationInstructions.Value, nameof(ReverseBetween), 1, 2))
                .Concat(FindEqualLocationPairs(locationInstructions.Value, nameof(ReverseBetween), 2, 1));

            foreach (var (locationA, locationB) in equalLocationPairs)
            {
                AddAliasInstruction(derivedInstructions, locationA, locationB);
            }

            var betweenInstructions = locationInstructions
                .Value.Where(instruction => instruction.Method == nameof(Between))
                .Select(instruction => instruction.Args);

            foreach (var instruction in betweenInstructions)
            {
                var edgeA = (string)instruction[1];
                var edgeB = (string)instruction[2];

                var translationsFromA = _locationInstructions[edgeA].Where(i => i.Method == nameof(Translation));
                var translationsFromB = _locationInstructions[edgeB].Where(i => i.Method == nameof(Translation));

                // The input states the two source edges with opposite offsets (+d and -d), and the
                // reverse pass already inverted one side. Both edges now translate by the same
                // vector, so joining on equal offsets pairs them.
                var matchingPairs = translationsFromA.Join(
                    translationsFromB,
                    a => a.Args[2],
                    b => b.Args[2],
                    (a, b) => (FromA: (string)a.Args[1], FromB: (string)b.Args[1], Offset: a.Args[2])
                );

                foreach (var pair in matchingPairs)
                {
                    var matchingReverseBetweens = _locationInstructions[pair.FromA]
                        .Where(i => i.Method == nameof(ReverseBetween))
                        .Where(i => (string)i.Args[1] == pair.FromB)
                        .Select(i => (string)i.Args[2]);

                    foreach (var match in matchingReverseBetweens)
                    {
                        (string, object[]) matchInstruction = (
                            nameof(Translation),
                            [locationInstructions.Key, match, pair.Offset]
                        );
                        derivedInstructions.Add((locationInstructions.Key, matchInstruction));
                    }
                }
            }
        }

        foreach (var (location, instruction) in derivedInstructions)
        {
            AddInstruction(location, instruction);
        }
    }

    private static string[] ParseInstruction(string instruction)
    {
        var parts = instruction.Split(' ');
        var location = parts[0];

        (string, object[])? parsedInstruction = null;
        string[] rightReferences = [];

        if (instruction.Contains(" at "))
        {
            var coordinates = ParseCoordinates(parts[3]);
            parsedInstruction = (nameof(KnownCoordinates), [location, coordinates]);
        }
        else if (instruction.Contains(" from "))
        {
            var translation = ParseCoordinates(parts[2]);
            var from = parts[4];
            parsedInstruction = (nameof(Translation), [location, from, translation]);
            rightReferences = [from];
        }
        else if (instruction.Contains(" between "))
        {
            var edgeA = parts[3];
            var edgeB = parts[5];
            parsedInstruction = (nameof(Between), [location, edgeA, edgeB]);
            rightReferences = [edgeA, edgeB];
        }

        if (parsedInstruction != null)
        {
            AddInstruction(location, parsedInstruction.Value);
        }

        return rightReferences;
    }

    private static void ParseReverseInstruction(string instruction, string location)
    {
        var parts = instruction.Split(' ');

        (string, object[])? parsedInstruction = null;

        if (instruction.Contains(" from "))
        {
            var (x, y) = ParseCoordinates(parts[2]);
            var translation = (-1 * x, -1 * y);
            var from = parts[0];
            parsedInstruction = (nameof(Translation), [location, from, translation]);
        }
        else if (instruction.Contains(" between "))
        {
            var otherRightLocation = parts[3] == location ? parts[5] : parts[3];
            var leftLocation = parts[0];
            parsedInstruction = (nameof(ReverseBetween), [location, otherRightLocation, leftLocation]);
        }

        if (parsedInstruction != null)
        {
            AddInstruction(location, parsedInstruction.Value);
        }
    }

    private static void PopulateCoordinates(string location)
    {
        while (!_locationCoordinates.ContainsKey(location))
        {
            foreach (var (loc, instructions) in _locationInstructions)
            {
                if (_locationCoordinates.ContainsKey(loc))
                {
                    continue;
                }

                foreach (var instruction in instructions)
                {
                    var (methodName, args) = instruction;
                    var here = typeof(Day7);
                    var method = here.GetMethod(methodName, BindingFlags.Static | BindingFlags.NonPublic)
                        ?? throw new InvalidOperationException($"Method {methodName} not found!");
                    method.Invoke(null, args);

                    if (_locationCoordinates.ContainsKey(loc))
                    {
                        break;
                    }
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

    private static void AddAliasInstruction(
        List<(string Location, (string Method, object[] Args) Instruction)> derivedInstructions,
        string locationA,
        string locationB
    )
    {
        (string, object[]) instructionA = (nameof(Alias), [locationA, locationB]);
        (string, object[]) instructionB = (nameof(Alias), [locationB, locationA]);

        derivedInstructions.Add((locationA, instructionA));
        derivedInstructions.Add((locationB, instructionB));
    }

    private static void AddInstruction(string location, (string Method, object[] Args) instruction)
    {
        if (!_locationInstructions.TryAdd(location, [instruction]))
        {
            _locationInstructions[location].Add(instruction);
        }
    }

    private static void KnownCoordinates(string location, (int X, int Y) coordinates)
    {
        _locationCoordinates[location] = coordinates;
    }

    private static void Translation(string location, string from, (int X, int Y) translation)
    {
        if (!_locationCoordinates.ContainsKey(from))
        {
            return;
        }

        var (x, y) = _locationCoordinates[from];
        _locationCoordinates[location] = (x + translation.X, y + translation.Y);
    }

    private static void Alias(string location, string from)
    {
        if (!_locationCoordinates.ContainsKey(from))
        {
            return;
        }

        _locationCoordinates[location] = _locationCoordinates[from];
    }

    private static void Between(string location, string edgeA, string edgeB)
    {
        if (!_locationCoordinates.ContainsKey(edgeA) || !_locationCoordinates.ContainsKey(edgeB))
        {
            return;
        }

        var coordinatesA = _locationCoordinates[edgeA];
        var coordinatesB = _locationCoordinates[edgeB];
        _locationCoordinates[location] = ((coordinatesA.X + coordinatesB.X) / 2, (coordinatesA.Y + coordinatesB.Y) / 2);
    }

    private static void ReverseBetween(string rightLocation, string otherRightLocation, string leftLocation)
    {
        if (!_locationCoordinates.ContainsKey(otherRightLocation) || !_locationCoordinates.ContainsKey(leftLocation))
        {
            return;
        }

        var coordinatesOtherRight = _locationCoordinates[otherRightLocation];
        var coordinatesLeft = _locationCoordinates[leftLocation];
        _locationCoordinates[rightLocation] = (
            2 * coordinatesLeft.X - coordinatesOtherRight.X,
            2 * coordinatesLeft.Y - coordinatesOtherRight.Y
        );
    }

    private static (int X, int Y) ParseCoordinates(string coordinate)
    {
        var parts = coordinate.Split(',').Select(int.Parse).ToList();
        return (parts[0], parts[1]);
    }
}
