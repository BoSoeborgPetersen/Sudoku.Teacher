namespace Sudoku.Teacher.Model;

public abstract record Block(GameBoard GameBoard, int Position, List<Field> Fields) : Area(GameBoard, Position, Fields)
{
}