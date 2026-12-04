namespace AdventOfCode2026;

public class Day4 : ISolution
{
    public static int Number => 4;

    public static string Name => "Perilous Pier";

    private const string Colours = "roygbv";

    public static IEnumerable<int> Run()
    {
        var lines = Utils.ReadInput("day4.txt");

        // Part 1
        var requiredInstructions = lines.Select(GetShortestInstructionSequence).Sum();
        yield return requiredInstructions;

        // Part 2
        yield return 0;
    }

    private static int GetShortestInstructionSequence(string barcode)
    {
        for (var i = 1; i <= barcode.Length; i++)
        {
            var permutations = GenerateColourPermutations(i);
            foreach (var permutation in permutations)
            {
                if (IsSequenceMatch(barcode, permutation))
                {
                    return permutation.Length;
                }
            }
        }

        return int.MaxValue;
    }

    private static List<string> GenerateColourPermutations(int length)
    {
        if (length < 1)
        {
            throw new ArgumentException($"{nameof(length)} cannot be less than 1!");
        }

        if (length == 1)
        {
            return Colours.ToCharArray().Select(c => c.ToString()).ToList();
        }

        var permutations = new List<string>();
        foreach (var colour in Colours)
        {
            foreach (var permutation in GenerateColourPermutations(length - 1))
            {
                permutations.Add(colour + permutation);
            }
        }

        return permutations;
    }

    private static bool IsSequenceMatch(string barcode, string instructionSequence)
    {
        var longSequence = string.Join("", Enumerable.Repeat(instructionSequence, barcode.Length));
        return !barcode.Where((colour, i) => colour != '?' && colour != longSequence[i]).Any();
    }
}
