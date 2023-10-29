namespace Sudoku.Teacher.Test;

/**
 * Test of the GameBoard class.
 */
[TestClass]
public class GameBoardTest : TestMethods
{
    //Variable for holding the GameBoard to be tested.
    private GameBoard oneGameBoard = new();

    /**
	 * It is tested that the GameBoard is initialized correctly.
	 */
    [TestMethod]
    public void Initialization()
    {
        //Test solved getter.
        Assert.IsFalse(oneGameBoard.Solved);

        //Test of box.
        for (int i = 0; i < 9; i++)
        {
            Box oneBox = oneGameBoard.Box(i % 3, (int)Math.Floor(i / 3d));
            Assert.IsTrue(oneBox.X == (i % 3) && oneBox.Y == ((int)Math.Floor(i / 3d)));
            Assert.IsTrue(CheckBox(oneBox));
            //Test neighbor before.
            Assert.IsTrue(((Box)oneBox.Before).X == (((i % 3) + 2) % 3));
            Assert.IsTrue(((Box)oneBox.Before).Y == Math.Floor(((i + 8) % 9) / 3d));
            //Test neighbor after.
            Assert.IsTrue(((Box)oneBox.After).X == (((i % 3) + 1) % 3));
            Assert.IsTrue(((Box)oneBox.After).Y == Math.Floor(((i + 1) % 9) / 3d));
        }
        //Test of the fields of the box.
        foreach (Box oneBox in oneGameBoard.Boxes)
        {
            Assert.IsTrue(CheckBox(oneBox));
        }
        //Test of relations between boxes.
        Assert.IsTrue(CheckBoxes(oneGameBoard.Boxes));

        //Test of row.
        for (int i = 0; i < 9; i++)
        {
            Row oneRow = oneGameBoard.Rows[i];
            Assert.IsTrue(oneRow.Position == i);
            Assert.IsTrue(CheckRow(oneRow));
            //Test neighbor before.
            Assert.IsTrue(((Row)oneRow.Before).Position == ((Math.Floor(i / 3d) * 3) + (((i % 3) + 2) % 3)));
            //Test neighbor after.
            Assert.IsTrue(((Row)oneRow.After).Position == ((Math.Floor(i / 3d) * 3) + (((i % 3) + 1) % 3)));
        }
        //Test of the fields of the row.
        foreach (Row oneRow in oneGameBoard.Rows)
        {
            Assert.IsTrue(CheckRow(oneRow));
        }
        //Test of relations between rows.
        Assert.IsTrue(checkRows(oneGameBoard.Rows));

        //Test of column.
        for (int i = 0; i < 9; i++)
        {
            Column oneColumn = oneGameBoard.Column(i);
            Assert.IsTrue(oneColumn.Position == i);
            Assert.IsTrue(CheckColumn(oneColumn));
            //Test neighbor before.
            Assert.IsTrue(((Column)oneColumn.Before).Position == ((Math.Floor(i / 3d) * 3) + (((i % 3) + 2) % 3)));
            //Test neighbor after.
            Assert.IsTrue(((Column)oneColumn.After).Position == ((Math.Floor(i / 3d) * 3) + (((i % 3) + 1) % 3)));
        }
        //Test of the fields of the column.
        foreach (Column oneColumn in oneGameBoard.Columns)
        {
            Assert.IsTrue(CheckColumn(oneColumn));
        }
        //Test of relations between columns.
        Assert.IsTrue(checkColumns(oneGameBoard.Columns));

        //Test of the fields of the block.
        foreach (Block oneBlock in oneGameBoard.Blocks)
        {
            Assert.IsTrue(checkBlock(oneBlock));
        }
        //Test of relations between blocks.
        Assert.IsTrue(CheckBlocks(oneGameBoard.Blocks));

        //Test of line.
        for (int i = 0; i < 9; i++)
        {
            Line oneRow = oneGameBoard.Line(true, i);
            Assert.IsTrue(oneRow.Position == i);
            Assert.IsTrue(CheckRow((Row)oneRow));
            Line oneColumn = oneGameBoard.Line(false, i);
            Assert.IsTrue(oneColumn.Position == i);
            Assert.IsTrue(CheckColumn((Column)oneColumn));
        }
        //Test of the fields of the line.
        foreach (Line oneLine in oneGameBoard.Lines)
        {
            Assert.IsTrue(CheckLine(oneLine));
        }
        //Test of relations between lines.
        Assert.IsTrue(CheckLines(oneGameBoard.Lines));

        //Test of horizontal section.
        for (int i = 0; i < 27; i++)
        {
            SectionH oneSectionH = oneGameBoard.SectionH(i % 3, (int)Math.Floor(i / 3d));
            Assert.IsTrue(oneSectionH.X == (i % 3) && oneSectionH.Y == ((int)Math.Floor(i / 3d)));
            Assert.IsTrue(CheckSectionH(oneSectionH));
            //Test neighbor before.
            Assert.IsTrue(((SectionH)oneSectionH.Before).X == (i % 3));
            Assert.IsTrue(((SectionH)oneSectionH.Before).Y == ((Math.Floor(i / 9d) * 3) + (((Math.Floor(i / 3d) % 3) + 2) % 3)));
            //Test neighbor after.
            Assert.IsTrue(((SectionH)oneSectionH.After).X == (i % 3));
            Assert.IsTrue(((SectionH)oneSectionH.After).Y == ((Math.Floor(i / 9d) * 3) + (((Math.Floor(i / 3d) % 3) + 1) % 3)));
        }
        //Test of the fields of the horizontal section.
        foreach (SectionH oneSectionH in oneGameBoard.SectionsH)
        {
            Assert.IsTrue(CheckSectionH(oneSectionH));
        }
        //Test of relations between horizontal sections.
        Assert.IsTrue(CheckSectionHs(oneGameBoard.SectionsH));

        //Test of vertical section.
        for (int i = 0; i < 27; i++)
        {
            SectionV oneSectionV = oneGameBoard.SectionV(i % 9, (int)Math.Floor(i / 9d));
            Assert.IsTrue(oneSectionV.X == (i % 9) && oneSectionV.Y == ((int)Math.Floor(i / 9d)));
            Assert.IsTrue(CheckSectionV(oneSectionV));
            //Check neighbor before.
            Assert.IsTrue(((SectionV)oneSectionV.Before).X == ((Math.Floor((i % 9) / 3d) * 3) + (((Math.Floor(i % 9d) % 3) + 2) % 3)));
            Assert.IsTrue(((SectionV)oneSectionV.Before).Y == (i / 9));
            //Check neighbor after.
            Assert.IsTrue(((SectionV)oneSectionV.After).X == ((Math.Floor((i % 9) / 3d) * 3) + (((Math.Floor(i % 3d) % 3) + 1) % 3)));
            Assert.IsTrue(((SectionV)oneSectionV.After).Y == (i / 9));
        }
        //Test of the fields of the vertical section.
        foreach (SectionV oneSectionV in oneGameBoard.SectionsV)
        {
            Assert.IsTrue(CheckSectionV(oneSectionV));
        }
        //Test of relations between vertical sections.
        Assert.IsTrue(CheckSectionVs(oneGameBoard.SectionsV));

        //Test of the fields of the section.
        foreach (Section oneSection in oneGameBoard.Sections)
        {
            Assert.IsTrue(CheckSection(oneSection));
        }
        //Test of relations between sections.
        Assert.IsTrue(CheckSections(oneGameBoard.Sections));

        //Test of the field.
        for (int i = 0; i < 81; i++)
        {
            Field oneField = oneGameBoard.Field(i % 9, (int)Math.Floor(i / 9d));
            Assert.IsTrue(oneField.X == (i % 9) && oneField.Y == ((int)Math.Floor(i / 9d)));
        }
        //Test of relations between fields.
        Assert.IsTrue(CheckFields(oneGameBoard.Fields));
    }

