namespace Sudoku.Teacher.Model.Helpers;

public static class LinqHelpers
{
    //public static List<T> SelectRange<T>(int start, int count, Func<T> selector) => Enumerable.Range(0, 3).Select(selector);
    public static List<T> SelectRange<T>(int count, Func<int, T> selector) => Enumerable.Range(0, count).Select(selector).ToList();
    public static List<T> SelectProduct<T>(int width, int height, Func<int, int, T> selector) => Enumerable.Range(0, height).SelectMany(y => Enumerable.Range(0, width).Select(x => selector.Invoke(x, y))).ToList();
}
