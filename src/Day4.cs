namespace AdventOfCode2026;

public class Day4 : ISolution
{
    public static int Number => 4;

    public static string Name => "Perilous Pier";

    public static IEnumerable<int> Run()
    {
        var lines = Utils.ReadInput("day4.txt");

        // Part 1
        var requiredInstructions = lines.Select(GetShortestInstructionSequence).Sum();
        yield return requiredInstructions;

        // Part 2
        requiredInstructions = GetShortestInstructionSequence(string.Join("", lines));
        yield return requiredInstructions;
    }

    private static int GetShortestInstructionSequence(string barcode)
    {
        for (var i = 1; i <= barcode.Length; i++)
        {
            var success = true;
            var sequence = barcode[..i].ToCharArray();

            // Check if each chunk can be represented by the current sequence
            foreach (var chunk in ChunkStr(barcode, i))
            {
                for (var j = 0; j < chunk.Length; j++)
                {
                    var colour = chunk[j];
                    if (colour == '?')
                    {
                        continue;
                    }

                    if (sequence[j] == '?')
                    {
                        sequence[j] = colour;
                    }
                    else if (sequence[j] != colour)
                    {
                        success = false;
                        break;
                    }
                }
            }

            if (success)
            {
                return i;
            }
        }

        return int.MaxValue;
    }

    private static IEnumerable<string> ChunkStr(string str, int chunkSize)
    {
        for (var i = 0; i < str.Length; i += chunkSize)
        {
            yield return str.Substring(i, Math.Min(chunkSize, str.Length - i));
        }
    }
}
