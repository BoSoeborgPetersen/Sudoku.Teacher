namespace Sudoku.Teacher.Model;

public record Column(GameBoard GameBoard, int Position, List<Field> Fields, List<Section> Sections) : Line(GameBoard, Position, Fields, Sections) { }