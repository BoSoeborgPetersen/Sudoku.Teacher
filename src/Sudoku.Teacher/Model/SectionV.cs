namespace Sudoku.Teacher.Model;

public record SectionV(GameBoard GameBoard, int X, int Y, List<Field> Fields) : Section(GameBoard, X, Y, Fields) { }