    /**
	 * Tests that the method for checking if the GameBoard is solved works correctly.
	 */
    [TestMethod]
    public void SetSolved()
    {

        Assert.IsFalse(oneGameBoard.Solved);

        for (int i = 0; i < (9 * 9); i++)
        {
            oneGameBoard.Field((int)Math.Floor(i / 9d), (i % 9)).Solved = true;
        }

        Assert.IsTrue(oneGameBoard.Solved);

        oneGameBoard.Field(5, 7).Solved = false;

        Assert.IsFalse(oneGameBoard.Solved);
    }

    /**
	 * Test copy method.
	 */
    [TestMethod]
    public void Copy()
    {
        GameBoard copyGameBoard = oneGameBoard.Copy;

        copyGameBoard.Field(4, 7).SetSolved(2);

        Assert.IsFalse(CompareGameBoards(oneGameBoard, copyGameBoard));
    }

    /**
	 * Test Overwrite method.
	 */
    [TestMethod]
    public void Overwrite()
    {
        GameBoard oneGameBoard = LoadSudoku("Data/Test3.3.after.sud");

        GameBoard twoGameBoard = LoadSudoku("Data/Test2.1.before.sud");

        GameBoard threeGameBoard = LoadSudoku("Data/Test3.3.after.sud");

        twoGameBoard.Overwrite(threeGameBoard);

        Assert.IsTrue(CompareGameBoards(oneGameBoard, twoGameBoard));
    }

