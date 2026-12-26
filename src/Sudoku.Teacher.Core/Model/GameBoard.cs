using static System.Linq.Enumerable;

namespace Sudoku.Teacher.Model;

public class GameBoard
{
    // ┌───────────────────────┐
    // |  BOX  |   V   |       |   Block   = [ Row, Column, Box ]
    // |  BOX  |   V   |   C   |   Line    = [ Row, Column ]
    // |  BOX  |   V   |   O   |   F       = Field
    // |───────────────────────|   H       = SectionH
    // | 1 2 3 |       |   L   |   V       = SectionV
    // | 4 5 6 |   F   |   U   |   Section = [ SectionH, SectionV ]
    // | 7 8 9 |       |   M   |
    // |───────────────────────|
    // | H H H |       |   N   |
    // |       |       |       |
    // |  ROW  |  ROW  |  ROW  |
    // └───────────────────────┘
    public List<Field> Fields { get; }
    public List<SectionH> SectionsH { get; }
    public List<SectionV> SectionsV { get; }
    public List<Section> Sections { get; }
    public List<Row> Rows { get; }
    public List<Column> Columns { get; }
    public List<Line> Lines { get; }
    public List<Box> Boxes { get; }
    public List<Block> Blocks { get; }

    public bool Solved => Fields.TrueForAll(f => f.Solved);
    public IEnumerable<Field> UnsolvedFields => Fields.Where(f => !f.Solved);

    public Field Field(int x, int y) => Fields[x + y * 9];
    public SectionH SectionH(int x, int y) => SectionsH[x + y * 3];
    public SectionV SectionV(int x, int y) => SectionsV[x + y * 9];
    public Column Column(int x) => Columns[x];
    public Line Line(bool isRow, int i) => isRow ? Rows[i] : Columns[i];
    public Box Box(int x, int y) => Boxes[x + y * 3];

    public GameBoard Copy => new GameBoard().Overwrite(this);

    public GameBoard Overwrite(GameBoard gameBoard)
    {
        foreach (Field f in gameBoard.Fields) Field(f.X, f.Y).Overwrite(f);
        return this;
    }

    public GameBoard()
    {
        Fields = Grid(9, 9, (x, y) => new Field(this, x, y));
        SectionsH = Grid(3, 9, (x, y) => new SectionH(this, x, y, Grid(3, 1, (i, _) => Field(x * 3 + i, y))));
        SectionsV = Grid(9, 3, (x, y) => new SectionV(this, x, y, Grid(3, 1, (i, _) => Field(x, y * 3 + i))));
        Rows = Grid(1, 9, (_, y) => new Row(this, y, Grid(9, 1, (x, _) => Field(x, y)), Grid<Section>(3, 1, (x, _) => SectionH(x, y))));
        Columns = Grid(9, 1, (x, _) => new Column(this, x, Grid(1, 9, (_, y) => Field(x, y)), Grid<Section>(1, 3, (_, y) => SectionV(x, y))));
        Boxes = Grid(3, 3, (x, y) => new Box(this, x, y,
            Grid(3, 3, (i, j) => Field(x * 3 + i, y * 3 + j)), Grid(1, 3, (_, j) => SectionH(x, y * 3 + j)), Grid(3, 1, (i, _) => SectionV(x * 3 + i, y))));

        Sections = [.. SectionsH, .. SectionsV];
        Lines = [.. Rows, .. Columns];
        Blocks = [.. Lines, .. Boxes];

        // The neighbors of a line are the two others through the same boxes, and the neighbors of a section are the two parallel in the same box.
        foreach (Line[] lines in Lines.Chunk(3)) Area.Link(lines);
        foreach (Box box in Boxes) { Area.Link(box.SectionsH); Area.Link(box.SectionsV); }
        Area.Link(Boxes);
    }

    private static List<T> Grid<T>(int width, int height, Func<int, int, T> create) =>
        [.. Range(0, width * height).Select(i => create(i % width, i / width))];
}
