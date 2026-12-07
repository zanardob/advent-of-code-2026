namespace AdventOfCode2026;

public class Day7 : ISolution
{
    public static int Number => 7;

    public static string Name => "Lava Flows";

    private static Dictionary<string, (string, object[])> _locationInstructions = [];

    private static Dictionary<string, (int X, int Y)> _locationCoordinates = [];

    private static Stack<string> _requisites = new();

    public static IEnumerable<object> Run()
    {
        var lines = Utils.ReadInput("day7.txt");
        PopulateObjects(lines);

        // Part 1
        yield return 0;

        // Part 2
        yield return 0;
    }

    private static void PopulateObjects(string[] instructions)
    {
        foreach (var instruction in instructions)
        {
            ParseInstruction(instruction);
        }
    }

    private static void ParseInstruction(string instruction)
    {
        var parts = instruction.Split(' ');

        var location = parts[0];

        if (instruction.Contains(" at "))
        {
            var coordinates = ParseCoordinates(parts[3]);
            _locationInstructions[location] = (nameof(KnownCoordinate), [location, coordinates]);
        }
        else if (instruction.Contains(" from "))
        {
            var translation = ParseCoordinates(parts[2]);
            var from = parts[4];
            _locationInstructions[location] = (nameof(Translation), [location, from, translation]);
        }
        else if (instruction.Contains(" between "))
        {
            var edgeA = parts[3];
            var edgeB = parts[5];
            _locationInstructions[location] = (nameof(Between), [location, edgeA, edgeB]);
        }
    }

    private static void KnownCoordinate(string location, (int X, int Y) coordinates)
    {
        _locationCoordinates[location] = coordinates;
    }

    private static void Translation(string location, string from, (int X, int Y) translation)
    {
        if (_locationCoordinates.ContainsKey(from))
        {
            var (x, y) = _locationCoordinates[from];
            _locationCoordinates[location] = (x + translation.X, y + translation.Y);
            return;
        }

        _requisites.Push(from);
    }

    private static void Between(string location, string edgeA, string edgeB)
    {
        if (_locationCoordinates.ContainsKey(edgeA) && _locationCoordinates.ContainsKey(edgeB))
        {
            var coordinatesA = _locationCoordinates[edgeA];
            var coordinatesB = _locationCoordinates[edgeB];
            _locationCoordinates[location] = (
                (coordinatesA.X + coordinatesB.X) / 2,
                (coordinatesA.Y + coordinatesB.Y) / 2
            );
            return;
        }

        if (!_locationCoordinates.ContainsKey(edgeA))
        {
            _requisites.Push(edgeA);
        }
        if (!_locationCoordinates.ContainsKey(edgeB))
        {
            _requisites.Push(edgeB);
        }
    }

    private static (int X, int Y) ParseCoordinates(string coordinate)
    {
        var parts = coordinate.Split(',').Select(int.Parse).ToList();
        return (parts[0], parts[1]);
    }
}
