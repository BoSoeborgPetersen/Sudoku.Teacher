namespace Sudoku.Teacher.Model;

public record Column(GameBoard GameBoard, int Position, List<Field> Fields, List<Section> Sections) : Line(GameBoard, Position, Fields, Sections)
{
    //public Column() { }

    //public Column(GameBoard gameBoard, int position, List<Field> fields, List<Section> sections)
    //{
    //    GameBoard = gameBoard;
    //    Position = position;
    //    Fields = fields;
    //    Sections = sections;
    //}
}