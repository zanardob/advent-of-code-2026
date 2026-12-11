namespace AdventOfCode2026;

public class Day11 : ISolution
{
    public static int Number => 11;

    public static string Name => "Sprawling Warehouse";

    public static IEnumerable<object> Run()
    {
        var lines = Utils.ReadInput("day11.txt");
        var instructions = lines.Select(ParseInstruction).ToList();

        // Part 1
        yield return RunSoftware(instructions, 2026);

        // Part 2
        yield return RunReverseSoftware(instructions, 2026);
    }

    private static Instruction ParseInstruction(string line)
    {
        var parts = line.Split(" = ")[1].Split(' ');
        var isAdd = parts[0] == "acc";
        var number = long.Parse(isAdd ? parts[2] : parts[0]);

        var ifCondition = parts.IndexOf("if");
        if (ifCondition < 0)
        {
            return new Instruction(isAdd, number);
        }

        var comparison = parts[ifCondition + 2];
        var threshold = long.Parse(parts[ifCondition + 3]);

        return new Instruction(isAdd, number, comparison, threshold);
    }

    private static long RunSoftware(IEnumerable<Instruction> instructions, long input) =>
        instructions.Aggregate(input, (acc, instruction) => RunInstruction(instruction, acc));

    private static long RunReverseSoftware(IEnumerable<Instruction> instructions, long output) =>
        instructions
            .Reverse()
            .Aggregate(new List<(long Min, long Max)> { (output, output) }, (outputs, instruction) =>
                MergeOverlapping(outputs.SelectMany(o => RunReverseInstruction(instruction, o)).OrderBy(o => o.Min))
                    .ToList()
            )
            .Sum(range => range.Max - range.Min + 1);

    private static long RunInstruction(Instruction instruction, long input)
    {
        var result = instruction.IsAdd ? input + instruction.Number : instruction.Number - input;

        if (instruction.Comparison is null)
        {
            return result;
        }

        return (instruction.Comparison == ">" ? input > instruction.Threshold : input < instruction.Threshold)
            ? result
            : input;
    }

    private static IEnumerable<(long Min, long Max)> RunReverseInstruction(
        Instruction instruction,
        (long Min, long Max) range
    )
    {
        (long Min, long Max) result = instruction.IsAdd
            ? (range.Min - instruction.Number, range.Max - instruction.Number)
            // Max and min are intentionally flipped because of the subtraction
            : (instruction.Number - range.Max, instruction.Number - range.Min);

        if (instruction.Comparison is null)
        {
            return [result];
        }

        var threshold = instruction.Threshold;

        (long Min, long Max)[] candidates =
            instruction.Comparison == "<"
                ? [(Math.Max(range.Min, threshold), range.Max), (result.Min, Math.Min(result.Max, threshold - 1))]
                : [(range.Min, Math.Min(range.Max, threshold)), (Math.Max(result.Min, threshold + 1), result.Max)];

        return candidates.Where(r => r.Min <= r.Max);
    }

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

    private static bool Overlaps((long Min, long Max) rangeA, (long Min, long Max) rangeB) =>
        rangeA.Min <= rangeB.Min ? rangeA.Max >= rangeB.Min - 1 : rangeB.Max >= rangeA.Min - 1;

    private static (long Min, long Max) MergeRanges((long Min, long Max) rangeA, (long Min, long Max) rangeB) =>
        (Math.Min(rangeA.Min, rangeB.Min), Math.Max(rangeA.Max, rangeB.Max));

    private sealed record Instruction(bool IsAdd, long Number, string? Comparison = null, long Threshold = 0);
}
