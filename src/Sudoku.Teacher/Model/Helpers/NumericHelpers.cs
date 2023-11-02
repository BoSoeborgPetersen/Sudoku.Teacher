namespace Sudoku.Teacher.Model.Helpers;

public static class NumericHelpers
{
    public static bool InRange(this int value, int end) => InRange(value, 0, end);
    public static bool InRange(this int value, int start, int end) => start <= value && value < end;
}
