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
    public List<Line> Lines => Rows.Concat<Line>(Columns).ToList();
    public List<Section> Sections => SectionsH.Concat<Section>(SectionsV).ToList();
    public bool Solved => Fields.All(x => x.Solved);
    public GameBoard Copy => new GameBoard().Overwrite(this);

    //public Block Block(Type t, int x) { if (t == typeof(Row)) return Row(x); else if (t == typeof(Column)) return Column(x); else if (t == typeof(Box)) return Box(x); else throw new ArgumentException(); }
    public Block Block(Type t, int x) => t == typeof(Row) ? Row(x) : t == typeof(Column) ? Column(x) : t == typeof(Box) ? Box(x) : null;
    public Line Line(bool isRow, int x) => isRow ? Row(x) : Column(x);
    public Row Row(int x) => Rows[x];
    public Column Column(int x) => Columns[x];
    public Box Box(int x) => Boxes[x];
    public Box Box(int x, int y) => Boxes[x + y * 3];
    public Section Section(bool isHorizontal, int x, int y) => isHorizontal ? SectionH(x, y) : SectionV(x, y);
    public SectionH SectionH(int x, int y) => SectionsH[x + y * 3];
    public SectionV SectionV(int x, int y) => SectionsV[x + y * 9];
    public Field Field(int x, int y) => Fields[x + y * 9];

    public GameBoard Overwrite(GameBoard gameBoard) { gameBoard.Fields.ForEach(f => Field(f.X, f.Y).Overwrite(f)); return this; }

    public GameBoard()
    {
        //Blocks = new();
        //Lines = new();
        Rows = new();
        Columns = new();
        Boxes = new();
        //Sections = new();
        SectionsH = new();
        SectionsV = new();
        Fields = new();

        //Create fields, fill field list with them.
        for (int i = 0; i < (9 * 9); i++) Fields.Add(new Field(this, i % 9, i / 9));

        //Create horizontal sections, fill horizontal section list with them.
        for (int i = 0; i < (3 * 9); i++)
        {
            List<Field> fields = new();
            for (int j = 0; j < 3; j++) fields.Add(Fields[(i % 3) * 3 + (i / 3) * 9 + (j % 3) * 1]);
            SectionsH.Add(new SectionH(this, i % 3, i / 3, fields));
        }

        //Set the neighbor references of the horizontal sections, to the two other sections in the same box.
        for (int i = 0; i < (3 * 9); i++)
        {
            //SectionsH[i].SectionBefore = SectionsH[(int)((1 * (i % 3)) + (3 * (((i / 9) * 3) + ((((i / 9) % 3) + 2) % 3))))];
            SectionsH[i].Before = SectionsH[1 * (i % 3) + 9 * (i / 9) + (3 * ((2 + ((i % 9) / 3)) % 3))];
            //SectionsH[i].SectionAfter = SectionsH[(int)((1 * (i % 3)) + (3 * (((i / 9) * 3) + ((((i / 9) % 3) + 1) % 3))))];
            SectionsH[i].After = SectionsH[1 * (i % 3) + 9 * (i / 9) + (3 * ((1 + ((i % 9) / 3)) % 3))];
        }

        //Create vertical sections, fill vertical section list with them.
        for (int i = 0; i < (3 * 9); i++)
        {
            List<Field> oneList = new();
            for (int j = 0; j < 3; j++) oneList.Add(Fields[(i % 9) * 1 + (i / 9) * 27 + (j % 3) * 9]);
            SectionsV.Add(new SectionV(this, i % 9, (i / 9), oneList));
        }

        //Set the neighbor references of the vertical sections, to the two other sections in the same box.
        for (int i = 0; i < (3 * 9); i++)
        {
            SectionsV[i].Before = SectionsV[(((i % 3) + 2) % 3) + ((i / 3) * 3)];
            SectionsV[i].After = SectionsV[(((i % 3) + 1) % 3) + ((i / 3) * 3)];
        }

        ////Fill section list, with horizontal and vertical sections.
        //Sections.addAll(SectionsH);
        //Sections.addAll(SectionsV);

        //Create rows, fill row list with them.
        for (int i = 0; i < 9; i++)
        {
            List<Field> oneList = new();
            for (int j = 0; j < 9; j++) oneList.Add(Fields[j + (i * 9)]);
            List<Section> twoList = new();
            for (int j = 0; j < 3; j++) twoList.Add(SectionsH[j + (i * 3)]);
            Rows.Add(new Row(this, i, oneList, twoList));
        }

        //Set the neighbor references of the rows, to the two other rows spanning over the same three boxes.
        for (int i = 0; i < 9; i++)
        {
            Rows[i].Before = Rows[(i / 3) * 3 + (i + 2) % 3];
            Rows[i].After = Rows[(i / 3) * 3 + (i + 1) % 3];
        }

        //Create columns, fill column list with them.
        for (int i = 0; i < 9; i++)
        {
            List<Field> oneList = new();
            for (int j = 0; j < 9; j++) oneList.Add(Fields[i + (j * 9)]);
            List<Section> threeList = new();
            for (int j = 0; j < 3; j++) threeList.Add(SectionsV[i + (j * 9)]);
            Columns.Add(new Column(this, i, oneList, threeList));
        }

        //Set the neighbor references of the columns, to the two other columns spanning over the same three boxes.
        for (int i = 0; i < 9; i++)
        {
            Columns[i].Before = Columns[(i / 3) * 3 + (i + 2) % 3];
            Columns[i].After = Columns[(i / 3) * 3 + (i + 1) % 3];
        }

        ////Fill line list, with rows and columns.
        //Lines.addAll(Rows);
        //Lines.addAll(Columns);

        //Create boxes, fill box list with them.
        for (int i = 0; i < 9; i++)
        {
            List<Field> oneList = new();
            for (int j = 0; j < 9; j++) oneList.Add(Fields[(i % 3) * 3 + (i / 3) * 27 + (j % 3) * 1 + (j / 3) * 9]);
            List<SectionH> twoList = new();
            for (int j = 0; j < 3; j++) twoList.Add(SectionsH[(i % 3) + (i / 3) * 9 + j * 3]);
            List<SectionV> threeList = new();
            for (int j = 0; j < 3; j++) threeList.Add(SectionsV[(i % 3) * 3 + (i / 3) * 9 + j]);
            Boxes.Add(new Box(this, i % 3, (i / 3), oneList, twoList, threeList));
        }

        //Set the neighbor references of the boxes, to the box before and after, where the order runs from the upper left corner, 
        //from left to right, from top to bottom in a circle, so one of the neighbors of the upper left box is the lower right box.
        for (int i = 0; i < 9; i++)
        {
            Boxes[i].Before = Boxes[(i + 8) % 9];
            Boxes[i].After = Boxes[(i + 1) % 9];
        }

        ////Fill block list, with rows, columns and boxes.
        //Blocks.addAll(Rows);
        //Blocks.addAll(Columns);
        //Blocks.addAll(Boxes);
    }
}