namespace Sudoku.Teacher.Model.Helpers;

public static class IndexHelpers
{

    //public Block Block(Type t, int x) => t == typeof(Row) ? Row(x) : t == typeof(Column) ? Column(x) : t == typeof(Box) ? Box(x) : null;
    //public static Line Line(this List<Line> lines, bool isRow, int i) => isRow ? lines.Row(i) : lines.Column(i);
    //public static Line Line(this List<Line> lines, bool isRow, int i) => isRow ? lines.Row(i) : lines.Column(i);


    public static Row Get(this List<Row> rows, int x) => rows[x];
    public static Column Get(this List<Column> columns, int y) => columns[y];
    public static Box Get(this List<Box> boxes, int x, int y) => boxes[x + y * 3];
    public static SectionH Get(this List<SectionH> sectionsH, int x, int y) => sectionsH[x + y * 3];
    public static SectionV Get(this List<SectionV> sectionsV, int x, int y) => sectionsV[x + y * 9];
    public static Field Get(this List<Field> fields, int x, int y) => fields[x + y * 9];



    public static Row Row(this GameBoard g, int x) => g.Rows[x];
    public static Column Column(this GameBoard g, int y) => g.Columns[y];
    public static Box Box(this GameBoard g, int x, int y) => g.Boxes[x + y * 3];
    public static SectionH SectionH(this GameBoard g, int x, int y) => g.SectionsH[x + y * 3];
    public static SectionV SectionV(this GameBoard g, int x, int y) => g.SectionsV[x + y * 9];
    public static Field Field(this GameBoard g, int x, int y) => g.Fields[x + y * 9];
}
