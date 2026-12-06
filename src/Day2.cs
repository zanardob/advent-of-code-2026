namespace AdventOfCode2026;

public class Day2 : ISolution
{
    public static int Number => 2;

    public static string Name => "Fulminating Farmland";

    public static IEnumerable<object> Run()
    {
        var program = Utils.ReadInput("day2.txt")[0].ToCharArray();

        // Part 1
        yield return ExecuteProgram(program);

        // Part 2
        program = RearrangeProgram(program);
        yield return ExecuteProgram(program);
    }

    private static int ExecuteProgram(char[] program) =>
        program.Aggregate(0, (steps, instruction) => steps + StepsToWaypoint(steps, instruction));

    private static int StepsToWaypoint(int walked, char to)
    {
        var from = "roygbv"[walked % 6]; // 3
        return "roygbvroygbv".SkipWhile(c => c != from).Skip(1).TakeWhile(c => c != to).Count() + 1;
    }

    private static char[] RearrangeProgram(char[] program)
    {
        // Optimal order is: r v b g y o
        return [.. program.OrderBy(c => "rvbgyo".IndexOf(c))];
    }
}
