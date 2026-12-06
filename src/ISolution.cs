namespace AdventOfCode2026;

public interface ISolution
{
    static abstract int Number { get; }
    static abstract string Name { get; }
    static abstract IEnumerable<object> Run();
}