    /**
	 * Checks that the fields of the box have the correct x and y coordinates.
	 * @param oneBox, the box for which the fields are checked.
	 * @return bool, returns true if the box passes the check.
	 */
    private static bool CheckBox(Box oneBox)
    {
        int[] countListX = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        int[] countListY = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        bool returnValue = true;

        foreach (Field oneField in oneBox.Fields)
        {
            countListX[oneField.X] += 1;
            countListY[oneField.Y] += 1;
        }

        for (int i = 0; i < 9; i++)
        {
            if (oneBox.X == (int)Math.Floor(i / 3d))
            {
                if (countListX[i] != 3)
                {
                    returnValue = false;
                }
            }
            else
            {
                if (countListX[i] != 0)
                {
                    returnValue = false;
                }
            }
            if (oneBox.Y == (int)Math.Floor(i / 3d))
            {
                if (countListY[i] != 3)
                {
                    returnValue = false;
                }
            }
            else
            {
                if (countListY[i] != 0)
                {
                    returnValue = false;
                }
            }
        }

        return returnValue;
    }

    /**
	 * Checks that the boxes have the correct x and y coordinates.
	 * @param theBoxes, the boxes which are checked.
	 * @return bool, returns true if the boxes passes the check.
	 */
    private static bool CheckBoxes(List<Box> theBoxes)
    {
        int[] countListX = { 0, 0, 0 };
        int[] countListY = { 0, 0, 0 };
        bool returnValue = true;

        foreach (Box oneBox in theBoxes)
        {
            countListX[oneBox.X] += 1;
            countListY[oneBox.Y] += 1;
        }

        for (int i = 0; i < 3; i++)
        {
            if (countListX[i] != 3)
            {
                returnValue = false;
            }
            if (countListY[i] != 3)
            {
                returnValue = false;
            }
        }

        return returnValue;
    }

    /**
	 * Checks that the fields of the row have the correct x and y coordinates.
	 * @param oneRow, the row for which the fields are checked.
	 * @return bool, returns true if the row passes the check.
	 */
    private static bool CheckRow(Row oneRow)
    {
        int[] countList = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        int yPosition;
        bool returnValue = true;

        foreach (Field oneField in oneRow.Fields)
        {
            countList[oneField.X] += 1;
        }

        for (int i = 0; i < 9; i++)
        {
            if (countList[i] != 1)
            {
                returnValue = false;
            }
        }

        yPosition = oneRow.Fields[0].Y;

        foreach (Field oneField in oneRow.Fields)
        {
            if (yPosition != oneField.Y)
            {
                returnValue = false;
            }
        }

        return returnValue;
    }

    /**
	 * Checks that the rows have the correct x and y coordinates.
	 * @param theRows, the rows which are checked.
	 * @return bool, returns true if the rows passes the check.
	 */
    private bool checkRows(List<Row> theRows)
    {
        int[] countListY = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        bool returnValue = true;

        foreach (Row oneRow in theRows)
        {
            countListY[oneRow.Position] += 1;
        }

        for (int i = 0; i < 9; i++)
        {
            if (countListY[i] != 1)
            {
                returnValue = false;
            }
        }

        return returnValue;
    }

    /**
	 * Checks that the fields of the column have the correct x and y coordinates.
	 * @param oneColumn, the column for which the fields are checked.
	 * @return bool, returns true if the column passes the check.
	 */
    private static bool CheckColumn(Column oneColumn)
    {
        int[] countList = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        int xPosition;
        bool returnValue = true;

        foreach (Field oneField in oneColumn.Fields)
        {
            countList[oneField.Y] += 1;
        }

        for (int i = 0; i < 9; i++)
        {
            if (countList[i] != 1)
            {
                returnValue = false;
            }
        }

        xPosition = oneColumn.Fields[0].X;

        foreach (Field oneField in oneColumn.Fields)
        {
            if (xPosition != oneField.X)
            {
                returnValue = false;
            }
        }

        return returnValue;
    }

    /**
	 * Checks that the columns have the correct x and y coordinates.
	 * @param theColumn, the columns which are checked.
	 * @return bool, returns true if the columns passes the check.
	 */
    private bool checkColumns(List<Column> theColumn)
    {
        int[] countListX = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        bool returnValue = true;

        foreach (Column oneColumn in theColumn)
        {
            countListX[oneColumn.Position] += 1;
        }

        for (int i = 0; i < 9; i++)
        {
            if (countListX[i] != 1)
            {
                returnValue = false;
            }
        }

        return returnValue;
    }

