namespace AdventOfCode2026;

public class Day5 : ISolution
{
    public static int Number => 5;

    public static string Name => "Rhythmic Factory";

    public static IEnumerable<int> Run()
    {
        var display = Utils.ReadInput("day5.txt").First();
        var availableOperations = ParseDisplay(display);

        // Part 1
        yield return GetReachableNumbers(availableOperations).Sum();

        // Part 2
        yield return GetAllReachableNumbers(availableOperations).Sum();
    }

    private static HashSet<int> GetReachableNumbers(
        IEnumerable<Func<int, int>> operations,
        int startingNumber = 0,
        int buttonPresses = 3
    )
    {
        var reachableNumbers = new HashSet<int>();
        var subsets = PermutationsUpTo(operations, buttonPresses);
        foreach (var set in subsets)
        {
            var result = set.Aggregate(startingNumber, (current, operation) => operation(current));
            reachableNumbers.Add(result);
        }

        return reachableNumbers;
    }

    private static HashSet<int> GetAllReachableNumbers(IEnumerable<Func<int, int>> operations)
    {
        var reachableNumbers = new HashSet<int>();
        foreach (var startingOperation in operations)
        {
            TryOperations(operations, reachableNumbers, 0, startingOperation);
        }

        return reachableNumbers;
    }

    private static void TryOperations(
        IEnumerable<Func<int, int>> operations,
        HashSet<int> reachableNumbers,
        int currentValue,
        Func<int, int> currentOperation
    )
    {
        var newValue = currentOperation(currentValue);
        if (newValue > 9999 || !reachableNumbers.Add(newValue))
        {
            return;
        }

        foreach (var operation in operations)
        {
            TryOperations(operations, reachableNumbers, newValue, operation);
        }
    }

    private static IEnumerable<IEnumerable<T>> PermutationsUpTo<T>(IEnumerable<T> source, int maxLength) =>
        Enumerable.Range(0, maxLength + 1).SelectMany(length => FixedLengthPermutations(source, length));

    private static IEnumerable<IEnumerable<T>> FixedLengthPermutations<T>(IEnumerable<T> source, int length) =>
        length == 0
            ? [Enumerable.Empty<T>()]
            : FixedLengthPermutations(source, length - 1).SelectMany(_ => source, (t1, t2) => t1.Concat([t2]));

    private static IEnumerable<Func<int, int>> ParseDisplay(string availableButtons)
    {
        var rawOperations = availableButtons.Split(" ").Select(op => op.Replace("[", null).Replace("]", null));
        foreach (var operation in rawOperations)
        {
            if (operation == "oct")
            {
                yield return GetOctal();
            }
            else if (operation == "bksp")
            {
                yield return GetBackspace();
            }
            else if (operation.Contains("*"))
            {
                yield return GetMultiply(int.Parse(operation.Replace("*", null)));
            }
            else if (operation.Contains("/"))
            {
                yield return GetDivide(int.Parse(operation.Replace("/", null)));
            }
            else if (operation.Contains("->"))
            {
                var displayFrom = int.Parse(operation.Split("->")[0]);
                var displayTo = int.Parse(operation.Split("->")[1]);
                yield return GetReplace(displayFrom, displayTo);
            }
            else
            {
                yield return GetAppend(int.Parse(operation));
            }
        }
    }

    private static Func<int, int> GetAppend(int display) =>
        input => input == 0 ? display : int.Parse($"{input}{display}");

    private static Func<int, int> GetMultiply(int display) => input => input * display;

    private static Func<int, int> GetDivide(int display) => input => input / display;

    private static Func<int, int> GetOctal() => input => int.Parse(Convert.ToString(input, 8));

    private static Func<int, int> GetBackspace() =>
        input =>
        {
            var backspaced = input.ToString()[..^1];
            return backspaced.Length == 0 ? 0 : int.Parse(backspaced);
        };

    private static Func<int, int> GetReplace(int displayFrom, int displayTo) =>
        input => int.Parse(input.ToString().Replace(displayFrom.ToString(), displayTo.ToString()));
}
