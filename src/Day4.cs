namespace AdventOfCode2026;

public class Day4 : ISolution
{
    public static int Number => 4;

    public static string Name => "Perilous Pier";

    public static IEnumerable<object> Run()
    {
        var lines = Utils.ReadInput("day4.txt");

        // Part 1
        var requiredInstructions = lines.Select(GetShortestSequenceLength).Sum();
        yield return requiredInstructions;

        // Part 2
        requiredInstructions = GetShortestSequenceLength(string.Join("", lines));
        yield return requiredInstructions;
    }

    private static int GetShortestSequenceLength(string barcode)
    {
        for (var length = 1; length <= barcode.Length; length++)
        {
            var success = true;
            var sequence = barcode[..length].ToCharArray();

            // Check if each chunk can be represented by the current sequence
            foreach (var chunk in ChunkStr(barcode, length))
            {
                for (var i = 0; i < chunk.Length; i++)
                {
                    var colour = chunk[i];
                    if (colour == '?')
                    {
                        continue;
                    }

                    if (sequence[i] == '?')
                    {
                        sequence[i] = colour;
                    }
                    else if (sequence[i] != colour)
                    {
                        success = false;
                        break;
                    }
                }
            }

            if (success)
            {
                return length;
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
