namespace Sudoku.Teacher.Model;

public record Row(GameBoard GameBoard, int Position, List<Field> Fields, List<Section> Sections) : Line(GameBoard, Position, Fields, Sections)
{
    //public Row() { }

    //public Row(GameBoard gameBoard, int position, List<Field> fields, List<Section> sections)
    //{
    //    GameBoard = gameBoard;
    //    Position = position;
    //    Fields = fields;
    //    Sections = sections;
    //}
}