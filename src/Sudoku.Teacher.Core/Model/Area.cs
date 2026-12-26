namespace Sudoku.Teacher.Model;

/// <summary>
/// Some fields of a GameBoard that belong together. See the drawing in the GameBoard.
/// </summary>
public abstract class Area(GameBoard gameBoard, int position, List<Field> fields)
{
    public GameBoard GameBoard { get; } = gameBoard;
    public int Position { get; } = position;
    public List<Field> Fields { get; } = fields;

    // The neighbors in the circle of areas it belongs to.
    public Area Before { get; private set; } = null!;
    public Area After { get; private set; } = null!;

    public bool Solved => Fields.TrueForAll(f => f.Solved);
    public bool HasFinal(int number) => Fields.Exists(f => f.Final == number);
    public bool HasCandidate(int candidate) => Fields.Exists(f => f.CanBe(candidate));

    /// <summary>
    /// Makes the areas neighbors in the given order, where the last comes before the first.
    /// </summary>
    internal static void Link(IReadOnlyList<Area> circle)
    {
        for (int i = 0; i < circle.Count; i++)
        {
            Area next = circle[(i + 1) % circle.Count];
            (circle[i].After, next.Before) = (next, circle[i]);
        }
    }
}

/// <summary>
/// Nine fields that must contain all the numbers from 1 to 9.
/// </summary>
public abstract class Block(GameBoard gameBoard, int position, List<Field> fields, List<Section> sections) : Area(gameBoard, position, fields)
{
    public List<Section> Sections { get; } = sections;
}

public abstract class Line(GameBoard gameBoard, int position, List<Field> fields, List<Section> sections) : Block(gameBoard, position, fields, sections);
public class Row(GameBoard gameBoard, int position, List<Field> fields, List<Section> sections) : Line(gameBoard, position, fields, sections);
public class Column(GameBoard gameBoard, int position, List<Field> fields, List<Section> sections) : Line(gameBoard, position, fields, sections);

public class Box(GameBoard gameBoard, int x, int y, List<Field> fields, List<SectionH> sectionsH, List<SectionV> sectionsV)
    : Block(gameBoard, x + y * 3, fields, [.. sectionsH, .. sectionsV])
{
    public int X { get; } = x;
    public int Y { get; } = y;
    public List<SectionH> SectionsH { get; } = sectionsH;
    public List<SectionV> SectionsV { get; } = sectionsV;

    public Field Field(int x, int y) => Fields[x + y * 3];
}

/// <summary>
/// The three fields that a line and a box have in common.
/// </summary>
public abstract class Section(GameBoard gameBoard, int x, int y, int position, List<Field> fields) : Area(gameBoard, position, fields)
{
    public int X { get; } = x;
    public int Y { get; } = y;

    public abstract Line Line { get; }
    public IEnumerable<Section> OthersInLine => Line.Sections.Where(s => s != this);
    public IEnumerable<Section> OthersInBox => [(Section)Before, (Section)After];
}

public class SectionH(GameBoard gameBoard, int x, int y, List<Field> fields) : Section(gameBoard, x, y, x + y * 3, fields)
{
    public override Line Line => GameBoard.Rows[Y];
}

public class SectionV(GameBoard gameBoard, int x, int y, List<Field> fields) : Section(gameBoard, x, y, x + y * 9, fields)
{
    public override Line Line => GameBoard.Columns[X];
}
