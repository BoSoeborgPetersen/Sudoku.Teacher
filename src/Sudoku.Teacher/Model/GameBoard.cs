using Sudoku.Teacher.Model.Helpers;
using static Sudoku.Teacher.Model.Helpers.LinqHelpers;
using static Sudoku.Teacher.Model.Helpers.MathHelpers;

namespace Sudoku.Teacher.Model;

public class GameBoard
{
    // ┌───────────────────────┐
    // |  BOX  |   V   |       |   Block   = [ Row, Column, Box ]
    // |  BOX  |   V   |   C   |   Line    = [ Row, Column ]
    // |  BOX  |   V   |   O   |   F       = Field
    // |───────────────────────|   H       = HSection
    // | 1 2 3 |       |   L   |   V       = VSection
    // | 4 5 6 |   F   |   U   |   Section = [ HSection, VSection ]
    // | 7 8 9 |       |   M   |
    // |───────────────────────|
    // | H H H |       |   N   |
    // |       |       |       |
    // |  ROW  |  ROW  |  ROW  |
    // └───────────────────────┘
    public List<Row> Rows { get; init; }
    public List<Column> Columns { get; init; }
    public List<Box> Boxes { get; init; }
    public List<SectionH> SectionsH { get; init; }
    public List<SectionV> SectionsV { get; init; }
    public List<Field> Fields { get; init; }


    public List<Block> Blocks => Rows.Concat<Block>(Columns).Concat(Boxes).ToList();
    public IEnumerable<Block> UnsolvedBlocks => Blocks.Where(f => !f.Solved);
    public IEnumerable<Box> UnsolvedBoxes => Boxes.Where(f => !f.Solved);
    public List<Line> Lines => Rows.Concat<Line>(Columns).ToList();
    public IEnumerable<Line> UnsolvedLines => Lines.Where(f => !f.Solved);
    public List<Section> Sections => SectionsH.Concat<Section>(SectionsV).ToList();
    public bool Solved => Fields.All(x => x.Solved);
    public IEnumerable<Field> UnsolvedFields => Fields.Where(f => !f.Solved);

    //public Block Block(Type t, int x) => t == typeof(Row) ? Row(x) : t == typeof(Column) ? Column(x) : t == typeof(Box) ? Box(x) : null;
    public Line Line(bool isRow, int i) => isRow ? Rows[i] : Columns[i];
    public Row Row(int y) => Rows[y];
    public Column Column(int x) => Columns[x];
    public Box Box(int i) => Boxes[i];
    public Box Box(int x, int y) => Boxes[x + y * 3];
    //public Section Section(bool isHorizontal, int x, int y) => isHorizontal ? SectionH(x, y) : SectionV(x, y);
    public SectionH SectionH(int x, int y) => SectionsH[x + y * 3];
    public SectionV SectionV(int x, int y) => SectionsV[x + y * 9];
    public Field Field(int x, int y) => Fields[x + y * 9];

    public GameBoard Copy => new GameBoard().Overwrite(this);
    public GameBoard Overwrite(GameBoard gameBoard) { gameBoard.Fields.ForEach(f => Field(f.X, f.Y).Overwrite(f)); return this; }

    public GameBoard()
    {
        Fields = SelectProduct(9, 9, (x, y) => new Field(this, x, y));

        // Set neightbors ('Before' and 'After') to the two other sections in the same box.
        SectionsH = SelectProduct(3, 9, (x, y) => new SectionH(this, x, y, SelectRange(3, x2 => Field(3 * x + x2, y))));
        SectionsH.ForEach(h => h.Before = SectionH(h.X, Step3(h.Y) + Mod3(h.Y - 1)));
        SectionsH.ForEach(h => h.After = SectionH(h.X, Step3(h.Y) + Mod3(h.Y + 1)));

        // Set neightbors ('Before' and 'After') to the two other sections in the same box.
        SectionsV = SelectProduct(9, 3, (x, y) => new SectionV(this, x, y, SelectRange(3, y2 => Field(x, 3 * y + y2))));
        //SectionsV.ForEach(v => v.Before = GetSectionV(Step3(v.X) + Mod3(v.X - 1), v.Y));
        SectionsV.ForEach(v => v.Before = SectionsV[Step3(v.Position) + Mod3(v.Position - 1)]);
        SectionsV.ForEach(v => v.After = SectionsV[Step3(v.Position) + Mod3(v.Position + 1)]);

        // Set neightbors ('Before' and 'After') to the two other rows spanning the same three boxes.
        Rows = SelectRange(9, y => new Row(this, y, SelectRange(9, x => Field(x, y)), SelectRange(3, x => (Section)SectionH(x, y))));
        Rows.ForEach(r => r.Before = Rows[Step3(r.Position) + Mod3(r.Position - 1)]);
        Rows.ForEach(r => r.After = Rows[Step3(r.Position) + Mod3(r.Position + 1)]);

        // Set neightbors ('Before' and 'After') to the two other columns spanning the same three boxes.
        Columns = SelectRange(9, x => new Column(this, x, SelectRange(9, y => Field(x, y)), SelectRange(3, y => (Section)SectionV(x, y))));
        Columns.ForEach(c => c.Before = Columns[Step3(c.Position) + Mod3(c.Position - 1)]);
        Columns.ForEach(c => c.After = Columns[Step3(c.Position) + Mod3(c.Position + 1)]);

        // Set neightbors ('Before' and 'After') to the boxes with index -1 and +1 modulo.
        Boxes = SelectProduct(3, 3, (x, y) => new Box(this, x, y, SelectProduct(3, 3, (x2, y2) => Field(3 * x + x2, 3 * y + y2)), SelectRange(3, y2 => SectionH(x, 3 * y + y2)), SelectRange(3, x2 => SectionV(3 * x + x2, y))));
        //Set the neighbor references of the boxes, to the box before and after, where the order runs from the upper left corner, 
        //from left to right, from top to bottom in a circle, so one of the neighbors of the upper left box is the lower right box.
        Boxes.ForEach(b => b.Before = Boxes[Mod9(b.Position - 1)]);
        Boxes.ForEach(b => b.After = Boxes[Mod9(b.Position + 1)]);
    }
}