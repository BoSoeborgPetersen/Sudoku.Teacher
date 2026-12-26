namespace Sudoku.Teacher.Test;

/**
 * Test of the classes that extends the abstract Section class.
 */
[TestClass]
public class SectionTest
{
    private readonly TacticEngine engine = new(new());

    //Variable for holding the horizontal section to be tested.
    private SectionH sectionH;

    //Variable for holding the vertical section to be tested.
    private SectionV sectionV;

    //Constant for holding a GameBoard, which is given to the section initializers, which is required.
    private static readonly GameBoard gameBoard = new();

    //Constant for holding the x position of the test horizontal section.
    private static readonly int sectionH_X = 2;//0-2.

    //Constant for holding the y position of the test horizontal section.
    private static readonly int sectionH_Y = 6;//0-8.

    //Constant for holding the x position of the test vertical section.
    private static readonly int sectionV_X = 8;//0-8.

    //Constant for holding the y position of the test vertical section.
    private static readonly int sectionV_Y = 0;//0-2.

    //Variable for holding the fields used to test the horizontal section.
    private readonly List<Field> sectionH_Fields = [];

    //Constant for holding the first field used to test the horizontal section.
    private readonly Field sectionH_Field1 = new(gameBoard, (sectionH_X * 3) + 0, sectionH_Y);//hXPosition * 3 + 0, hYPosition.

    //Constant for holding the second field used to test the horizontal section.
    private readonly Field sectionH_Field2 = new(gameBoard, (sectionH_X * 3) + 1, sectionH_Y);//hXPosition * 3 + 1, hYPosition.

    //Constant for holding the third field used to test the horizontal section.
    private readonly Field sectionH_Field3 = new(gameBoard, (sectionH_X * 3) + 2, sectionH_Y);//hXPosition * 3 + 2, hYPosition.

    //Variable for holding the fields used to test the vertical section.
    private readonly List<Field> sectionV_Fields = [];

    //Constant for holding the first field used to test the vertical section.
    private readonly Field sectionV_Field1 = new(gameBoard, sectionV_X, (sectionV_Y * 3) + 0);//vXPosition, vYPosition * 3 + 0.

    //Constant for holding the second field used to test the vertical section.
    private readonly Field sectionV_Field2 = new(gameBoard, sectionV_X, (sectionV_Y * 3) + 1);//vXPosition, vYPosition * 3 + 1.

    //Constant for holding the third field used to test the vertical section.
    private readonly Field sectionV_Field3 = new(gameBoard, sectionV_X, (sectionV_Y * 3) + 2);//vXPosition, vYPosition * 3 + 2.

    /**
	 * Creates the horizontal and vertical sections with the correct fields.
	 */
    [TestInitialize]

    public void SetUp()
    {
        sectionH_Fields.Add(sectionH_Field1);
        sectionH_Fields.Add(sectionH_Field2);
        sectionH_Fields.Add(sectionH_Field3);
        sectionH = new SectionH(gameBoard, sectionH_X, sectionH_Y, sectionH_Fields);
        sectionV_Fields.Add(sectionV_Field1);
        sectionV_Fields.Add(sectionV_Field2);
        sectionV_Fields.Add(sectionV_Field3);
        sectionV = new SectionV(gameBoard, sectionV_X, sectionV_Y, sectionV_Fields);
    }

    /**
	 * It is tested that the horizontal section is initialized correctly.
	 */
    [TestMethod]
    public void InitializationH()
    {
        Assert.AreEqual(gameBoard, sectionH.GameBoard);

        Assert.AreEqual(sectionH_X, sectionH.X);

        Assert.AreEqual(sectionH_Y, sectionH.Y);

        Assert.AreEqual(sectionH_Field1, sectionH.Fields[0]);
        Assert.AreEqual(sectionH_Field2, sectionH.Fields[1]);
        Assert.AreEqual(sectionH_Field3, sectionH.Fields[2]);

        var fields = sectionH.Fields;
        Assert.AreEqual(sectionH_Field1, fields[0]);
        Assert.AreEqual(sectionH_Field2, fields[1]);
        Assert.AreEqual(sectionH_Field3, fields[2]);

        Assert.IsFalse(sectionH.Solved);
    }

