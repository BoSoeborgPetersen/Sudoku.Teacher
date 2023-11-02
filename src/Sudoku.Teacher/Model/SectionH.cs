namespace Sudoku.Teacher.Model;

public record SectionH(GameBoard GameBoard, int X, int Y, List<Field> Fields) : Section(GameBoard, X, Y, X + (Y * 3), Fields) { }