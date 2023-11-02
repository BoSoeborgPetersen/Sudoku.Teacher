namespace Sudoku.Teacher.Model;

// Change X, and Y to derived attributes, and use Position attribute behind.
public abstract record Section(GameBoard GameBoard, int X, int Y, int Position, List<Field> Fields) : Area(GameBoard, Position, Fields) 
{
    public Line Line => this is SectionH ? GameBoard.Row(Y) : this is SectionV ? GameBoard.Column(X) : throw new Exception("Type check not working");
}