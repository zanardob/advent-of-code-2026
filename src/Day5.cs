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
        yield return GetReachableNumbers(availableOperations, 3).Sum();

        // Part 2
        yield return GetReachableNumbers(availableOperations).Sum();
    }

    private static HashSet<int> GetReachableNumbers(IEnumerable<Func<int, int>> operations, int? maxOperations = null)
    {
        var reachableNumbers = new HashSet<int>();
        foreach (var startingOperation in operations)
        {
            TryOperations(operations, reachableNumbers, 0, startingOperation, 0, maxOperations);
        }

        return reachableNumbers;
    }

    private static void TryOperations(
        IEnumerable<Func<int, int>> operations,
        HashSet<int> reachableNumbers,
        int currentValue,
        Func<int, int> currentOperation,
        int currentOperationCount,
        int? maxOperationCount = null
    )
    {
        var newValue = currentOperation(currentValue);
        if (maxOperationCount != null)
        {
            if (currentOperationCount >= maxOperationCount)
            {
                return;
            }
        }
        else
        {
            if (newValue > 9999 || !reachableNumbers.Add(newValue))
            {
                return;
            }
        }

        reachableNumbers.Add(newValue);

        foreach (var operation in operations)
        {
            TryOperations(
                operations,
                reachableNumbers,
                newValue,
                operation,
                currentOperationCount + 1,
                maxOperationCount
            );
        }
    }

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
