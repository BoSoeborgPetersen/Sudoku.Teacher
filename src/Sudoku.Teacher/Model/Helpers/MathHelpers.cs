namespace Sudoku.Teacher.Model.Helpers;

public static class MathHelpers
{
    public static int Step3(int v) => (v / 3) * 3;
    public static int Step9(int v) => (v / 9) * 9;
    public static int Mod3(int v) => (v + 3) % 3;
    public static int Mod9(int v) => (v + 9) % 9;
}
