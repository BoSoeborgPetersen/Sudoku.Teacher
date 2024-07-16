using Sudoku.Teacher.ViewModel;

namespace Sudoku.Teacher.Test;

/**
 * Test of the TacticEngine class.
 */
[TestClass]
public class TacticEngineTest : TestMethods
{
    //Variable for holding the TacticEngine to be tested.
    readonly TacticEngine tacticEngine = new(new ValidateEngine());
    //Variable for holding the GameBoard to be used in the tests.
    GameBoard gameBoard;

    /**
	 * Creates a new instance of the GameBoard class and sets the variable to it,
	 * before each test is run.
	 */
    [TestInitialize]
    public void SetUp()
    {
        gameBoard = new GameBoard();
    }

    /**
	 * Sets the variable for holding the GameBoard to null, after each class,
	 * to make sure the same GameBoard is not used in two tests.
	 */
    [TestCleanup]
    public void TearDown()
    {
        gameBoard = null;
    }

    /**
	 * Tests that the number of tactics returned by the TacticEngine is positive.
	 */
    [TestMethod]
    public void GetNumberOfTactics()
    {
        Assert.IsTrue(tacticEngine.NumberOfTactics > 0);
    }

    /**
	 * Tests that the TacticEngines method, for counting the number of times,
	 * each tactic is used to solve a Sudoku, is correct by comparing it to a manual count.
	 */
    [TestMethod]
    public void GetTacticsCount()
    {
        var compareCount = new int[] { 36, 46, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 };

        GameBoard gameBoard = LoadSudoku("Data/Test18.2.before.sud");
        while (tacticEngine.ApplyTactic(gameBoard)) ;

        var testCount = tacticEngine.TacticsCount;

        CollectionAssert.AreEqual(compareCount, testCount);
    }

    /**
	 * Tests the method for telling whether or not their is still a applicable tactic,
	 * by using a ValidateEngine to keep track of when the GameBoard is solved.
	 */
    [TestMethod]
    public void HasApplicableTactic()
    {
        ValidateEngine validateEngine = new();
        GameBoard gameBoard = LoadSudoku("Data/Test6.2.before.sud");

        while (!validateEngine.ValidateFinishedGameBoard(gameBoard))
        {
            tacticEngine.ApplyTactic(gameBoard);
            Assert.IsTrue(tacticEngine.HasApplicableTactic);
        }

        tacticEngine.ApplyTactic(gameBoard);
        Assert.IsFalse(tacticEngine.HasApplicableTactic);
    }

    /**
	 * Tests the method for reseting the count of the number of times each tactic is used,
	 * by comparing the count to an empty count after a GameBoard is first solved,
	 * and the method is then executed.
	 */
    [TestMethod]
    public void ResetTacticsCount()
    {
        var compareCount = new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

        GameBoard gameBoard = LoadSudoku("Data/Test18.2.before.sud");
        while (tacticEngine.ApplyTactic(gameBoard)) ;

        tacticEngine.ResetTacticsCount();

        var testCount = tacticEngine.TacticsCount;

        CollectionAssert.AreEqual(compareCount, testCount);
    }

    /**
	 * Tests the methods for returning the name and number of the current tactic,
	 * in each step of the solving of a Sudoku, by comparing the tactics used,
	 * to a manually written list.
	 */
    [TestMethod]
    public void GetTacticCount_getCurrentTacticName()
    {
        List<int> compareTrace = [1, 2, 1, 3, 3, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 3, 1, 2, 1, 3, 1, 3, 1, 3, 1, 3, 1, 3, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 2, 1, 2, 2, 1, 2, 1, 2, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 2, 1, 2, 1, 2, 2, 2, 2, 2, 2, 2, 20];

        GameBoard gameBoard = LoadSudoku("Data/Test1.1.before.sud");
        int i = 0;
        while (tacticEngine.ApplyTactic(gameBoard))
        {
            if (tacticEngine.TacticCount != 0)
            {
                Assert.AreEqual(tacticEngine.TacticCount, compareTrace[i]);
                Assert.AreEqual(tacticEngine.CurrentTacticName, tacticEngine.TacticName(compareTrace[i]));
                i++;
            }
        }
    }

