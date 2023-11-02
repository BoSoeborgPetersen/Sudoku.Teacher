namespace Sudoku.Teacher.Test;

[TestClass]
public class GameBoardTest : TestMethods
{
    private GameBoard gameBoard = new();

    [TestMethod]
    public void Initialization()
    {
        //Test solved getter.
        Assert.IsFalse(gameBoard.Solved);

        //Test of box.
        for (int i = 0; i < 9; i++)
        {
            Box box = gameBoard.Box(i % 3, i / 3);
            Assert.AreEqual(box.X, (i % 3));
            Assert.AreEqual(box.Y, (i / 3));
            Assert.IsTrue(CheckBoxFields(box));
            //Test neighbor before.
            Assert.AreEqual((((i % 3) + 2) % 3), ((Box)box.Before).X);
            Assert.AreEqual((((i + 8) % 9) / 3), ((Box)box.Before).Y);
            //Test neighbor after.
            Assert.AreEqual((((i % 3) + 1) % 3), ((Box)box.After).X);
            Assert.AreEqual((((i + 1) % 9) / 3), ((Box)box.After).Y);
        }
        //Test of the fields of the box.
        Assert.IsTrue(gameBoard.Boxes.All(b => CheckBoxFields(b)));
        //Test of relations between boxes.
        Assert.IsTrue(CheckBoxes(gameBoard.Boxes));

        //Test of row.
        for (int i = 0; i < 9; i++)
        {
            Row row = gameBoard.Rows[i];
            Assert.AreEqual(i, row.Position);
            Assert.IsTrue(CheckRowFields(row));
            //Test neighbor before.
            Assert.AreEqual((((i / 3) * 3) + (((i % 3) + 2) % 3)), ((Row)row.Before).Position);
            //Test neighbor after.
            Assert.AreEqual((((i / 3) * 3) + (((i % 3) + 1) % 3)), ((Row)row.After).Position);
        }
        //Test of the fields of the row.
        Assert.IsTrue(gameBoard.Rows.All(r => CheckRowFields(r)));
        //Test of relations between rows.
        Assert.IsTrue(CheckRows(gameBoard.Rows));

        //Test of column.
        for (int i = 0; i < 9; i++)
        {
            Column column = gameBoard.Column(i);
            Assert.AreEqual(i, column.Position);
            Assert.IsTrue(CheckColumnFields(column));
            //Test neighbor before.
            Assert.AreEqual((((i / 3) * 3) + (((i % 3) + 2) % 3)), ((Column)column.Before).Position);
            //Test neighbor after.
            Assert.AreEqual((((i / 3) * 3) + (((i % 3) + 1) % 3)), ((Column)column.After).Position);
        }
        //Test of the fields of the column.
        Assert.IsTrue(gameBoard.Columns.All(c => CheckColumnFields(c)));
        //Test of relations between columns.
        Assert.IsTrue(CheckColumns(gameBoard.Columns));

        //Test of the fields of the block.
        Assert.IsTrue(gameBoard.Blocks.All(b => CheckBlockFields(b)));
        //Test of relations between blocks.
        Assert.IsTrue(CheckBlocks(gameBoard.Blocks));

        //Test of line.
        for (int i = 0; i < 9; i++)
        {
            Line row = gameBoard.Line(true, i);
            Assert.AreEqual(i, row.Position);
            Assert.IsTrue(CheckRowFields((Row)row));
            Line column = gameBoard.Line(false, i);
            Assert.AreEqual(i, column.Position);
            Assert.IsTrue(CheckColumnFields((Column)column));
        }
        //Test of the fields of the line.
        Assert.IsTrue(gameBoard.Lines.All(l => CheckLineFields(l)));
        //Test of relations between lines.
        Assert.IsTrue(CheckLines(gameBoard.Lines));

        //Test of horizontal section.
        for (int i = 0; i < 27; i++)
        {
            SectionH sectionH = gameBoard.SectionH(i % 3, i / 3);
            Assert.AreEqual((i % 3), sectionH.X);
            Assert.AreEqual((i / 3), sectionH.Y);
            Assert.IsTrue(CheckSectionHFields(sectionH));
            //Test neighbor before.
            Assert.AreEqual((i % 3), ((SectionH)sectionH.Before).X);
            Assert.AreEqual((((i / 9) * 3) + ((((i / 3) % 3) + 2) % 3)), ((SectionH)sectionH.Before).Y);
            //Test neighbor after.
            Assert.AreEqual((i % 3), ((SectionH)sectionH.After).X);
            Assert.AreEqual((((i / 9) * 3) + ((((i / 3) % 3) + 1) % 3)), ((SectionH)sectionH.After).Y);
        }
        //Test of the fields of the horizontal section.
        Assert.IsTrue(gameBoard.SectionsH.All(s => CheckSectionHFields(s)));
        //Test of relations between horizontal sections.
        Assert.IsTrue(CheckSectionsH(gameBoard.SectionsH));

        //Test of vertical section.
        for (int i = 0; i < 27; i++)
        {
            SectionV sectionV = gameBoard.SectionV(i % 9, i / 9);
            Assert.AreEqual((i % 9), sectionV.X);
            Assert.AreEqual((i / 9), sectionV.Y);
            Assert.IsTrue(CheckSectionVFields(sectionV));
            //Check neighbor before.
            Assert.AreEqual(((((i % 9) / 3) * 3) + ((((i % 9) % 3) + 2) % 3)), ((SectionV)sectionV.Before).X);
            Assert.AreEqual((i / 9), ((SectionV)sectionV.Before).Y);
            //Check neighbor after.
            Assert.AreEqual(((((i % 9) / 3) * 3) + ((((i % 3) % 3) + 1) % 3)), ((SectionV)sectionV.After).X);
            Assert.AreEqual((i / 9), ((SectionV)sectionV.After).Y);
        }
        //Test of the fields of the vertical section.
        Assert.IsTrue(gameBoard.SectionsV.All(s => CheckSectionVFields(s)));
        //Test of relations between vertical sections.
        Assert.IsTrue(CheckSectionsV(gameBoard.SectionsV));

        //Test of the fields of the section.
        Assert.IsTrue(gameBoard.Sections.All(s => CheckSectionFields(s)));
        //Test of relations between sections.
        Assert.IsTrue(CheckSections(gameBoard.Sections));

        //Test of the field.
        for (int y = 0; y < 9; y++)
            for (int x = 0; x < 9; x++)
            {
                Field field = gameBoard.Field(x, y);
                Assert.AreEqual(x, field.X);
                Assert.AreEqual(y, field.Y);
            }
        //Test of relations between fields.
        Assert.IsTrue(CheckFields(gameBoard.Fields));
    }

