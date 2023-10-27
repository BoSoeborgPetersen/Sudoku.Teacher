namespace Sudoku.Teacher.Model;

public record Box(GameBoard GameBoard, int X, int Y, List<Field> Fields, List<SectionH> SectionsH, List<SectionV> SectionsV) : Block(GameBoard, X + (Y * 3), Fields)
{
    //public List<SectionH> SectionsH { get; init; }
    //public List<SectionV> SectionsV { get; init; }

    //public int X { get { return Position % 3; } }
    //public int Y { get { return Position / 3; } }

    public Field Field(int x, int y) => Fields[x + y * 3];

    //public Box(GameBoard gameBoard, int x, int y, List<Field> fields, List<SectionH> sectionsH, List<SectionV> sectionsV)
    //{
    //    GameBoard = gameBoard;
    //    Position = x + (y * 3);
    //    Fields = fields;
    //    SectionsH = sectionsH;
    //    SectionsV = sectionsV;
    //}
}