    /**
	 * Tests the method for returning the last state of the GameBoard, changing the state of the current tactic,
	 * and count of the number of times each tactic have been used, to the last state.
	 * This is done by counting the tactics used to solve a GameBoard, then going trough half of these steps,
	 * using a tactic each time, and saving the last state of GameBoard, current tactic and count,
	 * then calling the method and checking it against the last states of the GameBoard, current tactic and count.
	 * Then reverting the state of the GameBoard, current tactic and count, as much as possible,
	 * and comparing them to the beginning states of the GameBoard, current tactic and count.
	 */
    [TestMethod]
    public void GetLastGameBoard()
    {
        MainVM mainVM = new();
        mainVM.LoadStream(File.OpenRead("Data/Test13.2.before.sud"));
        int tacticsUsed = 0;
        foreach (int i in mainVM.SolvedTacticsCount())
        {
            tacticsUsed += i;
        }

        GameBoard gameBoard = LoadSudoku("Data/Test13.2.before.sud");
        GameBoard lastGameBoard = null;
        int lastTacticCount = 0;
        List<int> lastTacticsCount = null;
        for (int i = 0; i <= (tacticsUsed / 2); i++)
        {
            if (i == (tacticsUsed / 2)) { lastGameBoard = gameBoard.Copy; }
            if (i == (tacticsUsed / 2)) { lastTacticCount = tacticEngine.TacticCount; }
            if (i == (tacticsUsed / 2)) { lastTacticsCount = [.. tacticEngine.TacticsCount]; }
            tacticEngine.ApplyTactic(gameBoard);
        }

        GameBoardsAreEqual(lastGameBoard, tacticEngine.LastGameBoard());
        Assert.AreEqual(lastTacticCount, tacticEngine.TacticCount);
        CollectionAssert.AreEqual(tacticEngine.TacticsCount, lastTacticsCount);

        GameBoard tempGameBoard = tacticEngine.LastGameBoard();
        while (tempGameBoard != null)
        {
            tempGameBoard = tacticEngine.LastGameBoard();
            if (tempGameBoard != null)
            {
                gameBoard = tempGameBoard;
            }
        }

        GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test13.2.before.sud"));
        Assert.AreEqual(0, tacticEngine.TacticCount);
        CollectionAssert.AreEqual(tacticEngine.TacticsCount, new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 });
    }

    /**
	 * Tests that the name returned for each tactic number, is a nonempty string.
	 */
    [TestMethod]
    public void TacticName()
    {
        for (int i = 1; i <= tacticEngine.NumberOfTactics; i++)
        {
            Assert.IsTrue(tacticEngine.TacticName(i) != "");
        }
    }

    /**
	 * Tests the method for applying the lowest tactic, which will give result, by checking that the correct tactics are used,
	 * in the correct order, by comparing the method to a manual runing count of the number of times each tactic is used.
	 */
    [TestMethod]
    public void ApplyTactic()
    {
        GameBoard gameBoard = LoadSudoku("Data/Test18.2.before.sud");

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 2, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 3, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 3, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 4, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 5, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 6, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 6, 5, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 6, 5, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 7, 5, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 7, 5, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 7, 5, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 7, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 7, 5, 6, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 7, 5, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 8, 5, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 8, 5, 8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 9, 5, 8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 9, 5, 8, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 9, 5, 8, 0, 0, 0, 1, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 9, 5, 8, 0, 0, 0, 1, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 9, 5, 8, 0, 0, 0, 1, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 1, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 9, 5, 8, 0, 0, 0, 1, 0, 0, 3, 0, 0, 0, 0, 0, 0, 0, 1, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 9, 5, 8, 0, 0, 0, 1, 0, 0, 3, 0, 0, 0, 0, 0, 0, 0, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 9, 5, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 9, 5, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 0, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 9, 5, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 9, 6, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 10, 6, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 10, 7, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 11, 7, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 11, 8, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 12, 8, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 12, 9, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 13, 9, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 13, 10, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 14, 10, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 14, 11, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 15, 11, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 15, 12, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 15, 13, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 16, 13, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 16, 14, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 17, 14, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 17, 15, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 18, 15, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 18, 16, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 19, 16, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 19, 17, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 20, 17, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 20, 18, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 21, 18, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 21, 19, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 22, 19, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 22, 20, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 23, 20, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 23, 21, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 24, 21, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 24, 22, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 25, 22, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 25, 23, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 25, 24, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 26, 24, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 26, 25, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 27, 25, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 27, 26, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 28, 26, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 28, 27, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 28, 28, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 29, 28, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 29, 29, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 30, 29, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 30, 30, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 31, 30, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 31, 31, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 32, 31, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 32, 32, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 33, 32, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 33, 33, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 34, 33, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 34, 34, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 34, 35, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 34, 36, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 34, 37, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 34, 38, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 34, 39, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 35, 39, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 35, 40, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 36, 40, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 36, 41, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 36, 42, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 36, 43, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 36, 44, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 36, 45, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);

        tacticEngine.ApplyTactic(gameBoard);
        tacticEngine.ApplyTactic(gameBoard);
        CollectionAssert.AreEqual(new List<int>() { 36, 46, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 }, tacticEngine.TacticsCount);
    }

    /**
	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard,
	 * where the tactic has been used manually, by hand.
	 */
    [TestMethod]
    public void Tactic1()
    {
        gameBoard = LoadSudoku("Data/Test1.1.before.sud");

        Assert.IsTrue(tacticEngine.Execute(gameBoard.CleanUnits()) is not null);

        GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test1.1.after.sud"));
    }

    /**
	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard,
	 * where the tactic has been used manually, by hand.
	 */
    [TestMethod]
    [DataRow(1, "Data/Test1.1", DisplayName = "Tactic 1 - Once")]
    [DataRow(2, "Data/Test2.1", DisplayName = "Tactic 2 - Once")]
    [DataRow(3, "Data/Test3.1", DisplayName = "Tactic 3 - Once")]
    [DataRow(4, "Data/Test4.1", DisplayName = "Tactic 4 - Once")]
    [DataRow(5, "Data/Test5.1", DisplayName = "Tactic 5 - Once")]
    [DataRow(6, "Data/Test6.1", DisplayName = "Tactic 6 - Once")]
    [DataRow(7, "Data/Test7.1", DisplayName = "Tactic 7 - Once")]
    [DataRow(8, "Data/Test8.1", DisplayName = "Tactic 8 - Once")]
    [DataRow(9, "Data/Test9.1", DisplayName = "Tactic 9 - Once")]
    [DataRow(10, "Data/Test10.1", DisplayName = "Tactic 10 - Once")]
    [DataRow(11, "Data/Test11.1", DisplayName = "Tactic 11 - Once")]
    [DataRow(12, "Data/Test12.1", DisplayName = "Tactic 12 - Once")]
    [DataRow(13, "Data/Test13.1", DisplayName = "Tactic 13 - Once")]
    [DataRow(14, "Data/Test14.1", DisplayName = "Tactic 14 - Once")]
    [DataRow(15, "Data/Test15.1", DisplayName = "Tactic 15 - Once")]
    [DataRow(15, "Data/Test15.4", DisplayName = "Tactic 15 (2) - Once")]
    [DataRow(16, "Data/Test16.1", DisplayName = "Tactic 16 - Once")]
    [DataRow(16, "Data/Test16.4", DisplayName = "Tactic 16 (2) - Once")]
    [DataRow(17, "Data/Test17.1", DisplayName = "Tactic 17 - Once")]
    [DataRow(18, "Data/Test18.1", DisplayName = "Tactic 18 - Once")]
    [DataRow(19, "Data/Test19.1", DisplayName = "Tactic 19 - Once")]
    public void Tactic_Once(int tacticNumber, string testNumber)
    {
        gameBoard = LoadSudoku($"{testNumber}.before.sud");

        if (tacticNumber == 1)
        {
            Assert.IsTrue(tacticEngine.Execute(tacticEngine.Calc(gameBoard, 1)) is not null);
        }
        else
        {
            Assert.IsFalse(tacticEngine.Execute(tacticEngine.Calc(gameBoard, 1)) is not null);

            Assert.IsTrue(tacticEngine.Execute(tacticEngine.Calc(gameBoard, tacticNumber)) is not null);
        }

        GameBoardsAreEqual(gameBoard, LoadSudoku($"{testNumber}.after.sud"));
    }

    /**
	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics,
	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one,
	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	 */
    [TestMethod]
    [DataRow(new int[] { 2 }, "Data/Test2.2", DisplayName = "Tactic 2 - All")]
    [DataRow(new int[] { 2, 3 }, "Data/Test3.2", DisplayName = "Tactic 3 - All")]
    [DataRow(new int[] { 2, 4 }, "Data/Test4.2", DisplayName = "Tactic 4 - All")]
    [DataRow(new int[] { 2, 5 }, "Data/Test5.2", DisplayName = "Tactic 5 - All")]
    [DataRow(new int[] { 2, 6 }, "Data/Test6.2", DisplayName = "Tactic 6 - All")]
    [DataRow(new int[] { 2, 7 }, "Data/Test7.2", DisplayName = "Tactic 7 - All")]
    [DataRow(new int[] { 2, 8 }, "Data/Test8.2", DisplayName = "Tactic 8 - All")]
    [DataRow(new int[] { 2, 3, 4, 9 }, "Data/Test9.2", DisplayName = "Tactic 9 - All")]
    [DataRow(new int[] { 2, 10 }, "Data/Test10.2", DisplayName = "Tactic 10 - All")]
    [DataRow(new int[] { 2, 11 }, "Data/Test11.2", DisplayName = "Tactic 11 - All")]
    [DataRow(new int[] { 2, 3, 12 }, "Data/Test12.2", DisplayName = "Tactic 12 - All")]
    [DataRow(new int[] { 2, 3, 4, 5, 10, 13 }, "Data/Test13.2", DisplayName = "Tactic 13 - All")]
    [DataRow(new int[] { 2, 3, 10, 11, 14 }, "Data/Test14.2", DisplayName = "Tactic 14 - All")]
    [DataRow(new int[] { 2, 10, 15 }, "Data/Test15.2", DisplayName = "Tactic 15 - All")]
    [DataRow(new int[] { 4, 12, 15 }, "Data/Test15.5", DisplayName = "Tactic 15 (2) - All")]
    [DataRow(new int[] { 3, 5, 10, 11, 12, 16 }, "Data/Test16.2", DisplayName = "Tactic 16 - All")]
    [DataRow(new int[] { 4, 5, 10, 16 }, "Data/Test16.5", DisplayName = "Tactic 16 (2) - All")]
    [DataRow(new int[] { 3, 5, 10, 11, 12, 17 }, "Data/Test17.2", DisplayName = "Tactic 17 - All")]
    [DataRow(new int[] { 3, 7, 10, 17, 18 }, "Data/Test18.2", DisplayName = "Tactic 18 - All")]
    [DataRow(new int[] { 4, 5, 10, 19 }, "Data/Test19.2", DisplayName = "Tactic 19 - All")]
    public void Tactic_All(int[] tactics, string testNumber)
    {
        gameBoard = LoadSudoku($"{testNumber}.before.sud");

        var i = 0;
        while (i < tactics.Length)
        {
            tacticEngine.Execute(tacticEngine.Calc(gameBoard, 1));
            var result = tacticEngine.Execute(tacticEngine.Calc(gameBoard, tactics[i++])) is not null;
            if (result) i = 0;
        }

        GameBoardsAreEqual(LoadSudoku($"{testNumber}.after.sud"), gameBoard);
    }

    /**
	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard,
	 * to a matching one, which have had the coloring applied manually, by hand.
	 */
    [TestMethod]
    [DataRow(2, "Data/Test2.3", DisplayName = "Tactic 2 - Color")]
    [DataRow(3, "Data/Test3.3", DisplayName = "Tactic 3 - Color")]
    [DataRow(4, "Data/Test4.3", DisplayName = "Tactic 4 - Color")]
    [DataRow(5, "Data/Test5.3", DisplayName = "Tactic 5 - Color")]
    [DataRow(6, "Data/Test6.3", DisplayName = "Tactic 6 - Color")]
    [DataRow(7, "Data/Test7.3", DisplayName = "Tactic 7 - Color")]
    [DataRow(8, "Data/Test8.3", DisplayName = "Tactic 8 - Color")]
    [DataRow(9, "Data/Test9.3", DisplayName = "Tactic 9 - Color")]
    [DataRow(10, "Data/Test10.3", DisplayName = "Tactic 10 - Color")]
    [DataRow(11, "Data/Test11.3", DisplayName = "Tactic 11 - Color")]
    [DataRow(12, "Data/Test12.3", DisplayName = "Tactic 12 - Color")]
    [DataRow(13, "Data/Test13.3", DisplayName = "Tactic 13 - Color")]
    [DataRow(14, "Data/Test14.3", DisplayName = "Tactic 14 - Color")]
    [DataRow(15, "Data/Test15.3", DisplayName = "Tactic 15 - Color")]
    [DataRow(15, "Data/Test15.6", DisplayName = "Tactic 15 (2) - Color")]
    [DataRow(16, "Data/Test16.3", DisplayName = "Tactic 16 - Color")]
    [DataRow(16, "Data/Test16.6", DisplayName = "Tactic 16 (2) - Color")]
    [DataRow(17, "Data/Test17.3", DisplayName = "Tactic 17 - Color")]
    [DataRow(18, "Data/Test18.3", DisplayName = "Tactic 18 - Color")]
    [DataRow(19, "Data/Test19.3", DisplayName = "Tactic 19 - Color")]
    public void Tactic_Color(int tacticNumber, string testNumber)
    {
        gameBoard = LoadSudoku($"{testNumber}.before.sud");

        Assert.IsFalse(tacticEngine.Execute(tacticEngine.Calc(gameBoard, 1)) is not null);

        Assert.IsTrue(tacticEngine.Color(tacticEngine.Calc(gameBoard, tacticNumber)) is not null);

        GameBoardsAreEqual(LoadSudoku($"{testNumber}.after.sud"), gameBoard);
    }

    /**
	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times,
	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
	 */
    [TestMethod]
    [DataRow(1, "Data/Test1.1", DisplayName = "Tactic 1 - Count")]
    [DataRow(2, "Data/Test2.2", DisplayName = "Tactic 2 - Count")]
    [DataRow(3, "Data/Test3.2", DisplayName = "Tactic 3 - Count")]
    [DataRow(4, "Data/Test4.2", DisplayName = "Tactic 4 - Count")]
    [DataRow(5, "Data/Test5.2", DisplayName = "Tactic 5 - Count")]
    [DataRow(6, "Data/Test6.2", DisplayName = "Tactic 6 - Count")]
    [DataRow(7, "Data/Test7.2", DisplayName = "Tactic 7 - Count")]
    [DataRow(8, "Data/Test8.2", DisplayName = "Tactic 8 - Count")]
    [DataRow(9, "Data/Test9.2", DisplayName = "Tactic 9 - Count")]
    [DataRow(10, "Data/Test10.2", DisplayName = "Tactic 10 - Count")]
    [DataRow(11, "Data/Test11.2", DisplayName = "Tactic 11 - Count")]
    [DataRow(12, "Data/Test12.2", DisplayName = "Tactic 12 - Count")]
    [DataRow(13, "Data/Test13.2", DisplayName = "Tactic 13 - Count")]
    [DataRow(14, "Data/Test14.2", DisplayName = "Tactic 14 - Count")]
    [DataRow(15, "Data/Test15.2", DisplayName = "Tactic 15 - Count")]
    [DataRow(15, "Data/Test15.5", DisplayName = "Tactic 15 (2) - Count")]
    [DataRow(16, "Data/Test16.2", DisplayName = "Tactic 16 - Count")]
    [DataRow(16, "Data/Test16.5", DisplayName = "Tactic 16 (2) - Count")]
    [DataRow(17, "Data/Test17.2", DisplayName = "Tactic 17 - Count")]
    [DataRow(18, "Data/Test18.2", DisplayName = "Tactic 18 - Count")]
    [DataRow(19, "Data/Test19.2", DisplayName = "Tactic 19 - Count")]
    public void Tactic_Count(int tacticNumber, string testNumber)
    {
        gameBoard = LoadSudoku($"{testNumber}.before.sud");

        TacticEngine tacticEngine = new(new ValidateEngine());

        while (tacticEngine.HasApplicableTactic)
        {
            tacticEngine.ApplyTactic(this.gameBoard);
        }

        var testCount = tacticEngine.TacticsCount;

        var compareCount = CountSolution(LoadSudoku($"{testNumber}.before.sud"));

        CollectionAssert.AreEqual(compareCount, testCount);
    }

    /**
	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so,
	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used,
	 * and when to a list of the same, created by the test method for exactly that.
	 */
    [TestMethod]
    [DataRow(1, "Data/Test1.1", DisplayName = "Tactic 1 - Trace")]
    [DataRow(2, "Data/Test2.2", DisplayName = "Tactic 2 - Trace")]
    [DataRow(3, "Data/Test3.2", DisplayName = "Tactic 3 - Trace")]
    [DataRow(4, "Data/Test4.2", DisplayName = "Tactic 4 - Trace")]
    [DataRow(5, "Data/Test5.2", DisplayName = "Tactic 5 - Trace")]
    [DataRow(6, "Data/Test6.2", DisplayName = "Tactic 6 - Trace")]
    [DataRow(7, "Data/Test7.2", DisplayName = "Tactic 7 - Trace")]
    [DataRow(8, "Data/Test8.2", DisplayName = "Tactic 8 - Trace")]
    [DataRow(9, "Data/Test9.2", DisplayName = "Tactic 9 - Trace")]
    [DataRow(10, "Data/Test10.2", DisplayName = "Tactic 10 - Trace")]
    [DataRow(11, "Data/Test11.2", DisplayName = "Tactic 11 - Trace")]
    [DataRow(12, "Data/Test12.2", DisplayName = "Tactic 12 - Trace")]
    [DataRow(13, "Data/Test13.2", DisplayName = "Tactic 13 - Trace")]
    [DataRow(14, "Data/Test14.2", DisplayName = "Tactic 14 - Trace")]
    [DataRow(15, "Data/Test15.2", DisplayName = "Tactic 15 - Trace")]
    [DataRow(15, "Data/Test15.5", DisplayName = "Tactic 15 (2) - Trace")]
    [DataRow(16, "Data/Test16.2", DisplayName = "Tactic 16 - Trace")]
    [DataRow(16, "Data/Test16.5", DisplayName = "Tactic 16 (2) - Trace")]
    [DataRow(17, "Data/Test17.2", DisplayName = "Tactic 17 - Trace")]
    [DataRow(18, "Data/Test18.2", DisplayName = "Tactic 18 - Trace")]
    [DataRow(19, "Data/Test19.2", DisplayName = "Tactic 19 - Trace")]
    public void Tactic_Trace(int tacticNumber, string testNumber)
    {
        gameBoard = LoadSudoku($"{testNumber}.before.sud");

        List<int> testTrace = [];
        TacticEngine tacticEngine = new(new ValidateEngine());

        while (tacticEngine.HasApplicableTactic)
        {
            tacticEngine.ApplyTactic(gameBoard);
            if (tacticEngine.TacticCount != 0)
            {
                testTrace.Add(tacticEngine.TacticCount);
            }
        }

        List<int> compareTrace = TraceSolution(LoadSudoku($"{testNumber}.before.sud"));

        CollectionAssert.AreEqual(testTrace, compareTrace);
    }
}