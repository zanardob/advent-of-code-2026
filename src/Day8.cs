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
        yield return 0;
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
