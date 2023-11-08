namespace Sudoku.Teacher.Engine.Helpers;

public static class LineHelpers
{
    public static Line[] Lines(params Line[] lines) => lines;
    // For { 1, 2, 3 } => { 1, 2, 3 }, { 1, 2 }, { 1, 3 }, { 1 }, { 2, 3 }, { 2 }, { 3 }, { }
    public static IEnumerable<IEnumerable<T>> AllSets<T>(this IEnumerable<T> source) =>
        //source.Any() && AllSubsets(source.Skip(1)) is IEnumerable<IEnumerable<T>> subsets ?
            //subsets.Select(set => source.Take(1).Concat(set)).Concat(subsets) : Enumerable.Repeat(Enumerable.Empty<T>(), 1);
    source.Any() && AllSets(source.Skip(1)) is IEnumerable<IEnumerable<T>> subsets ? 
            subsets.Select(set => source.Take(1).Concat(set)) : Enumerable.Repeat(Enumerable.Empty<T>(), 1);
}
