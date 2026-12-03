namespace AdventOfCode2026;

public class Day3 : ISolution
{
    public static int Number => 3;

    public static string Name => "Foggy Forest";

    public static IEnumerable<int> Run()
    {
        var lines = Utils.ReadInput("day3.txt");

        var treeMatrix = new bool[lines.Length][];
        for (var i = 0; i < lines.Length; i++)
        {
            treeMatrix[i] = new bool[lines[i].Length];
            for (var j = 0; j < lines[i].Length; j++)
            {
                treeMatrix[i][j] = lines[i][j] == '#';
            }
        }

        // Part 1
        var squareCount = CountSquares(treeMatrix);
        yield return squareCount;

        // Part 2
        yield return 0;
    }

    private static int CountSquares(bool[][] matrix)
    {
        var squares = 0;

        for (var i = 0; i < matrix.Length; i++)
        {
            for (var j = 0; j < matrix[i].Length; j++)
            {
                var topLeft = matrix[i][j];

                var diagonals = new List<(int, int)>();

                var a = i + 1;
                var b = j + 1;
                while (a < matrix.Length && b < matrix[a].Length)
                {
                    diagonals.Add((a, b));
                    a++;
                    b++;
                }

                foreach (var (x, y) in diagonals)
                {
                    var topRight = matrix[i][y];
                    var bottomLeft = matrix[x][j];
                    var bottomRight = matrix[x][y];

                    var isSquare = topLeft && topRight && bottomLeft && bottomRight;
                    if (isSquare)
                    {
                        squares++;
                    }
                }
            }
        }

        return squares;
    }
}
