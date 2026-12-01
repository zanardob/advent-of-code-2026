namespace AdventOfCode2026;

public static class Utils
{
    public static string[] ReadInput(string fileName)
    {
        var filePath = Path.Combine(RepoRoot(), "src", "inputs", fileName);
        var fileStream = File.OpenText(filePath);
        return [.. fileStream.ReadToEnd().Split("\n").SkipLast(1)];
    }

    private static string RepoRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "advent-of-code-2026.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException($"Repository root not found above {AppContext.BaseDirectory}");
    }
}