    /**
	 * Checks that the fields of the block have the correct x and y coordinates.
	 * @param oneBlock, the block for which the fields are checked.
	 * @return bool, returns true if the block passes the check.
	 */
    private bool checkBlock(Block oneBlock)
    {
        bool returnValue = true;

        if (oneBlock is Box)
        {
            if (CheckBox((Box)oneBlock) == false)
            {
                returnValue = false;
            }
        }
        if (oneBlock is Row)
        {
            if (CheckRow((Row)oneBlock) == false)
            {
                returnValue = false;
            }
        }
        if (oneBlock is Column)
        {
            if (CheckColumn((Column)oneBlock) == false)
            {
                returnValue = false;
            }
        }

        return returnValue;
    }

    /**
	 * Checks that the blocks have the correct x and y coordinates.
	 * @param theBlocks, the blocks which are checked.
	 * @return bool, returns true if the blocks passes the check.
	 */
    private bool CheckBlocks(List<Block> theBlocks)
    {
        bool returnValue = true;
        List<Box> theBoxes = new List<Box>();
        List<Row> theRows = new List<Row>();
        List<Column> theColumns = new List<Column>();

        for (int i = 0; i < 27; i++)
        {
            if (theBlocks[i] is Box)
            {
                theBoxes.Add((Box)theBlocks[i]);
            }
            if (theBlocks[i] is Row)
            {
                theRows.Add((Row)theBlocks[i]);
            }
            if (theBlocks[i] is Column)
            {
                theColumns.Add((Column)theBlocks[i]);
            }
        }
        if (CheckBoxes(theBoxes) == false)
        {
            returnValue = false;
        }
        if (checkRows(theRows) == false)
        {
            returnValue = false;
        }
        if (checkColumns(theColumns) == false)
        {
            returnValue = false;
        }

        return returnValue;
    }

    /**
	 * Checks that the fields of the Line have the correct x and y coordinates.
	 * @param oneLine, the Line for which the fields are checked.
	 * @return bool, returns true if the Line passes the check.
	 */
    private bool CheckLine(Line oneLine)
    {
        bool returnValue = true;

        if (oneLine is Row)
        {
            if (CheckRow((Row)oneLine) == false)
            {
                returnValue = false;
            }
        }
        if (oneLine is Column)
        {
            if (CheckColumn((Column)oneLine) == false)
            {
                returnValue = false;
            }
        }
        return returnValue;
    }

    /**
	 * Checks that the lines have the correct x and y coordinates.
	 * @param theLines, the lines which are checked.
	 * @return bool, returns true if the lines passes the check.
	 */
    private bool CheckLines(List<Line> theLines)
    {
        bool returnValue = true;
        List<Row> theRows = new List<Row>();
        List<Column> theColumns = new List<Column>();

        for (int i = 0; i < 18; i++)
        {
            if (theLines[i] is Row)
            {
                theRows.Add((Row)theLines[i]);
            }
            if (theLines[i] is Column)
            {
                theColumns.Add((Column)theLines[i]);
            }
        }
        if (checkRows(theRows) == false)
        {
            returnValue = false;
        }
        if (checkColumns(theColumns) == false)
        {
            returnValue = false;
        }

        return returnValue;
    }

    /**
	 * Checks that the fields of the horizontal section have the correct x and y coordinates.
	 * @param oneSectionH, the horizontal section for which the fields are checked.
	 * @return bool, returns true if the horizontal section passes the check.
	 */
    private bool CheckSectionH(SectionH oneSectionH)
    {
        int[] countList = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        int yPosition;
        bool returnValue = true;

        foreach (Field oneField in oneSectionH.Fields)
        {
            countList[oneField.X] += 1;
        }

        for (int i = 0; i < 9; i++)
        {
            if (oneSectionH.X == (int)Math.Floor(i / 3d))
            {
                if (countList[i] != 1)
                {
                    returnValue = false;
                }
            }
            else
            {
                if (countList[i] != 0)
                {
                    returnValue = false;
                }
            }
        }

        yPosition = oneSectionH.Fields[0].Y;

        foreach (Field oneField in oneSectionH.Fields)
        {
            if (yPosition != oneField.Y)
            {
                returnValue = false;
            }
        }

        return returnValue;
    }

