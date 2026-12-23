namespace Sudoku.Teacher.Test;

/**
 * Test of the classes that extends the abstract Block class.
 */
[TestClass]
public class BlockTest
{
    private Box box;
    private Row row;
    private Column column;
    private readonly GameBoard gameboard = new();

    private readonly int boxX = 2; // 0-2.
    private readonly int boxY = 0; // 0-2.
    private readonly int rowPosition = 6; // 0-8.
    private readonly int columnPosition = 4; // 0-8.

    private List<Field> boxFields;
    private List<Field> rowFields;
    private List<Field> columnFields;

    private readonly List<SectionH> boxSectionsH = [];
    private readonly List<SectionV> boxSectionsV = [];

    private readonly List<Section> rowSections = [];
    private readonly List<Section> columnSections = [];

    /**
     * The box, row and column are created with the correct fields and sections, which also holds the fields.
     */
    [TestInitialize]
    public void SetUp()
    {
        boxFields = Enumerable.Range(0, 9).Select(i => new Field(gameboard, (boxX * 3) + (i % 3), (boxY * 3) + (9 * (i / 3)))).ToList();
        rowFields = Enumerable.Range(0, 9).Select(i => new Field(gameboard, i, rowPosition)).ToList();
        columnFields = Enumerable.Range(0, 9).Select(i => new Field(gameboard, columnPosition, i)).ToList();

        for (int i = 0; i < 3; i++)
        {
            var boxSectionsH_Fields = Enumerable.Range(0, 3).Select(j => boxFields[(i * 3) + j]).ToList();
            var boxSectionsV_Fields = Enumerable.Range(0, 3).Select(j => boxFields[(j * 3) + i]).ToList();
            var rowSectionsFields = Enumerable.Range(0, 3).Select(j => rowFields[(i * 3) + j]).ToList();
            var columnSectionsFields = Enumerable.Range(0, 3).Select(j => columnFields[(i * 3) + j]).ToList();
            //var columnSectionsFields = SelectRange(0, 3, columnFields[i * 3 + j]);

            //for (int j = 0; j < 3; j++)
            //{
            //    boxSectionsH_Fields.Add(boxFields[i * 3 + j]);
            //    boxSectionsV_Fields.Add(boxFields[j * 3 + i]);
            //    rowSectionsFields.Add(rowFields[i * 3 + j]);
            //    //columnSectionsFields.Add(columnFields[i * 3 + j]);
            //}

            boxSectionsH.Add(new SectionH(gameboard, boxX, (boxY * 3) + i, boxSectionsH_Fields));
            boxSectionsV.Add(new SectionV(gameboard, (boxX * 3) + i, boxY, boxSectionsV_Fields));
            rowSections.Add(new SectionH(gameboard, i, rowPosition, rowSectionsFields));
            columnSections.Add(new SectionV(gameboard, columnPosition, i, columnSectionsFields));
        }

        box = new Box(gameboard, boxX, boxY, boxFields, boxSectionsH, boxSectionsV);
        row = new Row(gameboard, rowPosition, rowFields, rowSections);
        column = new Column(gameboard, columnPosition, columnFields, columnSections);
    }

    /**
     * It is tested that the box is initialized correctly.
     */
    [TestMethod]
    public void Box_Initialization()
    {
        Assert.AreEqual(gameboard, box.GameBoard);

        Assert.AreEqual(boxX, box.X);
        Assert.AreEqual(boxY, box.Y);

        Assert.AreEqual(boxX + (boxY * 3), box.Position);

        Assert.IsFalse(box.Solved);

        for (int i = 0; i < 9; i++)
            Assert.AreEqual(boxFields[i], box.Field(i % 3, i / 3));

        Assert.AreSequenceEqual(boxFields, box.Fields);

        for (int i = 0; i < 3; i++)
        {
            Assert.AreEqual(boxSectionsH[i], box.SectionsH[i]);

            for (int j = 0; j < 3; j++)
                Assert.AreEqual(boxFields[(i * 3) + j], box.SectionsH[i].Fields[j]);
        }

        Assert.AreSequenceEqual(boxSectionsH, box.SectionsH);

        for (int i = 0; i < 3; i++)
        {
            Assert.AreEqual(boxSectionsV[i], box.SectionsV[i]);

            for (int j = 0; j < 3; j++)
                Assert.AreEqual(boxFields[(j * 3) + i], box.SectionsV[i].Fields[j]);
        }

        Assert.AreSequenceEqual(boxSectionsV, box.SectionsV);
    }