    /**
	 * It is tested that the vertical section is initialized correctly.
	 */
    [TestMethod]
    public void InitializationV()
    {
        Assert.AreEqual(gameBoard, sectionV.GameBoard);

        Assert.AreEqual(sectionV_X, sectionV.X);

        Assert.AreEqual(sectionV_Y, sectionV.Y);

        Assert.AreEqual(sectionV_Field1, sectionV.Fields[0]);
        Assert.AreEqual(sectionV_Field2, sectionV.Fields[1]);
        Assert.AreEqual(sectionV_Field3, sectionV.Fields[2]);

        var fields = sectionV.Fields;
        Assert.AreEqual(sectionV_Field1, fields[0]);
        Assert.AreEqual(sectionV_Field2, fields[1]);
        Assert.AreEqual(sectionV_Field3, fields[2]);

        Assert.IsFalse(sectionV.Solved);
    }

    /**
	 * Tests that the method for checking if the horizontal section is solved works correctly.
	 */
    [TestMethod]
    public void IsSolvedH()
    {
        Assert.IsFalse(sectionH.Solved);

        for (int i = 0; i < 3; i++)
            sectionH.Fields[i].Final = new Random().Next();

        Assert.IsTrue(sectionH.Solved);

        sectionH.Fields[0].Final = 0;

        Assert.IsFalse(sectionH.Solved);
    }

    /**
	 * Tests that the method for checking if the vertical section is solved works correctly.
	 */
    [TestMethod]
    public void IsSolvedV()
    {
        Assert.IsFalse(sectionV.Solved);

        for (int i = 0; i < (3 * 1); i++)
            sectionV.Fields[i].Final = new Random().Next();

        Assert.IsTrue(sectionV.Solved);

        sectionV.Fields[2].Final = 0;

        Assert.IsFalse(sectionV.Solved);
    }

    /**
	 * Tests that the method for checking if the horizontal section has the possible value (candidate),
	 * as a possibility in one of its fields.
	 */
    [TestMethod]
    public void HasCandidateH()
    {
        sectionH.Fields[1].RemoveCandidate(3);
        sectionH.Fields[2].RemoveCandidate(3);

        Assert.IsTrue(sectionH.HasCandidate(3));

        sectionH.Fields[0].RemoveCandidate(3);

        Assert.IsFalse(sectionH.HasCandidate(3));
    }

    /**
	 * Tests that the method for checking if the vertical section has the possible value (candidate),
	 * as a possibility in one of its fields.
	 */
    [TestMethod]
    public void HasCandidateV()
    {
        sectionV.Fields[1].RemoveCandidate(3);
        sectionV.Fields[2].RemoveCandidate(3);

        Assert.IsTrue(sectionV.HasCandidate(3));

        sectionV.Fields[0].RemoveCandidate(3);

        Assert.IsFalse(sectionV.HasCandidate(3));
    }

    /**
	 * Tests that the method for removing a possible value (candidate) from the fields of the horizontal section works.
	 */
    [TestMethod]
    public void RemoveCandidateH()
    {
        Assert.IsTrue(sectionH.HasCandidate(5));

        engine.Execute(new RemoveCandidates([.. sectionH.Fields], [5]));

        Assert.IsFalse(sectionH.HasCandidate(5));
    }

    /**
	 * Tests that the method for removing a possible value (candidate) from the fields of the vertical section works.
	 */
    [TestMethod]
    public void RemoveCandidateV()
    {
        Assert.IsTrue(sectionV.HasCandidate(5));

        engine.Execute(new RemoveCandidates([.. sectionV.Fields], [5]));

        Assert.IsFalse(sectionV.HasCandidate(5));
    }

