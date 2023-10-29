namespace Sudoku.Teacher.Test;

/**
 * Test of the classes that extends the abstract Section class.
 */
[TestClass]
public class SectionTest
{
    //Variable for holding the horizontal section to be tested.
    private SectionH oneSectionH;

    //Variable for holding the vertical section to be tested.
    private SectionV oneSectionV;

    //Constant for holding a GameBoard, which is given to the section initializers, which is required.
    private static GameBoard oneGameBoard = new GameBoard();

    //Constant for holding the x position of the test horizontal section.
    private static int hXPosition = 2;//0-2.

    //Constant for holding the y position of the test horizontal section.
    private static int hYPosition = 6;//0-8.

    //Constant for holding the x position of the test vertical section.
    private static int vXPosition = 8;//0-8.

    //Constant for holding the y position of the test vertical section.
    private static int vYPosition = 0;//0-2.

    //Variable for holding the fields used to test the horizontal section.
    private List<Field> oneList = new List<Field>();

    //Constant for holding the first field used to test the horizontal section.
    private Field oneXField = new Field(oneGameBoard, hXPosition * 3 + 0, hYPosition);//hXPosition * 3 + 0, hYPosition.

    //Constant for holding the second field used to test the horizontal section.
    private Field twoXField = new Field(oneGameBoard, hXPosition * 3 + 1, hYPosition);//hXPosition * 3 + 1, hYPosition.

    //Constant for holding the third field used to test the horizontal section.
    private Field threeXField = new Field(oneGameBoard, hXPosition * 3 + 2, hYPosition);//hXPosition * 3 + 2, hYPosition.

    //Variable for holding the fields used to test the vertical section.
    private List<Field> twoList = new List<Field>();

    //Constant for holding the first field used to test the vertical section.
    private Field oneYField = new Field(oneGameBoard, vXPosition, vYPosition * 3 + 0);//vXPosition, vYPosition * 3 + 0.

    //Constant for holding the second field used to test the vertical section.
    private Field twoYField = new Field(oneGameBoard, vXPosition, vYPosition * 3 + 1);//vXPosition, vYPosition * 3 + 1.

    //Constant for holding the third field used to test the vertical section.
    private Field threeYField = new Field(oneGameBoard, vXPosition, vYPosition * 3 + 2);//vXPosition, vYPosition * 3 + 2.

    //Variable for holding fields, used by the tests.
    private List<Field> threeList = new List<Field>();

    /**
	 * Creates the horizontal and vertical sections with the correct fields.
	 */
    [TestInitialize]

    public void SetUp()
    {
        oneList.Add(oneXField);
        oneList.Add(twoXField);
        oneList.Add(threeXField);
        oneSectionH = new SectionH(oneGameBoard, hXPosition, hYPosition, oneList);
        twoList.Add(oneYField);
        twoList.Add(twoYField);
        twoList.Add(threeYField);
        oneSectionV = new SectionV(oneGameBoard, vXPosition, vYPosition, twoList);
    }

    /**
	 * Clears the list of fields used in the tests.
	 */
    [TestCleanup]
    public void TearDown()
    {
        threeList.Clear();
    }

    /**
	 * It is tested that the horizontal section is initialized correctly.
	 */
    [TestMethod]
    public void InitializationH()
    {
        Assert.IsTrue(oneSectionH.GameBoard == oneGameBoard);

        Assert.IsTrue(oneSectionH.X == hXPosition);

        Assert.IsTrue(oneSectionH.Y == hYPosition);

        Assert.IsTrue(oneSectionH.Fields[0] == oneXField);
        Assert.IsTrue(oneSectionH.Fields[1] == twoXField);
        Assert.IsTrue(oneSectionH.Fields[2] == threeXField);

        threeList = oneSectionH.Fields;
        Assert.IsTrue(threeList[0] == oneXField);
        Assert.IsTrue(threeList[1] == twoXField);
        Assert.IsTrue(threeList[2] == threeXField);

        Assert.IsFalse(oneSectionH.Solved);
    }

    /**
	 * It is tested that the vertical section is initialized correctly.
	 */
    [TestMethod]
    public void InitializationV()
    {
        Assert.IsTrue(oneSectionV.GameBoard == oneGameBoard);

        Assert.IsTrue(oneSectionV.X == vXPosition);

        Assert.IsTrue(oneSectionV.Y == vYPosition);

        Assert.IsTrue(oneSectionV.Fields[0] == oneYField);
        Assert.IsTrue(oneSectionV.Fields[1] == twoYField);
        Assert.IsTrue(oneSectionV.Fields[2] == threeYField);

        threeList = oneSectionV.Fields;
        Assert.IsTrue(threeList[0] == oneYField);
        Assert.IsTrue(threeList[1] == twoYField);
        Assert.IsTrue(threeList[2] == threeYField);

        Assert.IsFalse(oneSectionV.Solved);
    }

    /**
	 * Tests that the method for checking if the horizontal section is solved works correctly.
	 */
    [TestMethod]
    public void IsSolvedH()
    {

        Assert.IsFalse(oneSectionH.Solved);

        for (int i = 0; i < (1 * 3); i++)
        {
            oneSectionH.Fields[i].Solved = true;
        }

        Assert.IsTrue(oneSectionH.Solved);

        oneSectionH.Fields[0].Solved = false;

        Assert.IsFalse(oneSectionH.Solved);
    }

    /**
	 * Tests that the method for checking if the vertical section is solved works correctly.
	 */
    [TestMethod]
    public void IsSolvedV()
    {

        Assert.IsFalse(oneSectionV.Solved);

        for (int i = 0; i < (3 * 1); i++)
        {
            oneSectionV.Fields[i].Solved = true;
        }

        Assert.IsTrue(oneSectionV.Solved);

        oneSectionV.Fields[2].Solved = false;

        Assert.IsFalse(oneSectionV.Solved);
    }

