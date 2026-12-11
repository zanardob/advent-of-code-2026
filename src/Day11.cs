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

    private static long RunReverseSoftware(string[] instructions, long output)
    {
        var outputs = new List<(long Min, long Max)> { (output, output) };
        foreach (var instruction in instructions.Reverse())
        {
            var newOutputs = outputs
                .SelectMany(o => RunReverseInstruction(instruction, o))
                .OrderBy(o => o.Min)
                .ToList();

            outputs = MergeOverlapping(newOutputs).ToList();
        }

        long inputCount = 0;
        foreach (var (min, max) in outputs)
        {
            inputCount += max - min + 1;
        }
        return inputCount;
    }

    private static long RunInstruction(string instruction, long input)
    {
        var parts = instruction.Split(" = ")[1].Split(' ');

        long output;
        var sign = parts[1];

        if (parts[0] == "acc")
        {
            var number = long.Parse(parts[2]);
            output = sign == "+" ? input + number : input - number;
        }
        else
        {
            var number = long.Parse(parts[0]);
            output = sign == "+" ? number + input : number - input;
        }

        var ifCondition = parts.IndexOf("if");
        if (ifCondition >= 0)
        {
            var comparison = parts[ifCondition + 2];
            var number = long.Parse(parts[ifCondition + 3]);

            if (comparison == ">")
            {
                output = input > number ? output : input;
            }
            else
            {
                output = input < number ? output : input;
            }
        }

        return output;
    }

    private static IEnumerable<(long Min, long Max)> RunReverseInstruction(
        string instruction,
        (long Min, long Max) output
    )
    {
        var parts = instruction.Split(" = ")[1].Split(' ');

        (long Min, long Max) input;
        var sign = parts[1];

        if (parts[0] == "acc")
        {
            var number = long.Parse(parts[2]);
            input =
                sign == "+" ? (output.Min - number, output.Max - number) : (output.Min + number, output.Max + number);
        }
        else
        {
            var number = long.Parse(parts[0]);
            input =
                sign == "+"
                    ? (output.Min - number, output.Max - number)
                    // Max and min are intentionally flipped because of the -1 multiplication
                    : (-1 * (output.Max - number), -1 * (output.Min - number));
        }

        var ifCondition = parts.IndexOf("if");
        if (ifCondition >= 0)
        {
            var comparison = parts[ifCondition + 2];
            var number = long.Parse(parts[ifCondition + 3]);

            if (comparison == "<")
            {
                var splitInput = (Min: Math.Max(output.Min, number), Max: output.Max);
                if (splitInput.Min <= splitInput.Max)
                {
                    yield return splitInput;
                }

                if (input.Min < number)
                {
                    splitInput = (Min: input.Min, Max: Math.Min(input.Max, number - 1));
                    if (splitInput.Min <= splitInput.Max)
                    {
                        yield return splitInput;
                    }
                }
            }
            else if (comparison == ">")
            {
                var splitInput = (Min: output.Min, Max: Math.Min(output.Max, number));
                if (splitInput.Min <= splitInput.Max)
                {
                    yield return splitInput;
                }

                if (input.Max > number)
                {
                    splitInput = (Min: Math.Max(input.Min, number + 1), Max: input.Max);
                    if (splitInput.Min <= splitInput.Max)
                    {
                        yield return splitInput;
                    }
                }
            }
        }
        else
        {
            yield return input;
        }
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
