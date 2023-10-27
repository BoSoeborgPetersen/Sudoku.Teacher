namespace Sudoku.Teacher.Model;

public abstract record Line(GameBoard GameBoard, int Position, List<Field> Fields, List<Section> Sections) : Block(GameBoard, Position, Fields)
{
    //public List<Section> Sections { get; init; }
}