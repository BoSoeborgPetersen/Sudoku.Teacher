using Sudoku.Teacher.ViewModel;

namespace Sudoku.Teacher.Test;


/**
 * Test of the TacticEngine class.
 */
[TestClass]
public class TacticEngineTest : TestMethods
{
	//Variable for holding the TacticEngine to be tested.
	TacticEngine tacticEngine = new(new ValidateEngine());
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
		while (tacticEngine.ApplyTactic(gameBoard)) { };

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
		while (tacticEngine.ApplyTactic(gameBoard)) { };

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
        List<int> compareTrace = new()
        {
            1,
            2,
            1,
            3,
            3,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            3,
            1,
            2,
            1,
            3,
            1,
            3,
            1,
            3,
            1,
            3,
            1,
            3,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            2,
            1,
            2,
            2,
            1,
            2,
            1,
            2,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            1,
            2,
            2,
            1,
            2,
            1,
            2,
            2,
            2,
            2,
            2,
            2,
            2,
            20
        };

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
		mainVM.Load(File.OpenRead("Data/Test13.2.before.sud"));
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
			if (i == (tacticsUsed / 2)) { lastTacticsCount = tacticEngine.TacticsCount.ToList(); }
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

        Assert.IsTrue(tacticEngine.Execute(tacticEngine.Tactic1(gameBoard)).Any());

		GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test1.1.after.sud"));
	}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic1count()
	//{
	//	gameBoard = LoadSudoku("Data/Test1.1.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test1.1.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic1trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test1.1.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test1.1.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	/**
	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	 * where the tactic has been used manually, by hand. 
	 */
	[TestMethod]
	public void Tactic2once()
	{
		gameBoard = LoadSudoku("Data/Test2.1.before.sud");

        Assert.IsFalse(tacticEngine.Execute(tacticEngine.Tactic1(gameBoard)).Any());

        Assert.IsTrue(tacticEngine.Execute(tacticEngine.Tactic2(gameBoard)).Any());

        GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test2.1.after.sud"));
	}

	/**
	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	 */
	[TestMethod]
	public void Tactic2all()
	{
		gameBoard = LoadSudoku("Data/Test2.2.before.sud");

		do
		{
            tacticEngine.Execute(tacticEngine.Tactic1(gameBoard));
		} while (gameBoard.Solved == false && tacticEngine.Execute(tacticEngine.Tactic2(gameBoard)).Any());

		GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test2.2.after.sud"));
	}

	/**
	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	 * to a matching one, which have had the coloring applied manually, by hand.
	 */
	[TestMethod]
	public void Tactic2color()
	{
		gameBoard = LoadSudoku("Data/Test2.3.before.sud");

        Assert.IsFalse(tacticEngine.Execute(tacticEngine.Tactic1(gameBoard)).Any());

        Assert.IsTrue(tacticEngine.Color(tacticEngine.Tactic2(gameBoard)).Any());

		GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test2.3.after.sud"));
	}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic2count()
	//{
	//	gameBoard = LoadSudoku("Data/Test2.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(this.gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test2.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic2trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test2.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test2.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	/**
	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	 * where the tactic has been used manually, by hand. 
	 */
	[TestMethod]
	public void Tactic3once()
	{
		gameBoard = LoadSudoku("Data/Test3.1.before.sud");

        Assert.IsFalse(tacticEngine.Execute(tacticEngine.Tactic1(gameBoard)).Any());

        Assert.IsTrue(tacticEngine.Execute(tacticEngine.Tactic3(gameBoard).Take(1)).Any());

		GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test3.1.after.sud"));
	}

	/**
	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	 */
	[TestMethod]
	public void Tactic3all()
	{
		gameBoard = LoadSudoku("Data/Test3.2.before.sud");

		do
		{
			do
			{
                tacticEngine.Execute(tacticEngine.Tactic1(gameBoard));
            } while (gameBoard.Solved == false && tacticEngine.Execute(tacticEngine.Tactic2(gameBoard).Take(1)).Any());

            tacticEngine.Execute(tacticEngine.Tactic1(gameBoard));

        } while (gameBoard.Solved == false && tacticEngine.Execute(tacticEngine.Tactic3(gameBoard).Take(1)).Any());

		GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test3.2.after.sud"));
	}

	/**
	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	 * to a matching one, which have had the coloring applied manually, by hand.
	 */
	[TestMethod]
	public void Tactic3color()
	{
		gameBoard = LoadSudoku("Data/Test3.3.before.sud");

        Assert.IsFalse(tacticEngine.Execute(tacticEngine.Tactic1(gameBoard)).Any());

        Assert.IsTrue(tacticEngine.Color(tacticEngine.Tactic3(gameBoard).Take(1)).Any());

        GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test3.3.after.sud"));
	}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic3count()
	//{
	//	gameBoard = LoadSudoku("Data/Test3.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test3.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic3trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test3.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test3.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	/**
	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	 * where the tactic has been used manually, by hand. 
	 */
	[TestMethod]
	public void Tactic4once()
	{
		gameBoard = LoadSudoku("Data/Test4.1.before.sud");

        Assert.IsFalse(tacticEngine.Execute(tacticEngine.Tactic1(gameBoard)).Any());

        Assert.IsTrue(tacticEngine.Execute(tacticEngine.Tactic4(gameBoard).Take(1)).Any());

        GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test4.1.after.sud"));
	}

	/**
	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	 */
	[TestMethod]
	public void Tactic4all()
	{
		gameBoard = LoadSudoku("Data/Test4.2.before.sud");

		do
		{
			do
			{
                tacticEngine.Execute(tacticEngine.Tactic1(gameBoard));
            } while (gameBoard.Solved == false && tacticEngine.Execute(tacticEngine.Tactic2(gameBoard).Take(1)).Any());

            tacticEngine.Execute(tacticEngine.Tactic1(gameBoard));

        } while (gameBoard.Solved == false && tacticEngine.Execute(tacticEngine.Tactic4(gameBoard).Take(1)).Any());

		GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test4.2.after.sud"));
	}

	/**
	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	 * to a matching one, which have had the coloring applied manually, by hand.
	 */
	[TestMethod]
	public void Tactic4color()
	{
		gameBoard = LoadSudoku("Data/Test4.3.before.sud");

        Assert.IsFalse(tacticEngine.Execute(tacticEngine.Tactic1(gameBoard)).Any());

        Assert.IsTrue(tacticEngine.Color(tacticEngine.Tactic4(gameBoard).Take(1)).Any());

        GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test4.3.after.sud"));
	}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic4count()
	//{
	//	gameBoard = LoadSudoku("Data/Test4.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test4.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic4trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test4.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test4.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	/**
	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	 * where the tactic has been used manually, by hand. 
	 */
	[TestMethod]
	public void Tactic5once()
	{
		gameBoard = LoadSudoku("Data/Test5.1.before.sud");

        Assert.IsFalse(tacticEngine.Execute(tacticEngine.Tactic1(gameBoard)).Any());

        Assert.IsTrue(tacticEngine.Execute(tacticEngine.Tactic5(gameBoard).Take(1)).Any());

        GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test5.1.after.sud"));
	}

	/**
	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	 */
	[TestMethod]
	public void Tactic5all()
	{
		gameBoard = LoadSudoku("Data/Test5.2.before.sud");

		do
		{
			do
			{
                tacticEngine.Execute(tacticEngine.Tactic1(gameBoard));
            } while (gameBoard.Solved == false && tacticEngine.Execute(tacticEngine.Tactic2(gameBoard).Take(1)).Any());

            tacticEngine.Execute(tacticEngine.Tactic1(gameBoard));

        } while (gameBoard.Solved == false && tacticEngine.Execute(tacticEngine.Tactic5(gameBoard).Take(1)).Any());

		GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test5.2.after.sud"));
	}

	/**
	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	 * to a matching one, which have had the coloring applied manually, by hand.
	 */
	[TestMethod]
	public void Tactic5color()
	{
		gameBoard = LoadSudoku("Data/Test5.3.before.sud");

        Assert.IsFalse(tacticEngine.Execute(tacticEngine.Tactic1(gameBoard)).Any());

        Assert.IsTrue(tacticEngine.Color(tacticEngine.Tactic5(gameBoard).Take(1)).Any());

        GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test5.3.after.sud"));
	}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic5count()
	//{
	//	gameBoard = LoadSudoku("Data/Test5.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test5.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic5trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test5.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test5.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	/**
	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	 * where the tactic has been used manually, by hand. 
	 */
	[TestMethod]
	public void Tactic6once()
	{
		gameBoard = LoadSudoku("Data/Test6.1.before.sud");

        Assert.IsFalse(tacticEngine.Execute(tacticEngine.Tactic1(gameBoard)).Any());

        Assert.IsTrue(tacticEngine.Execute(tacticEngine.Tactic6(gameBoard).Take(1)).Any());

		GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test6.1.after.sud"));
	}

	/**
	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	 */
	[TestMethod]
	public void Tactic6all()
	{
		gameBoard = LoadSudoku("Data/Test6.2.before.sud");

		do
		{
			do
			{
                tacticEngine.Execute(tacticEngine.Tactic1(gameBoard));
            } while (gameBoard.Solved == false && tacticEngine.Execute(tacticEngine.Tactic2(gameBoard).Take(1)).Any());

            tacticEngine.Execute(tacticEngine.Tactic1(gameBoard));

        } while (gameBoard.Solved == false && tacticEngine.Execute(tacticEngine.Tactic6(gameBoard).Take(1)).Any());

		GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test6.2.after.sud"));
	}

	/**
	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	 * to a matching one, which have had the coloring applied manually, by hand.
	 */
	[TestMethod]
	public void Tactic6color()
	{
		gameBoard = LoadSudoku("Data/Test6.3.before.sud");

        Assert.IsFalse(tacticEngine.Execute(tacticEngine.Tactic1(gameBoard)).Any());

        Assert.IsTrue(tacticEngine.Color(tacticEngine.Tactic6(gameBoard).Take(1)).Any());

        GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test6.3.after.sud"));
	}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic6count()
	//{
	//	gameBoard = LoadSudoku("Data/Test6.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test6.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic6trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test6.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test6.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	// * where the tactic has been used manually, by hand. 
	// */
	//[TestMethod]
	//public void Tactic7once()
	//{
	//	gameBoard = LoadSudoku("Data/Test7.1.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard));

	//	Assert.IsTrue(tacticEngine.Tactic7(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test7.1.after.sud"));
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	// * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	// * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	// */
	//[TestMethod]
	//public void Tactic7all()
	//{
	//	gameBoard = LoadSudoku("Data/Test7.2.before.sud");

	//	do
	//	{
	//		do
	//		{
	//			tacticEngine.Tactic1(gameBoard);
	//		} while (gameBoard.Solved == false && tacticEngine.Tactic2(gameBoard, false));

	//		tacticEngine.Tactic1(gameBoard);

	//	} while (gameBoard.Solved == false && tacticEngine.Tactic7(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test7.2.after.sud"));
	//}

	///**
	// * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	// * to a matching one, which have had the coloring applied manually, by hand.
	// */
	//[TestMethod]
	//public void Tactic7color()
	//{
	//	gameBoard = LoadSudoku("Data/Test7.3.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard));

	//	Assert.IsTrue(tacticEngine.Tactic7(gameBoard, true));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test7.3.after.sud"));
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic7count()
	//{
	//	gameBoard = LoadSudoku("Data/Test7.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test7.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic7trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test7.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test7.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	// * where the tactic has been used manually, by hand. 
	// */
	//[TestMethod]
	//public void Tactic8once()
	//{
	//	gameBoard = LoadSudoku("Data/Test8.1.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard));

	//	Assert.IsTrue(tacticEngine.Tactic8(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test8.1.after.sud"));
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	// * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	// * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	// */
	//[TestMethod]
	//public void Tactic8all()
	//{
	//	gameBoard = LoadSudoku("Data/Test8.2.before.sud");

	//	do
	//	{
	//		do
	//		{
	//			tacticEngine.Tactic1(gameBoard);
	//		} while (gameBoard.Solved == false && tacticEngine.Tactic2(gameBoard, false));

	//		tacticEngine.Tactic1(gameBoard);

	//	} while (gameBoard.Solved == false && tacticEngine.Tactic8(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test8.2.after.sud"));
	//}

	///**
	// * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	// * to a matching one, which have had the coloring applied manually, by hand.
	// */
	//[TestMethod]
	//public void Tactic8color()
	//{
	//	gameBoard = LoadSudoku("Data/Test8.3.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard));

	//	Assert.IsTrue(tacticEngine.Tactic8(gameBoard, true));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test8.3.after.sud"));
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic8count()
	//{
	//	gameBoard = LoadSudoku("Data/Test8.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test8.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic8trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test8.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test8.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	// * where the tactic has been used manually, by hand. 
	// */
	//[TestMethod]
	//public void Tactic9once()
	//{
	//	gameBoard = LoadSudoku("Data/Test9.1.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic9(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test9.1.after.sud"));
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	// * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	// * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	// */
	//[TestMethod]
	//public void Tactic9all()
	//{
	//	gameBoard = LoadSudoku("Data/Test9.2.before.sud");

	//	do
	//	{
	//		do
	//		{
	//			do
	//			{
	//				do
	//				{
	//					tacticEngine.Tactic1(gameBoard);
	//				} while (gameBoard.Solved == false && tacticEngine.Tactic2(gameBoard, false));

	//				tacticEngine.Tactic1(gameBoard);

	//			} while (gameBoard.Solved == false && tacticEngine.Tactic3(gameBoard, false));

	//			tacticEngine.Tactic1(gameBoard);

	//		} while (gameBoard.Solved == false && tacticEngine.Tactic4(gameBoard, false));

	//		tacticEngine.Tactic1(gameBoard);

	//	} while (gameBoard.Solved == false && tacticEngine.Tactic9(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test9.2.after.sud"));
	//}

	///**
	// * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	// * to a matching one, which have had the coloring applied manually, by hand.
	// */
	//[TestMethod]
	//public void Tactic9color()
	//{
	//	gameBoard = LoadSudoku("Data/Test9.3.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic9(gameBoard, true));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test9.3.after.sud"));
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic9count()
	//{
	//	gameBoard = LoadSudoku("Data/Test9.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test9.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic9trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test9.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test9.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	// * where the tactic has been used manually, by hand. 
	// */
	//[TestMethod]
	//public void Tactic10once()
	//{
	//	gameBoard = LoadSudoku("Data/Test10.1.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard));

	//	Assert.IsTrue(tacticEngine.Tactic10(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test10.1.after.sud"));
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	// * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	// * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	// */
	//[TestMethod]
	//public void Tactic10all()
	//{
	//	gameBoard = LoadSudoku("Data/Test10.2.before.sud");

	//	do
	//	{
	//		do
	//		{

	//			tacticEngine.Tactic1(gameBoard);

	//		} while (gameBoard.Solved == false && tacticEngine.Tactic2(gameBoard, false));

	//		tacticEngine.Tactic1(gameBoard);

	//	} while (gameBoard.Solved == false && tacticEngine.Tactic10(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test10.2.after.sud"));
	//}

	///**
	// * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	// * to a matching one, which have had the coloring applied manually, by hand.
	// */
	//[TestMethod]
	//public void Tactic10color()
	//{
	//	gameBoard = LoadSudoku("Data/Test10.3.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard));

	//	Assert.IsTrue(tacticEngine.Tactic10(gameBoard, true));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test10.3.after.sud"));
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic10count()
	//{
	//	gameBoard = LoadSudoku("Data/Test10.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test10.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic10trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test10.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test10.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	// * where the tactic has been used manually, by hand. 
	// */
	//[TestMethod]
	//public void Tactic11once()
	//{
	//	gameBoard = LoadSudoku("Data/Test11.1.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard));

	//	Assert.IsTrue(tacticEngine.Tactic11(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test11.1.after.sud"));
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	// * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	// * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	// */
	//[TestMethod]
	//public void Tactic11all()
	//{
	//	gameBoard = LoadSudoku("Data/Test11.2.before.sud");

	//	do
	//	{
	//		do
	//		{
	//			tacticEngine.Tactic1(gameBoard);
	//		} while (gameBoard.Solved == false && tacticEngine.Tactic2(gameBoard, false));

	//		tacticEngine.Tactic1(gameBoard);

	//	} while (gameBoard.Solved == false && tacticEngine.Tactic11(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test11.2.after.sud"));
	//}

	///**
	// * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	// * to a matching one, which have had the coloring applied manually, by hand.
	// */
	//[TestMethod]
	//public void Tactic11color()
	//{
	//	gameBoard = LoadSudoku("Data/Test11.3.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard));

	//	Assert.IsTrue(tacticEngine.Tactic11(gameBoard, true));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test11.3.after.sud"));
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic11count()
	//{
	//	gameBoard = LoadSudoku("Data/Test11.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test11.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic11trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test11.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test11.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	// * where the tactic has been used manually, by hand. 
	// */
	//[TestMethod]
	//public void Tactic12once()
	//{
	//	gameBoard = LoadSudoku("Data/Test12.1.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic12(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test12.1.after.sud"));
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	// * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	// * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	// */
	//[TestMethod]
	//public void Tactic12all()
	//{
	//	gameBoard = LoadSudoku("Data/Test12.2.before.sud");

	//	do
	//	{
	//		do
	//		{
	//			do
	//			{
	//				tacticEngine.Tactic1(gameBoard);
	//			} while (gameBoard.Solved == false && tacticEngine.Tactic2(gameBoard, false));

	//			tacticEngine.Tactic1(gameBoard);

	//		} while (gameBoard.Solved == false && tacticEngine.Tactic3(gameBoard, false));

	//		tacticEngine.Tactic1(gameBoard);

	//	} while (gameBoard.Solved == false && tacticEngine.Tactic12(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test12.2.after.sud"));
	//}

	///**
	// * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	// * to a matching one, which have had the coloring applied manually, by hand.
	// */
	//[TestMethod]
	//public void Tactic12color()
	//{
	//	gameBoard = LoadSudoku("Data/Test12.3.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic12(gameBoard, true));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test12.3.after.sud"));
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic12count()
	//{
	//	gameBoard = LoadSudoku("Data/Test12.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test12.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic12trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test12.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test12.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	// * where the tactic has been used manually, by hand. 
	// */
	//[TestMethod]
	//public void Tactic13once()
	//{
	//	gameBoard = LoadSudoku("Data/Test13.1.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic13(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test13.1.after.sud"));
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	// * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	// * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	// */
	//[TestMethod]
	//public void Tactic13all()
	//{
	//	gameBoard = LoadSudoku("Data/Test13.2.before.sud");

	//	do
	//	{
	//		do
	//		{
	//			do
	//			{
	//				do
	//				{
	//					do
	//					{
	//						do
	//						{
	//							tacticEngine.Tactic1(gameBoard);
	//						} while (gameBoard.Solved == false && tacticEngine.Tactic2(gameBoard, false));

	//						tacticEngine.Tactic1(gameBoard);

	//					} while (gameBoard.Solved == false && tacticEngine.Tactic3(gameBoard, false));

	//					tacticEngine.Tactic1(gameBoard);

	//				} while (gameBoard.Solved == false && tacticEngine.Tactic4(gameBoard, false));

	//				tacticEngine.Tactic1(gameBoard);

	//			} while (gameBoard.Solved == false && tacticEngine.Tactic5(gameBoard, false));

	//			tacticEngine.Tactic1(gameBoard);

	//		} while (gameBoard.Solved == false && tacticEngine.Tactic10(gameBoard, false));

	//		tacticEngine.Tactic1(gameBoard);

	//	} while (gameBoard.Solved == false && tacticEngine.Tactic13(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test13.2.after.sud"));
	//}

	///**
	// * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	// * to a matching one, which have had the coloring applied manually, by hand.
	// */
	//[TestMethod]
	//public void Tactic13color()
	//{
	//	gameBoard = LoadSudoku("Data/Test13.3.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic13(gameBoard, true));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test13.3.after.sud"));
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic13count()
	//{
	//	gameBoard = LoadSudoku("Data/Test13.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test13.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic13trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test13.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test13.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	// * where the tactic has been used manually, by hand. 
	// */
	//[TestMethod]
	//public void Tactic14once()
	//{
	//	gameBoard = LoadSudoku("Data/Test14.1.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic14(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test14.1.after.sud"));
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	// * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	// * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	// */
	//[TestMethod]
	//public void Tactic14all()
	//{
	//	gameBoard = LoadSudoku("Data/Test14.2.before.sud");

	//	do
	//	{
	//		do
	//		{
	//			do
	//			{
	//				do
	//				{
	//					do
	//					{
	//						tacticEngine.Tactic1(gameBoard);
	//					} while (gameBoard.Solved == false && tacticEngine.Tactic2(gameBoard, false));

	//					tacticEngine.Tactic1(gameBoard);

	//				} while (gameBoard.Solved == false && tacticEngine.Tactic3(gameBoard, false));

	//				tacticEngine.Tactic1(gameBoard);

	//			} while (gameBoard.Solved == false && tacticEngine.Tactic10(gameBoard, false));

	//			tacticEngine.Tactic1(gameBoard);

	//		} while (gameBoard.Solved == false && tacticEngine.Tactic11(gameBoard, false));

	//		tacticEngine.Tactic1(gameBoard);

	//	} while (gameBoard.Solved == false && tacticEngine.Tactic14(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test14.2.after.sud"));
	//}

	///**
	// * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	// * to a matching one, which have had the coloring applied manually, by hand.
	// */
	//[TestMethod]
	//public void Tactic14color()
	//{
	//	gameBoard = LoadSudoku("Data/Test14.3.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic14(gameBoard, true));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test14.3.after.sud"));
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic14count()
	//{
	//	gameBoard = LoadSudoku("Data/Test14.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;


	//	var compareCount = CountSolution(LoadSudoku("Data/Test14.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic14trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test14.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test14.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	// * where the tactic has been used manually, by hand. 
	// */
	//[TestMethod]
	//public void Tactic15_1once()
	//{
	//	gameBoard = LoadSudoku("Data/Test15.1.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic15(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test15.1.after.sud"));
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	// * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	// * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	// */
	//[TestMethod]
	//public void Tactic15_1all()
	//{
	//	gameBoard = LoadSudoku("Data/Test15.2.before.sud");

	//	do
	//	{
	//		do
	//		{
	//			do
	//			{
	//				tacticEngine.Tactic1(gameBoard);
	//			} while (gameBoard.Solved == false && tacticEngine.Tactic2(gameBoard, false));

	//			tacticEngine.Tactic1(gameBoard);

	//		} while (gameBoard.Solved == false && tacticEngine.Tactic10(gameBoard, false));

	//		tacticEngine.Tactic1(gameBoard);

	//	} while (gameBoard.Solved == false && tacticEngine.Tactic15(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test15.2.after.sud"));
	//}

	///**
	// * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	// * to a matching one, which have had the coloring applied manually, by hand.
	// */
	//[TestMethod]
	//public void Tactic15_1color()
	//{
	//	gameBoard = LoadSudoku("Data/Test15.3.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic15(gameBoard, true));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test15.3.after.sud"));
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic15_1count()
	//{
	//	gameBoard = LoadSudoku("Data/Test15.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test15.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic15_1trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test15.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test15.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	// * where the tactic has been used manually, by hand. 
	// */
	//[TestMethod]
	//public void Tactic15_2once()
	//{
	//	gameBoard = LoadSudoku("Data/Test15.4.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic15(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test15.4.after.sud"));
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	// * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	// * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	// */
	//[TestMethod]
	//public void Tactic15_2all()
	//{
	//	gameBoard = LoadSudoku("Data/Test15.5.before.sud");

	//	do
	//	{
	//		do
	//		{
	//			do
	//			{
	//				tacticEngine.Tactic1(gameBoard);
	//			} while (gameBoard.Solved == false && tacticEngine.Tactic4(gameBoard, false));

	//			tacticEngine.Tactic1(gameBoard);

	//		} while (gameBoard.Solved == false && tacticEngine.Tactic12(gameBoard, false));

	//		tacticEngine.Tactic1(gameBoard);

	//	} while (gameBoard.Solved == false && tacticEngine.Tactic15(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test15.5.after.sud"));
	//}

	///**
	// * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	// * to a matching one, which have had the coloring applied manually, by hand.
	// */
	//[TestMethod]
	//public void Tactic15_2color()
	//{
	//	gameBoard = LoadSudoku("Data/Test15.6.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic15(gameBoard, true));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test15.6.after.sud"));
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic15_2count()
	//{
	//	gameBoard = LoadSudoku("Data/Test15.5.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test15.5.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic15_2trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test15.5.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test15.5.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	// * where the tactic has been used manually, by hand. 
	// */
	//[TestMethod]
	//public void Tactic16_1once()
	//{
	//	gameBoard = LoadSudoku("Data/Test16.1.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic16(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test16.1.after.sud"));
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	// * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	// * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	// */
	//[TestMethod]
	//public void Tactic16_1all()
	//{
	//	gameBoard = LoadSudoku("Data/Test16.2.before.sud");

	//	do
	//	{
	//		do
	//		{
	//			do
	//			{
	//				do
	//				{
	//					do
	//					{
	//						do
	//						{
	//							do
	//							{
	//								tacticEngine.Tactic1(gameBoard);
	//							} while (gameBoard.Solved == false && tacticEngine.Tactic2(gameBoard, false));

	//							tacticEngine.Tactic1(gameBoard);

	//						} while (gameBoard.Solved == false && tacticEngine.Tactic3(gameBoard, false));

	//						tacticEngine.Tactic1(gameBoard);

	//					} while (gameBoard.Solved == false && tacticEngine.Tactic5(gameBoard, false));

	//					tacticEngine.Tactic1(gameBoard);

	//				} while (gameBoard.Solved == false && tacticEngine.Tactic10(gameBoard, false));

	//				tacticEngine.Tactic1(gameBoard);

	//			} while (gameBoard.Solved == false && tacticEngine.Tactic11(gameBoard, false));

	//			tacticEngine.Tactic1(gameBoard);

	//		} while (gameBoard.Solved == false && tacticEngine.Tactic12(gameBoard, false));

	//		tacticEngine.Tactic1(gameBoard);

	//	} while (gameBoard.Solved == false && tacticEngine.Tactic16(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test16.2.after.sud"));
	//}

	///**
	// * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	// * to a matching one, which have had the coloring applied manually, by hand.
	// */
	//[TestMethod]
	//public void Tactic16_1color()
	//{
	//	gameBoard = LoadSudoku("Data/Test16.3.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic16(gameBoard, true));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test16.3.after.sud"));
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic16_1count()
	//{
	//	gameBoard = LoadSudoku("Data/Test16.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test16.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic16_1trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test16.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test16.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	// * where the tactic has been used manually, by hand. 
	// */
	//[TestMethod]
	//public void Tactic16_2once()
	//{
	//	gameBoard = LoadSudoku("Data/Test16.4.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic16(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test16.4.after.sud"));
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	// * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	// * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	// */
	//[TestMethod]
	//public void Tactic16_2all()
	//{
	//	gameBoard = LoadSudoku("Data/Test16.5.before.sud");

	//	do
	//	{
	//		do
	//		{
	//			do
	//			{
	//				do
	//				{

	//					tacticEngine.Tactic1(gameBoard);

	//				} while (gameBoard.Solved == false && tacticEngine.Tactic4(gameBoard, false));

	//				tacticEngine.Tactic1(gameBoard);

	//			} while (gameBoard.Solved == false && tacticEngine.Tactic5(gameBoard, false));

	//			tacticEngine.Tactic1(gameBoard);

	//		} while (gameBoard.Solved == false && tacticEngine.Tactic10(gameBoard, false));

	//		tacticEngine.Tactic1(gameBoard);

	//	} while (gameBoard.Solved == false && tacticEngine.Tactic16(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test16.5.after.sud"));
	//}

	///**
	// * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	// * to a matching one, which have had the coloring applied manually, by hand.
	// */
	//[TestMethod]
	//public void Tactic16_2color()
	//{
	//	gameBoard = LoadSudoku("Data/Test16.6.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic16(gameBoard, true));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test16.6.after.sud"));
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic16_2count()
	//{
	//	gameBoard = LoadSudoku("Data/Test16.5.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test16.5.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic16_2trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test16.5.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test16.5.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	// * where the tactic has been used manually, by hand. 
	// */
	//[TestMethod]
	//public void Tactic17once()
	//{
	//	gameBoard = LoadSudoku("Data/Test17.1.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic17(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test17.1.after.sud"));
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	// * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	// * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	// */
	//[TestMethod]
	//public void Tactic17all()
	//{
	//	gameBoard = LoadSudoku("Data/Test17.2.before.sud");

	//	do
	//	{
	//		do
	//		{
	//			do
	//			{
	//				do
	//				{
	//					do
	//					{
	//						do
	//						{
	//							do
	//							{
	//								tacticEngine.Tactic1(gameBoard);
	//							} while (gameBoard.Solved == false && tacticEngine.Tactic2(gameBoard, false));

	//							tacticEngine.Tactic1(gameBoard);

	//						} while (gameBoard.Solved == false && tacticEngine.Tactic3(gameBoard, false));

	//						tacticEngine.Tactic1(gameBoard);

	//					} while (gameBoard.Solved == false && tacticEngine.Tactic5(gameBoard, false));

	//					tacticEngine.Tactic1(gameBoard);

	//				} while (gameBoard.Solved == false && tacticEngine.Tactic10(gameBoard, false));

	//				tacticEngine.Tactic1(gameBoard);

	//			} while (gameBoard.Solved == false && tacticEngine.Tactic11(gameBoard, false));

	//			tacticEngine.Tactic1(gameBoard);

	//		} while (gameBoard.Solved == false && tacticEngine.Tactic12(gameBoard, false));

	//		tacticEngine.Tactic1(gameBoard);

	//	} while (gameBoard.Solved == false && tacticEngine.Tactic17(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test17.2.after.sud"));
	//}

	///**
	// * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	// * to a matching one, which have had the coloring applied manually, by hand.
	// */
	//[TestMethod]
	//public void Tactic17color()
	//{
	//	gameBoard = LoadSudoku("Data/Test17.3.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic17(gameBoard, true));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test17.3.after.sud"));
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic17count()
	//{
	//	gameBoard = LoadSudoku("Data/Test17.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test17.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic17trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test17.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test17.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	// * where the tactic has been used manually, by hand. 
	// */
	//[TestMethod]
	//public void Tactic18once()
	//{
	//	gameBoard = LoadSudoku("Data/Test18.1.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic18(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test18.1.after.sud"));
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	// * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	// * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	// */
	//[TestMethod]
	//public void Tactic18all()
	//{
	//	gameBoard = LoadSudoku("Data/Test18.2.before.sud");

	//	do
	//	{
	//		do
	//		{
	//			do
	//			{
	//				do
	//				{
	//					do
	//					{
	//						do
	//						{
	//							tacticEngine.Tactic1(gameBoard);
	//						} while (gameBoard.Solved == false && tacticEngine.Tactic2(gameBoard, false));

	//						tacticEngine.Tactic1(gameBoard);

	//					} while (gameBoard.Solved == false && tacticEngine.Tactic3(gameBoard, false));

	//					tacticEngine.Tactic1(gameBoard);

	//				} while (gameBoard.Solved == false && tacticEngine.Tactic7(gameBoard, false));

	//				tacticEngine.Tactic1(gameBoard);

	//			} while (gameBoard.Solved == false && tacticEngine.Tactic10(gameBoard, false));

	//			tacticEngine.Tactic1(gameBoard);

	//		} while (gameBoard.Solved == false && tacticEngine.Tactic17(gameBoard, false));

	//		tacticEngine.Tactic1(gameBoard);

	//	} while (gameBoard.Solved == false && tacticEngine.Tactic18(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test18.2.after.sud"));
	//}

	///**
	// * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	// * to a matching one, which have had the coloring applied manually, by hand.
	// */
	//[TestMethod]
	//public void Tactic18color()
	//{
	//	gameBoard = LoadSudoku("Data/Test18.3.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic18(gameBoard, true));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test18.3.after.sud"));
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic18count()
	//{
	//	gameBoard = LoadSudoku("Data/Test18.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test18.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic18trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test18.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test18.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
	// * where the tactic has been used manually, by hand. 
	// */
	//[TestMethod]
	//public void Tactic19once()
	//{
	//	gameBoard = LoadSudoku("Data/Test19.1.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic19(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test19.1.after.sud"));
	//}

	///**
	// * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
	// * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
	// * where these tactics have been used manually, by hand, also as many times as possible while getting results.
	// */
	//[TestMethod]
	//public void Tactic19all()
	//{
	//	gameBoard = LoadSudoku("Data/Test19.2.before.sud");

	//	do
	//	{
	//		do
	//		{
	//			do
	//			{
	//				do
	//				{
	//					tacticEngine.Tactic1(gameBoard);
	//				} while (gameBoard.Solved == false && tacticEngine.Tactic4(gameBoard, false));

	//				tacticEngine.Tactic1(gameBoard);

	//			} while (gameBoard.Solved == false && tacticEngine.Tactic5(gameBoard, false));

	//			tacticEngine.Tactic1(gameBoard);

	//		} while (gameBoard.Solved == false && tacticEngine.Tactic10(gameBoard, false));

	//		tacticEngine.Tactic1(gameBoard);

	//	} while (gameBoard.Solved == false && tacticEngine.Tactic19(gameBoard, false));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test19.2.after.sud"));
	//}

	///**
	// * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
	// * to a matching one, which have had the coloring applied manually, by hand.
	// */
	//[TestMethod]
	//public void Tactic19color()
	//{
	//	gameBoard = LoadSudoku("Data/Test19.3.before.sud");

	//	Assert.IsFalse(tacticEngine.Tactic1(gameBoard)); //Notice Assert.IsFalse.

	//	Assert.IsTrue(tacticEngine.Tactic19(gameBoard, true));

	//	GameBoardsAreEqual(gameBoard, LoadSudoku("Data/Test19.3.after.sud"));
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
	// * each tactic have been used, to a count of the same, done by the test method for the same thing.
	// */
	//[TestMethod]
	//public void Tactic19count()
	//{
	//	gameBoard = LoadSudoku("Data/Test19.2.before.sud");

	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//	}

	//	var testCount = tacticEngine.TacticsCount;

	//	var compareCount = CountSolution(LoadSudoku("Data/Test19.2.before.sud"));

	//	CollectionAssert.AreEqual(testCount, compareCount);
	//}

	///**
	// * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
	// * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
	// * and when to a list of the same, created by the test method for exactly that.
	// */
	//[TestMethod]
	//public void Tactic19trace()
	//{
	//	gameBoard = LoadSudoku("Data/Test19.2.before.sud");

	//	List<int> testTrace = new();
	//	TacticEngine tacticEngine = new(new ValidateEngine());

	//	while (tacticEngine.HasApplicableTactic)
	//	{
	//		tacticEngine.ApplyTactic(gameBoard);
	//		if (tacticEngine.TacticCount != 0)
	//		{
	//			testTrace.Add(tacticEngine.TacticCount);
	//		}
	//	}

	//	List<int> compareTrace = TraceSolution(LoadSudoku("Data/Test19.2.before.sud"));

	//	CollectionAssert.AreEqual(testTrace, compareTrace);
	//}
}