    /**
	 * Tests that the method for coloring the fields of the horizontal section works.
	 */
    [TestMethod]
    public void SetColorH()
    {
        for (int i = 0; i < 3; i++)
            Assert.AreNotEqual(2, sectionH.Fields[i].Color);

        engine.Color(new RemoveCandidates([], [], new FieldColoring(sectionH.Fields, 2)));

        for (int i = 0; i < 3; i++)
            Assert.AreEqual(2, sectionH.Fields[i].Color);
    }

    /**
	 * Tests that the method for coloring the fields of the vertical section works.
	 */
    [TestMethod]
    public void SetColorV()
    {
        for (int i = 0; i < 3; i++)
            Assert.AreNotEqual(2, sectionV.Fields[i].Color);

        engine.Color(new RemoveCandidates([], [], new FieldColoring(sectionV.Fields, 2)));

        for (int i = 0; i < 3; i++)
            Assert.AreEqual(2, sectionV.Fields[i].Color);
    }

    /**
	 * Tests that the method for coloring a possible value (candidate) in the fields of the horizontal section works.
	 */
    [TestMethod]
    public void SetCandidateColorH()
    {
        for (int i = 0; i < 3; i++)
            Assert.AreNotEqual(1, sectionH.Fields[i].CandidateColor(3));

        engine.Color(new RemoveCandidates([], [], new CandidateColoring(sectionH.Fields, [3], Role.Solution)));

        for (int i = 0; i < 3; i++)
            Assert.AreEqual(1, sectionH.Fields[i].CandidateColor(3));

        foreach (Field f in sectionH.Fields) f.SetCandidateColor(3, 0);

        sectionH.Fields[1].SetSolved(4);

        engine.Color(new RemoveCandidates([], [], new CandidateColoring(sectionH.Fields, [3], Role.Solution)));

        for (int i = 0; i < 3; i++)
        {
            if (i == 1) Assert.AreNotEqual(1, sectionH.Fields[i].CandidateColor(3));
            if (i != 1) Assert.AreEqual(1, sectionH.Fields[i].CandidateColor(3));
        }
    }

    /**
	 * Tests that the method for coloring a possible value (candidate) in the fields of the vertical section works.
	 */
    [TestMethod]
    public void SetCandidateColorV()
    {
        for (int i = 0; i < 3; i++)
            Assert.AreNotEqual(1, sectionV.Fields[i].CandidateColor(3));

        engine.Color(new RemoveCandidates([], [], new CandidateColoring(sectionV.Fields, [3], Role.Solution)));

        for (int i = 0; i < 3; i++)
            Assert.AreEqual(1, sectionV.Fields[i].CandidateColor(3));

        foreach (Field f in sectionV.Fields) f.SetCandidateColor(3, 0);

        sectionV.Fields[1].SetSolved(4);

        engine.Color(new RemoveCandidates([], [], new CandidateColoring(sectionV.Fields, [3], Role.Solution)));

        for (int i = 0; i < 3; i++)
        {
            if (i == 1) Assert.AreNotEqual(1, sectionV.Fields[i].CandidateColor(3));
            if (i != 1) Assert.AreEqual(1, sectionV.Fields[i].CandidateColor(3));
        }
    }

    /**
	 * Tests that the method for getting the line of the horizontal section works.
	 */
    [TestMethod]
    public void GetLineH()
    {
        Line line = sectionH.Line;

        Assert.IsTrue(line is Row);

        Assert.AreEqual(sectionH_Y, line.Position);
    }

    /**
     * Tests that the method for getting the line of the vertical section works.
     */
    [TestMethod]
    public void GetLineV()
    {
        Line line = sectionV.Line;

        Assert.IsTrue(line is Column);

        Assert.AreEqual(sectionV_X, line.Position);
    }
}