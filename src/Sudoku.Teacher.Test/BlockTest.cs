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

    private readonly List<SectionH> boxSectionsH = new();
    private readonly List<SectionV> boxSectionsV = new();

    private readonly List<Section> rowSections = new();
    private readonly List<Section> columnSections = new();

    // Variable for holding the fields used in the horizontal box test sections.
    private List<Field> oneSubBList = new();

    // Variable for holding the fields used in the vertical box test sections.
    private List<Field> twoSubBList = new();

    // Variable for holding the fields used in the row test sections.
    private List<Field> oneSubRList = new();

    // Variable for holding the fields used in the column box test sections.
    private List<Field> oneSubCList = new();

    /**
     * The box, row and column are created with the correct fields and sections, which also holds the fields.
     */
    [TestInitialize]
    public void SetUp()
    {
        boxFields = Enumerable.Range(0, 9).Select(i => new Field(gameboard, (boxX * 3) + (i % 3), (boxY * 3) + (9 * (int)Math.Floor(i / 3d)))).ToList();
        rowFields = Enumerable.Range(0, 9).Select(i => new Field(gameboard, i, rowPosition)).ToList();
        columnFields = Enumerable.Range(0, 9).Select(i => new Field(gameboard, columnPosition, i)).ToList();

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                oneSubBList.Add(boxFields[i + j]);
                twoSubBList.Add(boxFields[j * 3 + i]);
                oneSubRList.Add(rowFields[i + j]);
                oneSubCList.Add(columnFields[i + j]);
            }

            boxSectionsH.Add(new SectionH(gameboard, boxX, (boxY * 3) + i, oneSubBList));
            boxSectionsV.Add(new SectionV(gameboard, (boxX * 3) + i, boxY, twoSubBList));
            rowSections.Add(new SectionH(gameboard, i, rowPosition, oneSubRList));
            columnSections.Add(new SectionV(gameboard, columnPosition, i, oneSubCList));
        }

        box = new Box(gameboard, boxX, boxY, boxFields, boxSectionsH, boxSectionsV);
        row = new Row(gameboard, rowPosition, rowFields, rowSections);
        column = new Column(gameboard, columnPosition, columnFields, columnSections);
    }

    /**
     * It is tested that the box is initialized correctly.
     */
    [TestMethod]
    public void InitializationBox()
    {
        Assert.IsTrue(box.GameBoard == gameboard);

        Assert.IsTrue(box.X == boxX);
        Assert.IsTrue(box.Y == boxY);

        Assert.IsTrue(box.Position == boxX + (boxY * 3));

        Assert.IsFalse(box.Solved);

        for (int i = 0; i < 9; i++)
        {
            Assert.IsTrue(boxFields[i] == box.Field(i % 3, (int)Math.Floor(i / 3d)));
        }

        Assert.IsTrue(boxFields == box.Fields);

        for (int i = 0; i < 3; i++)
        {
            Assert.IsTrue(boxSectionsH[i] == box.SectionsH[i]);

            for (int j = 0; j < 3; j++)
            {
                Assert.IsTrue(oneSubBList[j] == box.SectionsH[i].Fields[j]);
            }
        }

        Assert.IsTrue(boxSectionsH == box.SectionsH);

        for (int i = 0; i < 3; i++)
        {
            Assert.IsTrue(boxSectionsV[i] == box.SectionsV[i]);

            for (int j = 0; j < 3; j++)
            {
                Assert.IsTrue(twoSubBList[j] == box.SectionsV[i].Fields[j]);
            }
        }

        Assert.IsTrue(boxSectionsV == box.SectionsV);
    }

    /**
     * Tests that the method for checking if the box is solved works correctly.
     */
    [TestMethod]
    public void IsSolvedBox()
    {
        Assert.IsFalse(box.Solved);

        for (int i = 0; i < (3 * 3); i++)
        {
            box.Field((int)Math.Floor(i / 3d), (i % 3)).Solved = true;
        }

        Assert.IsTrue(box.Solved);

        box.Field(1, 2).Solved = false;

        Assert.IsFalse(box.Solved);
    }

    /**
     * Tests the method for checking whether or not one of the fields in the box are solved for a certain value.
     */
    [TestMethod]
    public void HasFinalValueBox()
    {
        box.Field(2, 1).SetSolved(7);

        for (int i = 1; i <= 9; i++)
        {
            if (i != 7) { Assert.IsFalse(box.HasFinal(i)); }
        }
        Assert.IsTrue(box.HasFinal(7));
    }

    /**
     * It is tested that the row is initialized correctly.
     */
    [TestMethod]
    public void InitializationRow()
    {
        Assert.IsTrue(row.GameBoard == gameboard);

        Assert.IsTrue(row.Position == rowPosition);

        Assert.IsTrue(row.Position == rowPosition);

        Assert.IsFalse(row.Solved);

        CollectionAssert.AreEqual(rowFields, row.Fields);

        Assert.IsTrue(rowFields == row.Fields);

        for (int i = 0; i < 3; i++)
        {
            Assert.IsTrue(rowSections[i] == row.Sections[i]);

            for (int j = 0; j < 3; j++)
            {
                Assert.IsTrue(oneSubRList[j] == row.Sections[i].Fields[j]);
            }
        }

        CollectionAssert.AreEqual(rowSections, row.Sections);
    }

    /**
     * Tests that the method for checking if the row is solved works correctly.
     */
    [TestMethod]
    public void IsSolvedRow()
    {
        Assert.IsFalse(row.Solved);

        for (int i = 0; i < (1 * 9); i++)
        {
            row.Fields[i].Solved = true;
        }

        Assert.IsTrue(row.Solved);

        row.Fields[6].Solved = false;

        Assert.IsFalse(row.Solved);
    }

    /**
     * Tests the method for checking whether or not one of the fields in the row are solved for a certain value.
     */
    [TestMethod]
    public void HasFinalValueRow()
    {
        row.Fields[6].SetSolved(3);

        for (int i = 1; i <= 9; i++)
        {
            if (i != 3) { Assert.IsFalse(row.HasFinal(i)); }
        }
        Assert.IsTrue(row.HasFinal(3));
    }

    /**
     * It is tested that the column is initialized correctly.
     */
    [TestMethod]
    public void InitializationColumn()
    {
        Assert.IsTrue(column.GameBoard == gameboard);

        Assert.IsTrue(column.Position == columnPosition);

        Assert.IsTrue(column.Position == columnPosition);

        Assert.IsFalse(column.Solved);

        CollectionAssert.AreEqual(columnFields, column.Fields);

        Assert.IsTrue(columnFields == column.Fields);

        for (int i = 0; i < 3; i++)
        {
            Assert.IsTrue(columnSections[i] == column.Sections[i]);

            for (int j = 0; j < 3; j++)
            {
                Assert.IsTrue(oneSubCList[j] == column.Sections[i].Fields[j]);
            }
        }

        CollectionAssert.AreEqual(columnSections, column.Sections);
    }

    /**
     * Tests that the method for checking if the column is solved works correctly.
     */
    [TestMethod]
    public void IsSolvedColumn()
    {
        Assert.IsFalse(column.Solved);

        for (int i = 0; i < (9 * 1); i++)
        {
            column.Fields[i].Solved = true;
        }

        Assert.IsTrue(column.Solved);

        column.Fields[5].Solved = false;

        Assert.IsFalse(column.Solved);
    }

    /**
     * Tests the method for checking whether or not one of the fields in the column are solved for a certain value.
     */
    [TestMethod]
    public void HasFinalValueColumn()
    {
        column.Fields[2].SetSolved(6);

        for (int i = 1; i <= 9; i++)
        {
            if (i != 6) { Assert.IsFalse(column.HasFinal(i)); }
        }
        Assert.IsTrue(column.HasFinal(6));
    }
}