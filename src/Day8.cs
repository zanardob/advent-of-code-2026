using System.Text;

namespace AdventOfCode2026;

public class Day8 : ISolution
{
    public static int Number => 8;

    public static string Name => "Word Pass";

    public static IEnumerable<object> Run()
    {
        var lines = Utils.ReadInput("day8.txt");
        var seed = lines[0].Split("Seed: ")[1];
        var passwordStart = int.Parse(lines[1].Split("Password start: ")[1]);
        var passwordLength = int.Parse(lines[2].Split("Password length: ")[1]);

        // Part 1
        yield return GetPassword(seed, passwordStart, passwordLength);

        // Part 2
        yield return GetPassword(seed, passwordStart + 100_000_000_000_000, passwordLength);
    }

    private static string GetPassword(string seed, long start, int length)
    {
        var window = BuildFirstWindow(seed);

        var stepRanges = new Stack<(int FirstStep, int LastStep)>();
        var sliceOffset = start;
        var sliceLength = (long)length;

        // Step k reads k characters starting at index k - 1.
        // To run steps [firstStep..lastStep], we need the slice from (firstStep - 1) of length (2 * lastStep - firstStep).
        while (sliceOffset + sliceLength > window.Length)
        {
            var firstStep = GetStepAtOffset(sliceOffset - seed.Length, Math.Floor);
            var lastStep = GetStepAtOffset(sliceOffset + sliceLength - seed.Length, Math.Ceiling);

            stepRanges.Push((firstStep, lastStep));

            sliceOffset = firstStep - 1;
            sliceLength = 2L * lastStep - firstStep;
        }

        var nextWindow = new StringBuilder();
        long windowOffset = 0;
        foreach (var (firstStep, lastStep) in stepRanges)
        {
            for (var step = firstStep; step <= lastStep; step++)
            {
                nextWindow.Append(ReverseSubstring(window, (int)(step - 1 - windowOffset), step));
            }

            window = nextWindow.ToString();
            nextWindow.Clear();
            windowOffset = seed.Length + GetOffsetAtStep(firstStep);
        }

        return window.Substring((int)(start - windowOffset - 1), length);
    }

    private static string BuildFirstWindow(string seed)
    {
        var window = seed;
        const int minLength = 100;
        for (var step = 1; window.Length < minLength; step++)
        {
            window += ReverseSubstring(window, step - 1, step);
        }

        return window;
    }

    private static string ReverseSubstring(string text, int start, int length) =>
        new(text.Substring(start, length).Reverse().ToArray());

    // Characters added before this step: 1 + 2 + ... + (step - 1)
    private static long GetOffsetAtStep(int step) => (step - 1L) * step / 2;

    // Inverse of offset = step * (step + 1) / 2, solving for step
    private static int GetStepAtOffset(long offset, Func<double, double> roundFunc) =>
        (int)roundFunc((Math.Sqrt(1 + 8 * offset) - 1) / 2);
}
