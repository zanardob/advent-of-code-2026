namespace AdventOfCode2026;

public class Day11 : ISolution
{
    public static int Number => 11;

    public static string Name => "Sprawling Warehouse";

    public static IEnumerable<object> Run()
    {
        var lines = Utils.ReadInput("day11.txt");

        // Part 1
        yield return RunSoftware(lines, 2026);

        // Part 2
        yield return RunReverseSoftware(lines, 2026);
    }

    private static long RunSoftware(string[] instructions, long input) =>
        instructions.Aggregate(input, (acc, instruction) => RunInstruction(instruction, acc));

    private static long RunReverseSoftware(string[] instructions, long output) =>
        instructions
            .Reverse()
            .Aggregate(new List<(long Min, long Max)> { (output, output) }, (outputs, instruction) =>
                MergeOverlapping(outputs.SelectMany(o => RunReverseInstruction(instruction, o)).OrderBy(o => o.Min))
                    .ToList()
            )
            .Sum(range => range.Max - range.Min + 1);

    private static long RunInstruction(string instruction, long input)
    {
        var parts = instruction.Split(" = ")[1].Split(' ');

        long result;
        var sign = parts[1];

        if (parts[0] == "acc")
        {
            var number = long.Parse(parts[2]);
            result = sign == "+" ? input + number : input - number;
        }
        else
        {
            var number = long.Parse(parts[0]);
            result = sign == "+" ? number + input : number - input;
        }

        var ifCondition = parts.IndexOf("if");
        if (ifCondition < 0)
        {
            return result;
        }

        var comparison = parts[ifCondition + 2];
        var threshold = long.Parse(parts[ifCondition + 3]);

        return (comparison == ">" ? input > threshold : input < threshold) ? result : input;
    }

    private static IEnumerable<(long Min, long Max)> RunReverseInstruction(
        string instruction,
        (long Min, long Max) range
    )
    {
        var parts = instruction.Split(" = ")[1].Split(' ');

        (long Min, long Max) result;
        var sign = parts[1];

        if (parts[0] == "acc")
        {
            var number = long.Parse(parts[2]);
            result = sign == "+" ? (range.Min - number, range.Max - number) : (range.Min + number, range.Max + number);
        }
        else
        {
            var number = long.Parse(parts[0]);
            result =
                sign == "+"
                    ? (range.Min - number, range.Max - number)
                    // Max and min are intentionally flipped because of the subtraction
                    : (number - range.Max, number - range.Min);
        }

        var ifCondition = parts.IndexOf("if");
        if (ifCondition < 0)
        {
            return [result];
        }

        var comparison = parts[ifCondition + 2];
        var threshold = long.Parse(parts[ifCondition + 3]);

        (long Min, long Max)[] candidates =
            comparison == "<"
                ? [(Math.Max(range.Min, threshold), range.Max), (result.Min, Math.Min(result.Max, threshold - 1))]
                : [(range.Min, Math.Min(range.Max, threshold)), (Math.Max(result.Min, threshold + 1), result.Max)];

        return candidates.Where(r => r.Min <= r.Max);
    }

    private static bool Overlaps((long Min, long Max) rangeA, (long Min, long Max) rangeB) =>
        rangeA.Min <= rangeB.Min ? rangeA.Max >= rangeB.Min - 1 : rangeB.Max >= rangeA.Min - 1;

    private static (long Min, long Max) MergeRanges((long Min, long Max) rangeA, (long Min, long Max) rangeB) =>
        (Math.Min(rangeA.Min, rangeB.Min), Math.Max(rangeA.Max, rangeB.Max));

    private static IEnumerable<(long Min, long Max)> MergeOverlapping(IEnumerable<(long Min, long Max)> source)
    {
        using var enumerator = source.GetEnumerator();
        if (!enumerator.MoveNext())
        {
            yield break;
        }

        var previousRange = enumerator.Current;
        while (enumerator.MoveNext())
        {
            var nextRange = enumerator.Current;
            if (!Overlaps(previousRange, nextRange))
            {
                yield return previousRange;
                previousRange = nextRange;
            }
            else
            {
                previousRange = MergeRanges(previousRange, nextRange);
            }
        }
        yield return previousRange;
    }
}
