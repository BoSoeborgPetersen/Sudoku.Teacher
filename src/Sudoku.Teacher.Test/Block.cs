//using Sudoku.Teacher.Model;
//using System.Collections.Generic;

//namespace Sudoku.Teacher.Test;

///**
// * Test of the classes that extends the abstract Block class.
// */
//[TestClass]
//public class TestBlock
//{
//    ////Variable for holding the box to be tested.
//    //private Box oneBox;

//    ////Variable for holding the row to be tested.
//    //private Row oneRow;

//    //Variable for holding the column to be tested.
//    private Column oneColumn;

//    ////Constant for holding a GameBoard, which is given to the blocks initializers, which is required.
//    //private final GameBoard oneGameBoard = new GameBoard(true);

//    ////Constant for holding the x position of the test box.
//    //private final int bXPosition = 2;//0-2.

//    ////Constant for holding the y position of the test box.
//    //private final int bYPosition = 0;//0-2.

//    ////Constant for holding the y position of the test row.
//    //private final int rYPosition = 6;//0-8.

//    ////Constant for holding the x position of the test column.
//    //private final int cXPosition = 4;//0-8.

//    ////Variable for holding the fields used to test the box.
//    //private List<Field> oneBList = new ArrayList<Field>();

//    ////Variable for holding the fields used to test the row.
//    //private List<Field> oneRList = new ArrayList<Field>();

//    ////Variable for holding the fields used to test the column.
//    //private List<Field> oneCList = new ArrayList<Field>();

//    ////Variable for holding the horizontal sections used to test the box.
//    //private List<HSection> twoBList = new ArrayList<HSection>();

//    ////Variable for holding the vertical sections used to test the box.
//    //private List<VSection> threeBList = new ArrayList<VSection>();

//    ////Variable for holding the sections used to test the row.
//    //private List<HSection> twoRList = new ArrayList<HSection>();

//    ////Variable for holding the sections used to test the column.
//    //private List<VSection> twoCList = new ArrayList<VSection>();

//    ////Variable for holding the fields used in the horizontal box test sections.
//    //private List<Field> oneSubBList = new ArrayList<Field>();

//    ////Variable for holding the fields used in the vertical box test sections.
//    //private List<Field> twoSubBList = new ArrayList<Field>();

//    ////Variable for holding the fields used in the row test sections.
//    //private List<Field> oneSubRList = new ArrayList<Field>();

//    ////Variable for holding the fields used in the column box test sections.
//    //private List<Field> oneSubCList = new ArrayList<Field>();

//    ///**
//    // * The box, row and column are created with the correct fields and sections, which also holds the fields.
//    // */
//    //@Before
//    //public void setUp()
//    //{

//    //    for (int i = 0; i < 9; i++)
//    //    {
//    //        oneBList.add(new Field(oneGameBoard, ((bXPosition * 3) + (i % 3)), ((bYPosition * 3) + (9 * (int)Math.floor(i / 3)))));
//    //        oneRList.add(new Field(oneGameBoard, i, rYPosition));
//    //        oneCList.add(new Field(oneGameBoard, cXPosition, i));
//    //    }

//    //    for (int i = 0; i < 3; i++)
//    //    {

//    //        for (int j = 0; j < 3; j++)
//    //        {
//    //            oneSubBList.add(oneBList.get(i + j));
//    //            twoSubBList.add(oneBList.get(j * 3 + i));
//    //            oneSubRList.add(oneRList.get(i + j));
//    //            oneSubCList.add(oneCList.get(i + j));
//    //        }

//    //        twoBList.add(new HSection(oneGameBoard, bXPosition, (bYPosition * 3) + i, oneSubBList));
//    //        threeBList.add(new VSection(oneGameBoard, (bXPosition * 3) + i, bYPosition, twoSubBList));
//    //        twoRList.add(new HSection(oneGameBoard, i, rYPosition, oneSubRList));
//    //        twoCList.add(new VSection(oneGameBoard, cXPosition, i, oneSubCList));
//    //    }