    /**
	 * Checks that the horizontal sections have the correct x and y coordinates.
	 * @param theSectionHs, the horizontal sections which are checked.
	 * @return bool, returns true if the horizontal sections passes the check.
	 */
    private bool CheckSectionHs(List<SectionH> theSectionHs)
    {
        int[] countListX = { 0, 0, 0 };
        int[] countListY = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        bool returnValue = true;

        foreach (SectionH oneSectionH in theSectionHs)
        {
            countListX[oneSectionH.X] += 1;
            countListY[oneSectionH.Y] += 1;
        }

        for (int i = 0; i < 3; i++)
        {
            if (countListX[i] != 9)
            {
                returnValue = false;
            }
        }

        for (int i = 0; i < 9; i++)
        {
            if (countListY[i] != 3)
            {
                returnValue = false;
            }
        }

        return returnValue;
    }

    /**
	 * Checks that the fields of the vertical section have the correct x and y coordinates.
	 * @param oneSectionV, the vertical section for which the fields are checked.
	 * @return bool, returns true if the vertical section passes the check.
	 */
    private bool CheckSectionV(SectionV oneSectionV)
    {
        int[] countList = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        int xPosition;
        bool returnValue = true;

        foreach (Field oneField in oneSectionV.Fields)
        {
            countList[oneField.Y] += 1;
        }

        for (int i = 0; i < 9; i++)
        {
            if (oneSectionV.Y == (int)Math.Floor(i / 3d))
            {
                if (countList[i] != 1)
                {
                    returnValue = false;
                }
            }
            else
            {
                if (countList[i] != 0)
                {
                    returnValue = false;
                }
            }
        }

        xPosition = oneSectionV.Fields[0].X;

        foreach (Field oneField in oneSectionV.Fields)
        {
            if (xPosition != oneField.X)
            {
                returnValue = false;
            }
        }

        return returnValue;
    }

    /**
	 * Checks that the vertical sections have the correct x and y coordinates.
	 * @param theSectionVs, the vertical sections which are checked.
	 * @return bool, returns true if the vertical sections passes the check.
	 */
    private bool CheckSectionVs(List<SectionV> theSectionVs)
    {
        int[] countListX = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        int[] countListY = { 0, 0, 0 };
        bool returnValue = true;

        foreach (SectionV oneSectionV in theSectionVs)
        {
            countListX[oneSectionV.X] += 1;
            countListY[oneSectionV.Y] += 1;
        }

        for (int i = 0; i < 9; i++)
        {
            if (countListX[i] != 3)
            {
                returnValue = false;
            }
        }

        for (int i = 0; i < 3; i++)
        {
            if (countListY[i] != 9)
            {
                returnValue = false;
            }
        }

        return returnValue;
    }

    /**
	 * Checks that the fields of the section have the correct x and y coordinates.
	 * @param oneSection, the section for which the fields are checked.
	 * @return bool, returns true if the section passes the check.
	 */
    private bool CheckSection(Section oneSection)
    {
        bool returnValue = true;
        if (oneSection is SectionH)
        {
            if (CheckSectionH((SectionH)oneSection) == false)
            {
                returnValue = false;
            }
        }
        if (oneSection is SectionV)
        {
            if (CheckSectionV((SectionV)oneSection) == false)
            {
                returnValue = false;
            }
        }
        return returnValue;
    }

    /**
	 * Checks that the sections have the correct x and y coordinates.
	 * @param theSections, the sections which are checked.
	 * @return bool, returns true if the sections passes the check.
	 */
    private bool CheckSections(List<Section> theSections)
    {
        bool returnValue = true;
        List<SectionH> theSectionHs = new List<SectionH>();
        List<SectionV> theSectionVs = new List<SectionV>();

        for (int i = 0; i < 54; i++)
        {
            if (theSections[i] is SectionH)
            {
                theSectionHs.Add((SectionH)theSections[i]);
            }
            if (theSections[i] is SectionV)
            {
                theSectionVs.Add((SectionV)theSections[i]);
            }
        }
        if (CheckSectionHs(theSectionHs) == false)
        {
            returnValue = false;
        }
        if (CheckSectionVs(theSectionVs) == false)
        {
            returnValue = false;
        }

        return returnValue;
    }

    /**
	 * Checks that the fields have the correct x and y coordinates.
	 * @param theFields, the fields to be checked.
	 * @return bool, returns true if the fields passes the check.
	 */
    private bool CheckFields(List<Field> theFields)
    {
        int[] countListX = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        int[] countListY = { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        bool returnValue = true;

        foreach (Field oneField in theFields)
        {
            countListX[oneField.X] += 1;
            countListY[oneField.Y] += 1;
        }

        for (int i = 0; i < 9; i++)
        {
            if (countListX[i] != 9)
            {
                returnValue = false;
            }
        }

        for (int i = 0; i < 9; i++)
        {
            if (countListY[i] != 9)
            {
                returnValue = false;
            }
        }

        return returnValue;
    }
}