    /**
	 * Tests that the method for checking if the GameBoard is solved works correctly.
	 */
    [TestMethod]
    public void SetSolved()
    {
        Assert.IsFalse(gameBoard.Solved);

        for (int y = 0; y < 9; y++)
            for (int x = 0; x < 9; x++)
                gameBoard.Field(x, y).Final = new Random().Next();

        Assert.IsTrue(gameBoard.Solved);

        gameBoard.Field(5, 7).Final = 0;

        Assert.IsFalse(gameBoard.Solved);
    }

    /**
	 * Test copy method.
	 */
    [TestMethod]
    public void Copy()
    {
        GameBoard copyGameBoard = gameBoard.Copy;

        copyGameBoard.Field(4, 7).SetSolved(2);

        Assert.IsFalse(CompareGameBoards(gameBoard, copyGameBoard));
    }

    /**
	 * Test Overwrite method.
	 */
    [TestMethod]
    public void Overwrite()
    {
        GameBoard gameBoard = LoadSudoku("Data/Test3.3.after.sud");
        GameBoard gameBoard2 = LoadSudoku("Data/Test2.1.before.sud");
        GameBoard gameBoard3 = LoadSudoku("Data/Test3.3.after.sud");

        gameBoard2.Overwrite(gameBoard3);

        Assert.IsTrue(CompareGameBoards(gameBoard, gameBoard2));
    }