//    //    oneBox = new Box(oneGameBoard, bXPosition, bYPosition, oneBList, twoBList, threeBList);
//    //    oneRow = new Row(oneGameBoard, rYPosition, oneRList, twoRList);
//    //    oneColumn = new Column(oneGameBoard, cXPosition, oneCList, twoCList);
//    //}

//    ///**
//    // * It is tested that the box is initialized correctly.
//    // */
//    //@Test
//    //public void initializationBox()
//    //{
//    //    assertTrue(oneBox.getGameBoard() == oneGameBoard);

//    //    assertTrue(oneBox.getXPosition() == bXPosition);
//    //    assertTrue(oneBox.getYPosition() == bYPosition);

//    //    assertTrue(oneBox.getPosition() == bXPosition + (bYPosition * 3));

//    //    assertFalse(oneBox.isSolved());

//    //    for (int i = 0; i < 9; i++)
//    //    {
//    //        assertTrue(oneBList.get(i) == oneBox.getField(i % 3, (int)Math.floor(i / 3)));
//    //    }

//    //    assertTrue(oneBList == oneBox.getFields());

//    //    for (int i = 0; i < 3; i++)
//    //    {
//    //        assertTrue(twoBList.get(i) == oneBox.getHSection(i));

//    //        for (int j = 0; j < 3; j++)
//    //        {
//    //            assertTrue(oneSubBList.get(j) == oneBox.getHSection(i).getField(j));
//    //        }
//    //    }

//    //    assertTrue(twoBList == oneBox.getHSections());

//    //    for (int i = 0; i < 3; i++)
//    //    {
//    //        assertTrue(threeBList.get(i) == oneBox.getVSection(i));

//    //        for (int j = 0; j < 3; j++)
//    //        {
//    //            assertTrue(twoSubBList.get(j) == oneBox.getVSection(i).getField(j));
//    //        }
//    //    }

//    //    assertTrue(threeBList == oneBox.getVSections());
//    //}

//    ///**
//    // * Tests that the method for checking if the box is solved works correctly.
//    // */
//    //@Test
//    //public void isSolvedBox()
//    //{

//    //    assertFalse(oneBox.isSolved());

//    //    for (int i = 0; i < (3 * 3); i++)
//    //    {
//    //        oneBox.getField((int)Math.floor(i / 3), (i % 3)).setSolved(true);
//    //    }

//    //    assertTrue(oneBox.isSolved());

//    //    oneBox.getField(1, 2).setSolved(false);

//    //    assertFalse(oneBox.isSolved());
//    //}

//    ///**
//    // * Tests the method for checking whether or not one of the fields in the box are solved for a certain value.
//    // */
//    //@Test
//    //public void hasFinalValueBox()
//    //{
//    //    oneBox.getField(2, 1).setSolvedValue(7);

//    //    for (int i = 1; i <= 9; i++)
//    //    {
//    //        if (i != 7) { assertFalse(oneBox.hasFinalValue(i)); }
//    //    }
//    //    assertTrue(oneBox.hasFinalValue(7));
//    //}

//    ///**
//    // * It is tested that the row is initialized correctly.
//    // */
//    //@Test
//    //public void initializationRow()
//    //{
//    //    assertTrue(oneRow.getGameBoard() == oneGameBoard);

//    //    assertTrue(oneRow.getYPosition() == rYPosition);

//    //    assertTrue(oneRow.getPosition() == rYPosition);

//    //    assertFalse(oneRow.isSolved());

//    //    for (int i = 0; i < 9; i++)
//    //    {
//    //        assertTrue(oneRList.get(i) == oneRow.getField(i));
//    //    }

//    //    assertTrue(oneRList == oneRow.getFields());

