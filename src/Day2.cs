namespace AdventOfCode2026;

public class Day2 : ISolution
{
    public static int Number => 2;

    public static string Name => "Fulminating Farmland";

    public static IEnumerable<int> Run()
    {
        var program = Utils.ReadInput("day2.txt")[0].ToCharArray();

        // Part 1
        yield return ExecuteProgram(program);

        // Part 2
        // Optimal order is: r v b g y o
        RearrangeProgram(program);
        yield return ExecuteProgram(program);
    }

    private static int ExecuteProgram(char[] program) =>
        program.Aggregate(0, (current, instruction) => current + StepsToWaypoint(current, instruction));

    private static int StepsToWaypoint(int walked, char next) =>
        GeneratePath().Skip(walked + 1).TakeWhile(c => c != next).Count() + 1;

    private static IEnumerable<char> GeneratePath()
    {
        var waypoints = new[] { 'r', 'o', 'y', 'g', 'b', 'v' };
        while (true)
        {
            foreach (var waypoint in waypoints)
            {
                yield return waypoint;
            }
        }
    }

    private static void RearrangeProgram(char[] program)
    {
        // Optimal order is: r v b g y o
        PullInstructions(program, 'r', 0);
        var skip = program.TakeWhile(c => c == 'r').Count();

        PullInstructions(program, 'v', skip);
        skip = program.TakeWhile(c => new[] { 'r', 'v' }.Contains(c)).Count();

        PullInstructions(program, 'b', skip);
        skip = program.TakeWhile(c => new[] { 'r', 'v', 'b' }.Contains(c)).Count();

        PullInstructions(program, 'g', skip);
        skip = program.TakeWhile(c => new[] { 'r', 'v', 'b', 'g' }.Contains(c)).Count();

        PullInstructions(program, 'y', skip);
        skip = program.TakeWhile(c => new[] { 'r', 'v', 'b', 'g', 'y' }.Contains(c)).Count();

        PullInstructions(program, 'o', skip);
    }

    private static void PullInstructions(char[] program, char instructionType, int skip)
    {
        for (var i = skip; i < program.Length - 1; i++)
        {
            if (program[i] == instructionType)
            {
                continue;
            }

            for (var j = i + 1; j < program.Length; j++)
            {
                if (program[j] == instructionType)
                {
                    SwapInstruction(program, i, j);
                    break;
                }
            }
        }
    }

    private static void SwapInstruction(char[] program, int idxA, int idxB)
    {
        (program[idxA], program[idxB]) = (program[idxB], program[idxA]);
    }
}