    // ---------------------------------------------------

    private bool CheckBoxFields(Box box) =>
        CheckPositions(box.Fields, f => f.X, 3 * box.X, (3 * box.X) + 3, 3) && CheckPositions(box.Fields, f => f.Y, 3 * box.Y, (3 * box.Y) + 3, 3);

    private bool CheckRowFields(Row row) => CheckPositions(row.Fields, f => f.X, 0, 9, 1) && row.Fields.All(f => f.Y == row.Position);

    private bool CheckColumnFields(Column column) => CheckPositions(column.Fields, f => f.Y, 0, 9, 1) && column.Fields.All(f => f.X == column.Position);

    private bool CheckSectionHFields(SectionH sectionH) =>
        CheckPositions(sectionH.Fields, f => f.X, 3 * sectionH.X, (3 * sectionH.X) + 3, 1) && sectionH.Fields.All(f => f.Y == sectionH.Y);

    private bool CheckSectionVFields(SectionV sectionV) =>
        CheckPositions(sectionV.Fields, f => f.Y, 3 * sectionV.Y, (3 * sectionV.Y) + 3, 1) && sectionV.Fields.All(f => f.X == sectionV.X);

    private bool CheckBlockFields(Block block) =>
        block is Box box ? CheckBoxFields(box) : block is Row row ? CheckRowFields(row) : block is Column column && CheckColumnFields(column);

    private bool CheckLineFields(Line line) =>
        line is Row row ? CheckRowFields(row) : line is Column column ? CheckColumnFields(column) : false;

    private bool CheckSectionFields(Section section) =>
        section is SectionH sectionH ? CheckSectionHFields(sectionH) : section is SectionV sectionV ? CheckSectionVFields(sectionV) : false;

    // ---------------------------------------------------

    private bool CheckBlocks(List<Block> blocks) =>
        CheckBoxes(blocks.OfType<Box>()) && CheckRows(blocks.OfType<Row>()) && CheckColumns(blocks.OfType<Column>());

    private bool CheckLines(List<Line> lines) =>
        CheckRows(lines.OfType<Row>()) && CheckColumns(lines.OfType<Column>());

    private bool CheckSections(IEnumerable<Section> sections) =>
        CheckSectionsH(sections.OfType<SectionH>()) && CheckSectionsV(sections.OfType<SectionV>());

    // ---------------------------------------------------

    private bool CheckBoxes(IEnumerable<Box> boxes) => CheckPositions(boxes, r => r.X, 0, 3, 3) && CheckPositions(boxes, r => r.Y, 0, 3, 3);

    private bool CheckRows(IEnumerable<Row> rows) => CheckPositions(rows, r => r.Position, 0, 9, 1);

    private bool CheckColumns(IEnumerable<Column> columns) => CheckPositions(columns, c => c.Position, 0, 9, 1);

    private bool CheckSectionsH(IEnumerable<SectionH> sectionsH) =>
        CheckPositions(sectionsH, s => s.X, 0, 3, 9) && CheckPositions(sectionsH, s => s.Y, 0, 9, 3);

    private bool CheckSectionsV(IEnumerable<SectionV> sectionsV) =>
        CheckPositions(sectionsV, s => s.X, 0, 9, 3) && CheckPositions(sectionsV, s => s.Y, 0, 3, 9);

    private bool CheckFields(IEnumerable<Field> fields) =>
        CheckPositions(fields, s => s.X, 0, 9, 9) && CheckPositions(fields, s => s.Y, 0, 9, 9);

    private bool CheckPositions<T>(IEnumerable<T> areas, Func<T, int> selector, int rangeStart, int rangeEnd, int count) =>
        areas.GroupBy(selector).All(g => g.Key.InRange(rangeStart, rangeEnd) && g.Count() == count);
}