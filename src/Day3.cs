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
        var alignedSquareCount = CountAlignedSquares(treeMatrix);
        yield return alignedSquareCount;

        // Part 2
        var squareCount = CountSquares(treeMatrix);
        yield return squareCount;
    }

    private static int CountAlignedSquares(bool[][] matrix)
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
                while (IsValidPoint(matrix, a, b))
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

    private static int CountSquares(bool[][] matrix)
    {
        var squares = 0;

        // Generate paths
        var paths = new List<(int, int)>();
        for (var x = 1; x < matrix.Length; x++)
        {
            for (var y = 0; y < matrix.Length; y++)
            {
                paths.Add((x, y));
            }
        }

        for (var i = 0; i < matrix.Length; i++)
        {
            for (var j = 0; j < matrix[i].Length; j++)
            {
                var vertex1 = matrix[i][j];
                if (!vertex1)
                {
                    continue;
                }

                foreach (var (x, y) in paths)
                {
                    if (
                        !IsValidPoint(matrix, i + x, j + y)
                        || !IsValidPoint(matrix, i + x - y, j + x + y)
                        || !IsValidPoint(matrix, i - y, j + x)
                    )
                    {
                        continue;
                    }

                    var vertex2 = matrix[i + x][j + y];
                    var vertex3 = matrix[i + x - y][j + x + y];
                    var vertex4 = matrix[i - y][j + x];

                    var isSquare = vertex2 && vertex3 && vertex4;
                    if (isSquare)
                    {
                        squares++;
                    }
                }
            }
        }

        return squares;
    }

    private static bool IsValidPoint(bool[][] matrix, int a, int b) =>
        a >= 0 && b >= 0 && a < matrix.Length && b < matrix[a].Length;
}