    /**
     * Tests that the method for checking if the box is solved works correctly.
     */
    [TestMethod]
    public void BoxSolved()
    {
        Assert.IsFalse(box.Solved);

        for (int i = 0; i < (3 * 3); i++)
            box.Field(i / 3, i % 3).Final = new Random().Next(1, 9);

        Assert.IsTrue(box.Solved);

        box.Field(1, 2).Final = 0;

        Assert.IsFalse(box.Solved);
    }

    /**
     * Tests the method for checking whether or not a field in the box is solved for a certain value.
     */
    [TestMethod]
    public void BoxHasFinal()
    {
        box.Field(2, 1).SetSolved(7);

        for (int i = 1; i <= 9; i++)
            Assert.AreEqual(i == 7, box.HasFinal(i));
    }

    /**
     * It is tested that the row is initialized correctly.
     */
    [TestMethod]
    public void RowInitialization()
    {
        Assert.AreEqual(gameboard, row.GameBoard);

        Assert.AreEqual(rowPosition, row.Position);

        Assert.IsFalse(row.Solved);

        CollectionAssert.AreEqual(rowFields, row.Fields);

        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                Assert.AreEqual(rowFields[(i * 3) + j], row.Sections[i].Fields[j]);

        CollectionAssert.AreEqual(rowSections, row.Sections);
    }

    /**
     * Tests that the method for checking if the row is solved works correctly.
     */
    [TestMethod]
    public void Row_Solved()
    {
        Assert.IsFalse(row.Solved);

        for (int i = 0; i < (1 * 9); i++)
            row.Fields[i].Final = new Random().Next();

        Assert.IsTrue(row.Solved);

        row.Fields[6].Final = 0;

        Assert.IsFalse(row.Solved);
    }

    /**
     * Tests the method for checking whether or not a field in the row is solved for a certain value.
     */
    [TestMethod]
    public void Row_HasFinal()
    {
        row.Fields[6].SetSolved(3);

        for (int i = 1; i <= 9; i++)
            Assert.AreEqual(i == 3, row.HasFinal(i));
    }

    /**
     * It is tested that the column is initialized correctly.
     */
    [TestMethod]
    public void Column_Initialization()
    {
        Assert.AreEqual(gameboard, column.GameBoard);

        Assert.AreEqual(columnPosition, column.Position);

        Assert.AreEqual(columnPosition, column.Position);

        Assert.IsFalse(column.Solved);

        CollectionAssert.AreEqual(columnFields, column.Fields);

        Assert.AreSequenceEqual(columnFields, column.Fields);

        for (int i = 0; i < 3; i++)
        {
            Assert.AreEqual(columnSections[i], column.Sections[i]);

            for (int j = 0; j < 3; j++)
                Assert.AreEqual(columnFields[(i * 3) + j], column.Sections[i].Fields[j]);
        }

        CollectionAssert.AreEqual(columnSections, column.Sections);
    }

    /**
     * Tests that the method for checking if the column is solved works correctly.
     */
    [TestMethod]
    public void Column_Solved()
    {
        Assert.IsFalse(column.Solved);

        column.Fields.ForEach(f => f.Final = new Random().Next());

        Assert.IsTrue(column.Solved);

        column.Fields[5].Final = 0;

        Assert.IsFalse(column.Solved);
    }

    /**
     * Tests the method for checking whether or not a field in the column is solved for a certain value.
     */
    [TestMethod]
    public void Column_HasFinal()
    {
        column.Fields[2].SetSolved(6);

        for (int i = 1; i <= 9; i++)
            Assert.AreEqual(i == 6, column.HasFinal(i));
    }
}