//    //    for (int i = 0; i < 3; i++)
//    //    {
//    //        assertTrue(twoRList.get(i) == oneRow.getSection(i));

//    //        for (int j = 0; j < 3; j++)
//    //        {
//    //            assertTrue(oneSubRList.get(j) == oneRow.getSection(i).getField(j));
//    //        }
//    //    }

//    //    int i = 0;
//    //    List<Section> oneList = oneRow.getSections();
//    //    for (Section oneSection: oneList)
//    //    {
//    //        assertTrue(twoRList.get(i) == oneSection);
//    //        i++;
//    //    }
//    //}

//    ///**
//    // * Tests that the method for checking if the row is solved works correctly.
//    // */
//    //@Test
//    //public void isSolvedRow()
//    //{

//    //    assertFalse(oneRow.isSolved());

//    //    for (int i = 0; i < (1 * 9); i++)
//    //    {
//    //        oneRow.getField(i).setSolved(true);
//    //    }

//    //    assertTrue(oneRow.isSolved());

//    //    oneRow.getField(6).setSolved(false);

//    //    assertFalse(oneRow.isSolved());
//    //}

//    ///**
//    // * Tests the method for checking whether or not one of the fields in the row are solved for a certain value.
//    // */
//    //@Test
//    //public void hasFinalValueRow()
//    //{
//    //    oneRow.getField(6).setSolvedValue(3);

//    //    for (int i = 1; i <= 9; i++)
//    //    {
//    //        if (i != 3) { assertFalse(oneRow.hasFinalValue(i)); }
//    //    }
//    //    assertTrue(oneRow.hasFinalValue(3));
//    //}

//    ///**
//    // * It is tested that the column is initialized correctly.
//    // */
//    //@Test
//    //public void initializationColumn()
//    //{
//    //    assertTrue(oneColumn.getGameBoard() == oneGameBoard);

//    //    assertTrue(oneColumn.getXPosition() == cXPosition);

//    //    assertTrue(oneColumn.getPosition() == cXPosition);

//    //    assertFalse(oneColumn.isSolved());

//    //    for (int i = 0; i < 9; i++)
//    //    {
//    //        assertTrue(oneCList.get(i) == oneColumn.getField(i));
//    //    }

//    //    assertTrue(oneCList == oneColumn.getFields());

//    //    for (int i = 0; i < 3; i++)
//    //    {
//    //        assertTrue(twoCList.get(i) == oneColumn.getSection(i));

//    //        for (int j = 0; j < 3; j++)
//    //        {
//    //            assertTrue(oneSubCList.get(j) == oneColumn.getSection(i).getField(j));
//    //        }
//    //    }

//    //    int i = 0;
//    //    List<Section> oneList = oneColumn.getSections();
//    //    for (Section oneSection: oneList)
//    //    {
//    //        assertTrue(twoCList.get(i) == oneSection);
//    //        i++;
//    //    }
//    //}

//    ///**
//    // * Tests that the method for checking if the column is solved works correctly.
//    // */
//    //@Test
//    //public void isSolvedColumn()
//    //{

//    //    assertFalse(oneColumn.isSolved());

//    //    for (int i = 0; i < (9 * 1); i++)
//    //    {
//    //        oneColumn.getField(i).setSolved(true);
//    //    }

//    //    assertTrue(oneColumn.isSolved());

//    //    oneColumn.getField(5).setSolved(false);

//    //    assertFalse(oneColumn.isSolved());
//    //}


//    /**
//     * Tests the method for checking whether or not one of the fields in the column are solved for a certain value.
//     */
//    [TestMethod]
//    public void HasFinalValueColumn()
//    {
//        oneColumn.Fields[2].SetSolved(6);

//        for (int i = 1; i <= 9; i++)
//        {
//            if (i != 6) { Assert.IsFalse(oneColumn.HasFinal(i)); }
//        }
//        Assert.IsTrue(oneColumn.HasFinal(6));
//    }
//}