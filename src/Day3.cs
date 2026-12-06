namespace AdventOfCode2026;

public class Day3 : ISolution
{
    public static int Number => 3;

    public static string Name => "Foggy Forest";

    public static IEnumerable<object> Run()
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
                squares += CountSquaresFrom(matrix, i, j, alignedOnly);
            }
        }

        return squares;
    }

    private static int CountSquaresFrom(bool[][] matrix, int row, int col, bool alignedOnly)
    {
        var squares = 0;

        var vertex1 = matrix[row][col];
        if (!vertex1)
        {
            return squares;
        }

        // x and y represent a path to "walk" counterclockwise on the matrix.
        // Each vertex is reached by walking this path from the previous vertex, after rotating 90 degrees.
        // If y=0, we walk in a single direction, meaning the square is grid-aligned.
        for (var x = 1; x < matrix.Length - row && x < matrix.Length - col; x++)
        {
            for (var y = 0; y <= row && y < matrix.Length - col - x; y++)
            {
                if (alignedOnly && y != 0)
                {
                    break;
                }

                var vertex2 = matrix[row + x][col + y];
                var vertex3 = matrix[row + x - y][col + x + y];
                var vertex4 = matrix[row - y][col + x];
                if (!vertex2 || !vertex3 || !vertex4)
                {
                    continue;
                }

                squares++;
            }
        }

        return squares;
    }
}
