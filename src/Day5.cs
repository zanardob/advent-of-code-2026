namespace AdventOfCode2026;

public class Day5 : ISolution
{
    public static int Number => 5;

    public static string Name => "Rhythmic Factory";

    public static IEnumerable<object> Run()
    {
        var display = Utils.ReadInput("day5.txt").First();
        var buttons = ParseDisplay(display);

        // Part 1
        yield return GetReachableNumbers(buttons, 3).Sum();

        // Part 2
        yield return GetReachableNumbers(buttons).Sum();
    }

    private static HashSet<int> GetReachableNumbers(IEnumerable<Func<int, int>> buttons, int? maxPresses = null)
    {
        var reachableNumbers = new HashSet<int>();
        PressButtons(buttons, reachableNumbers, 0, maxPresses);
        return reachableNumbers;
    }

    private static void PressButtons(
        IEnumerable<Func<int, int>> buttons,
        HashSet<int> reachable,
        int currentValue,
        int? remainingPresses
    )
    {
        if (remainingPresses == 0)
        {
            return;
        }

        foreach (var button in buttons)
        {
            var newValue = button(currentValue);
            if (remainingPresses == null && (newValue > 9999 || reachable.Contains(newValue)))
            {
                continue;
            }

            reachable.Add(newValue);

            PressButtons(buttons, reachable, newValue, remainingPresses - 1);
        }
    }

    private static List<Func<int, int>> ParseDisplay(string availableButtons) =>
        availableButtons
            .Split(" ")
            .Select(button => button.Trim('[', ']'))
            .Select(button =>
                button switch
                {
                    "oct" => GetOctal(),
                    "bksp" => GetBackspace(),
                    ['*', .. var display] => GetMultiply(int.Parse(display)),
                    ['/', .. var display] => GetDivide(int.Parse(display)),
                    _ when button.Split("->") is [var displayFrom, var displayTo] => GetReplace(displayFrom, displayTo),
                    _ => GetAppend(int.Parse(button)),
                }
            )
            .ToList();

    private static Func<int, int> GetAppend(int display) => input => int.Parse($"{input}{display}");

    private static Func<int, int> GetMultiply(int display) => input => input * display;

    private static Func<int, int> GetDivide(int display) => input => input / display;

    private static Func<int, int> GetOctal() => input => int.Parse(Convert.ToString(input, 8));

    private static Func<int, int> GetBackspace() => input => input / 10;

    private static Func<int, int> GetReplace(string displayFrom, string displayTo) =>
        input => int.Parse(input.ToString().Replace(displayFrom, displayTo));
}
