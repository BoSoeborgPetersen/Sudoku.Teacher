namespace Sudoku.Teacher.Model;

public record Box(GameBoard GameBoard, int X, int Y, List<Field> Fields, List<SectionH> SectionsH, List<SectionV> SectionsV) : Block(GameBoard, X + (Y * 3), Fields)
{
    public Field Field(int x, int y) => Fields[x + y * 3];
    public IEnumerable<Section> Sections => SectionsH.Concat<Section>(SectionsV);
}