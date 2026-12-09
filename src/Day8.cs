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
        yield return NewGetPassword(seed, passwordStart + 100_000_000_000_000, passwordLength);
    }

    private static string NewGetPassword(string seed, long start, int length)
    {
        // Generate the first 100 characters manually
        var password = GetPassword(seed, 1, 100);

        var stepsToRun = new List<List<long>>();
        var startingIndex = start;
        var stepLength = length;

        // For (start=1453, length=16), this gives us a lower bound of 53 steps and an upper bound of 55 steps
        // At step 53, we'll read password at index 52
        // At step 55, we'll read 55 characters
        // So we can now take (start=52, length=53) and repeat the process until (start+length < 100)
        while (startingIndex + stepLength > password.Length)
        {
            // If passwordLength = k*(k+1)/2, where k is number of steps, we solve for k:
            var stepsLowerBound = (int)Math.Floor((Math.Floor(Math.Sqrt(1 + 8 * startingIndex - seed.Length)) - 1) / 2);
            var stepsUpperBound = (int)
                Math.Ceiling((Math.Ceiling(Math.Sqrt(1 + 8 * (startingIndex + stepLength - seed.Length))) - 1) / 2);
            stepsToRun.Add(
                Enumerable
                    .Range((int)stepsLowerBound, (int)(stepsUpperBound - stepsLowerBound + 1))
                    .Select(i => (long)i)
                    .ToList()
            );

            startingIndex = stepsLowerBound - 1;
            stepLength = 2 * stepsUpperBound - stepsLowerBound;
        }

        stepsToRun.Sort((listA, listB) => (int)(listA[0] - listB[0]));

        var passwordSource = password;
        var passwordChunk = "";
        long chunkStart = 0;
        foreach (var stepCluster in stepsToRun)
        {
            foreach (var step in stepCluster)
            {
                passwordChunk += new string(
                    passwordSource.Substring((int)(step - 1 - chunkStart), (int)step).Reverse().ToArray()
                );
            }

            passwordSource = passwordChunk;
            passwordChunk = "";
            chunkStart = seed.Length + (stepCluster[0] - 1) * stepCluster[0] / 2;
        }

        var lastChunkStart = seed.Length + (stepsToRun.Last()[0] - 1) * stepsToRun.Last()[0] / 2;
        return passwordSource.Substring((int)(start - lastChunkStart - 1), length);
    }

    private static string GetPassword(string seed, int start, int length)
    {
        var password = seed;
        var step = 1;

        while (password.Length < start + length)
        {
            password += new string(password.Substring(step - 1, step).Reverse().ToArray());
            step++;
        }

        return password.Substring(start - 1, length);
    }
}