    /**
	 * Tests that the method for checking if the horizontal section has the possible value (candidate), 
	 * as a possibility in one of its fields.
	 */
    [TestMethod]
    public void HasCandidateH()
    {
        oneSectionH.Fields[1].RemoveCandidate(3);
        oneSectionH.Fields[2].RemoveCandidate(3);

        Assert.IsTrue(oneSectionH.HasCandidate(3));

        oneSectionH.Fields[0].RemoveCandidate(3);

        Assert.IsFalse(oneSectionH.HasCandidate(3));
    }

    /**
	 * Tests that the method for checking if the vertical section has the possible value (candidate), 
	 * as a possibility in one of its fields.
	 */
    [TestMethod]
    public void HasCandidateV()
    {
        oneSectionV.Fields[1].RemoveCandidate(3);
        oneSectionV.Fields[2].RemoveCandidate(3);

        Assert.IsTrue(oneSectionV.HasCandidate(3));

        oneSectionV.Fields[0].RemoveCandidate(3);

        Assert.IsFalse(oneSectionV.HasCandidate(3));
    }

    /**
	 * Tests that the method for removing a possible value (candidate) from the fields of the horizontal section works.
	 */
    [TestMethod]
    public void RemoveCandidateH()
    {
        Assert.IsTrue(oneSectionH.HasCandidate(5));

        oneSectionH.RemoveCandidate(5);

        Assert.IsFalse(oneSectionH.HasCandidate(5));
    }

    /**
	 * Tests that the method for removing a possible value (candidate) from the fields of the vertical section works.
	 */
    [TestMethod]
    public void RemoveCandidateV()
    {
        Assert.IsTrue(oneSectionV.HasCandidate(5));

        oneSectionV.RemoveCandidate(5);

        Assert.IsFalse(oneSectionV.HasCandidate(5));
    }

    /**
	 * Tests that the method for coloring the fields of the horizontal section works.
	 */
    [TestMethod]
    public void SetColorH()
    {
        for (int i = 0; i < 3; i++)
        {
            Assert.IsFalse(oneSectionH.Fields[i].Color == 2);
        }

        oneSectionH.SetColor(2);

        for (int i = 0; i < 3; i++)
        {
            Assert.IsTrue(oneSectionH.Fields[i].Color == 2);
        }
    }

    /**
	 * Tests that the method for coloring the fields of the vertical section works.
	 */
    [TestMethod]
    public void SetColorV()
    {
        for (int i = 0; i < 3; i++)
        {
            Assert.IsFalse(oneSectionV.Fields[i].Color == 2);
        }

        oneSectionV.SetColor(2);

        for (int i = 0; i < 3; i++)
        {
            Assert.IsTrue(oneSectionV.Fields[i].Color == 2);
        }
    }

    /**
	 * Tests that the method for coloring a possible value (candidate) in the fields of the horizontal section works.
	 */
    [TestMethod]
    public void SetCandidateColorH()
    {
        for (int i = 0; i < 3; i++)
        {
            Assert.IsFalse(oneSectionH.Fields[i].CandidateColor(3) == 1);
        }

        oneSectionH.SetCandidateColor(3, 1);

        for (int i = 0; i < 3; i++)
        {
            Assert.IsTrue(oneSectionH.Fields[i].CandidateColor(3) == 1);
        }

        oneSectionH.SetCandidateColor(3, 0);

        oneSectionH.Fields[1].SetSolved(4);

        oneSectionH.SetCandidateColor(3, 1);

        for (int i = 0; i < 3; i++)
        {
            if (i == 1) { Assert.IsFalse(oneSectionH.Fields[i].CandidateColor(3) == 1); }
            if (i != 1) { Assert.IsTrue(oneSectionH.Fields[i].CandidateColor(3) == 1); }
        }
    }

    /**
	 * Tests that the method for coloring a possible value (candidate) in the fields of the vertical section works.
	 */
    [TestMethod]
    public void SetCandidateColorV()
    {
        for (int i = 0; i < 3; i++)
        {
            Assert.IsFalse(oneSectionV.Fields[i].CandidateColor(3) == 1);
        }

        oneSectionV.SetCandidateColor(3, 1);

        for (int i = 0; i < 3; i++)
        {
            Assert.IsTrue(oneSectionV.Fields[i].CandidateColor(3) == 1);
        }

        oneSectionV.SetCandidateColor(3, 0);

        oneSectionV.Fields[1].SetSolved(4);

        oneSectionV.SetCandidateColor(3, 1);

        for (int i = 0; i < 3; i++)
        {
            if (i == 1) { Assert.IsFalse(oneSectionV.Fields[i].CandidateColor(3) == 1); }
            if (i != 1) { Assert.IsTrue(oneSectionV.Fields[i].CandidateColor(3) == 1); }
        }
    }

    /**
	 * Tests that the method for getting the line of the horizontal section works.
	 */
    [TestMethod]
    public void GetLineH()
    {
        Line oneLine = oneSectionH.Line;

        Assert.IsTrue(oneLine is Row);

        Assert.IsTrue(oneLine.Position == hYPosition);
    }

    /**
     * Tests that the method for getting the line of the vertical section works.
     */
    [TestMethod]
    public void GetLineV()
    {
        Line oneLine = oneSectionV.Line;

        Assert.IsTrue(oneLine is Column);

        Assert.IsTrue(oneLine.Position == vXPosition);
    }
}