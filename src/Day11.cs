namespace AdventOfCode2026;

public class Day11 : ISolution
{
    public static int Number => 11;

    public static string Name => "Sprawling Warehouse";

    public static IEnumerable<object> Run()
    {
        var lines = Utils.ReadInput("day11.txt");

        // Part 1
        yield return lines.Aggregate(2026L, (acc, instruction) => RunInstruction(instruction, acc));

        // Part 2
        yield return 0;
    }

    private static long RunInstruction(string instruction, long acc)
    {
        var parts = instruction.Split(" = ")[1].Split(' ');

        long result;
        var sign = parts[1];

        if (parts[0] == "acc")
        {
            var number = long.Parse(parts[2]);
            result = sign == "+" ? acc + number : acc - number;
        }
        else
        {
            var number = long.Parse(parts[0]);
            result = sign == "+" ? number + acc : number - acc;
        }

        var ifCondition = parts.IndexOf("if");
        if (ifCondition >= 0)
        {
            var comparison = parts[ifCondition + 2];
            var number = long.Parse(parts[ifCondition + 3]);

            if (comparison == ">")
            {
                result = acc > number ? result : acc;
            }
            else
            {
                result = acc < number ? result : acc;
            }
        }

        return result;
    }
}
