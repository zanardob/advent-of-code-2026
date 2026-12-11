namespace AdventOfCode2026;

public static class Program
{
    public static void Main()
    {
        RunSolution<Day1>();
        RunSolution<Day2>();
        RunSolution<Day3>();
        RunSolution<Day4>();
        RunSolution<Day5>();
        RunSolution<Day6>();
        RunSolution<Day7>();
        RunSolution<Day8>();
        RunSolution<Day11>();
    }

    private static void RunSolution<T>()
        where T : ISolution
    {
        Console.WriteLine($"--- Day {T.Number}: {T.Name} ---");
        var results = T.Run().ToList();
        if (results.Count != 2)
        {
            throw new InvalidOperationException($"Invalid solution for day {T.Number}, expected two results!");
        }
        Console.WriteLine($" First solution: {results[0]}");
        Console.WriteLine($"Second solution: {results[1]}");
        Console.WriteLine();
    }
}
