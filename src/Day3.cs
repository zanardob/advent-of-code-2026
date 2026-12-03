namespace AdventOfCode2026;

public class Day3 : ISolution
{
    public static int Number => 3;

    public static string Name => "Foggy Forest";

    public static IEnumerable<int> Run()
    {
        var lines = Utils.ReadInput("day3.txt");
        var treeMatrix = GetTreeMatrix(lines);

        // Part 1
        var alignedSquareCount = CountSquares(treeMatrix, true);
        yield return alignedSquareCount;

        // Part 2
        var squareCount = CountSquares(treeMatrix, false);
        yield return squareCount;
    }

    private static bool[][] GetTreeMatrix(string[] lines)
    {
        var treeMatrix = new bool[lines.Length][];
        for (var i = 0; i < lines.Length; i++)
        {
            treeMatrix[i] = new bool[lines[i].Length];
            for (var j = 0; j < lines[i].Length; j++)
            {
                treeMatrix[i][j] = lines[i][j] == '#';
            }
        }

        return treeMatrix;
    }

    private static int CountSquares(bool[][] matrix, bool alignedOnly)
    {
        var squares = 0;

        for (var i = 0; i < matrix.Length; i++)
        {
            for (var j = 0; j < matrix[i].Length; j++)
            {
                var vertex1 = matrix[i][j];
                if (!vertex1)
                {
                    continue;
                }

                for (var x = 1; x < matrix.Length - i && x < matrix.Length - j; x++)
                {
                    for (var y = 0; y <= i && y < matrix.Length - j - x; y++)
                    {
                        if (alignedOnly && y != 0)
                        {
                            break;
                        }

                        var vertex2 = matrix[i + x][j + y];
                        if (!vertex2)
                        {
                            continue;
                        }

                        var vertex3 = matrix[i + x - y][j + x + y];
                        if (!vertex3)
                        {
                            continue;
                        }

                        var vertex4 = matrix[i - y][j + x];
                        if (!vertex4)
                        {
                            continue;
                        }

                        squares++;
                    }
                }
            }
        }

        return squares;
    }
}
