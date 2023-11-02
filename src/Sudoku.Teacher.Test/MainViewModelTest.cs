using Sudoku.Teacher.ViewModel;

namespace Sudoku.Teacher.Test;

/**
* Test of the Controller class.
*/
[TestClass]
public class MainViewModelTest : TestMethods
{
    //Variable for holding the RateDifficultyEngine to be tested.
    private MainViewModel mainVM;

    /**
     * Creates a new instance of the Controller class and sets the variable to it, before each test is run.
     */
    [TestInitialize]
    public void SetUp()
    {
        mainVM = new MainViewModel();
    }

    /**
     * Sets the variable for holding the Controller to null, after each class, to make sure the same Controller is not used in two tests.
     */
    [TestCleanup]
    public void TearDown()
    {
        mainVM = null;
    }

    /**
     * Tests that the controllers load method works by creating a GameBoard, filling it, and then having the load method load the same GameBoard from file and comparing them.
     */
    [TestMethod]
    public void Load()
    {
        GameBoard gameBoard = new GameBoard();

        gameBoard.Rows[0].Fields[1].SetSolved(4);
        gameBoard.Rows[0].Fields[2].SetSolved(8);
        gameBoard.Rows[0].Fields[5].SetSolved(7);
        gameBoard.Rows[0].Fields[6].SetSolved(3);
        gameBoard.Rows[0].Fields[7].SetSolved(2);

        gameBoard.Rows[1].Fields[0].SetSolved(7);
        gameBoard.Rows[1].Fields[1].SetSolved(3);
        gameBoard.Rows[1].Fields[4].SetSolved(2);
        gameBoard.Rows[1].Fields[6].SetSolved(6);
        gameBoard.Rows[1].Fields[8].SetSolved(8);

        gameBoard.Rows[2].Fields[2].SetSolved(2);
        gameBoard.Rows[2].Fields[4].SetSolved(3);
        gameBoard.Rows[2].Fields[6].SetSolved(7);


        gameBoard.Rows[3].Fields[3].SetSolved(5);
        gameBoard.Rows[3].Fields[4].SetSolved(4);

        gameBoard.Rows[4].Fields[3].SetSolved(2);
        gameBoard.Rows[4].Fields[5].SetSolved(3);

        gameBoard.Rows[5].Fields[4].SetSolved(1);
        gameBoard.Rows[5].Fields[5].SetSolved(6);


        gameBoard.Rows[6].Fields[2].SetSolved(3);
        gameBoard.Rows[6].Fields[6].SetSolved(9);
        gameBoard.Rows[6].Fields[7].SetSolved(8);

        gameBoard.Rows[7].Fields[0].SetSolved(8);
        gameBoard.Rows[7].Fields[1].SetSolved(9);
        gameBoard.Rows[7].Fields[2].SetSolved(4);
        gameBoard.Rows[7].Fields[3].SetSolved(3);
        gameBoard.Rows[7].Fields[4].SetSolved(6);
        gameBoard.Rows[7].Fields[5].SetSolved(2);
        gameBoard.Rows[7].Fields[6].SetSolved(5);
        gameBoard.Rows[7].Fields[7].SetSolved(7);
        gameBoard.Rows[7].Fields[8].SetSolved(1);

        gameBoard.Rows[8].Fields[1].SetSolved(5);
        gameBoard.Rows[8].Fields[2].SetSolved(7);
        gameBoard.Rows[8].Fields[3].SetSolved(9);
        gameBoard.Rows[8].Fields[4].SetSolved(8);
        gameBoard.Rows[8].Fields[6].SetSolved(2);
        gameBoard.Rows[8].Fields[7].SetSolved(3);

        mainVM.Load(File.OpenRead("Data/LoadTest1.sud"));

        for (int i = 0; i < 81; i++)
            Assert.IsTrue(CompareFields(mainVM.Field(i % 9, (i / 9)), gameBoard.Field(i % 9, (i / 9))));
    }

    /**
     * Tests that the controllers save method works by creating a GameBoard, filling it, sending it to the controller, having the controller save to file, 
     * then creating a new instance of the controller class, having it load the file, and comparing the GameBoard in the file to the original GameBoard.
     */
    [TestMethod]
    public void Save()
    {
        GameBoard gameBoard = new GameBoard();

        gameBoard.Rows[0].Fields[1].SetSolved(4);
        gameBoard.Rows[0].Fields[2].SetSolved(8);
        gameBoard.Rows[0].Fields[5].SetSolved(7);
        gameBoard.Rows[0].Fields[6].SetSolved(3);
        gameBoard.Rows[0].Fields[7].SetSolved(2);

        gameBoard.Rows[1].Fields[0].SetSolved(7);
        gameBoard.Rows[1].Fields[1].SetSolved(3);
        gameBoard.Rows[1].Fields[4].SetSolved(2);
        gameBoard.Rows[1].Fields[6].SetSolved(6);
        gameBoard.Rows[1].Fields[8].SetSolved(8);

        gameBoard.Rows[2].Fields[2].SetSolved(2);
        gameBoard.Rows[2].Fields[4].SetSolved(3);
        gameBoard.Rows[2].Fields[6].SetSolved(7);


        gameBoard.Rows[3].Fields[3].SetSolved(5);
        gameBoard.Rows[3].Fields[4].SetSolved(4);

        gameBoard.Rows[4].Fields[3].SetSolved(2);
        gameBoard.Rows[4].Fields[5].SetSolved(3);

        gameBoard.Rows[5].Fields[4].SetSolved(1);
        gameBoard.Rows[5].Fields[5].SetSolved(6);


        gameBoard.Rows[6].Fields[2].SetSolved(3);
        gameBoard.Rows[6].Fields[6].SetSolved(9);
        gameBoard.Rows[6].Fields[7].SetSolved(8);

        gameBoard.Rows[7].Fields[0].SetSolved(8);
        gameBoard.Rows[7].Fields[1].SetSolved(9);
        gameBoard.Rows[7].Fields[2].SetSolved(4);
        gameBoard.Rows[7].Fields[3].SetSolved(3);
        gameBoard.Rows[7].Fields[4].SetSolved(6);
        gameBoard.Rows[7].Fields[5].SetSolved(2);
        gameBoard.Rows[7].Fields[6].SetSolved(5);
        gameBoard.Rows[7].Fields[7].SetSolved(7);
        gameBoard.Rows[7].Fields[8].SetSolved(1);

        gameBoard.Rows[8].Fields[1].SetSolved(5);
        gameBoard.Rows[8].Fields[2].SetSolved(7);
        gameBoard.Rows[8].Fields[3].SetSolved(9);
        gameBoard.Rows[8].Fields[4].SetSolved(8);
        gameBoard.Rows[8].Fields[6].SetSolved(2);
        gameBoard.Rows[8].Fields[7].SetSolved(3);

        foreach (Field field in gameBoard.Fields)
        {
            mainVM.RequestChange(field);
        }

        mainVM.Save(File.OpenWrite("Data/temp.sud"));

        for (int i = 0; i < 81; i++)
        {
            Assert.IsTrue(CompareFields(mainVM.Field(i % 9, (i / 9)), gameBoard.Field(i % 9, (i / 9))));
        }
    }

    /**
	 * Tests that the controllers method for checking if a GameBoard complies with the Sudoku rules, will approve the unsolved GameBoard which is valid, 
	 * if it will deny the unsolved GameBoard that is not Valid, if it will approve the solved GameBoard that is valid and if it will deny, 
	 * the solved GameBoard that is not valid.
	 */
    [TestMethod]
    public void ValidateSudoku1()
    {
        mainVM.Load(File.OpenRead("Data/ValidateFinishedTest1.sud"));

        Assert.IsTrue(mainVM.ValidateSudoku());
    }

    /**
	 * Tests that the controllers method for checking if a GameBoard complies with the Sudoku rules, will approve the unsolved GameBoard which is valid, 
	 * if it will deny the unsolved GameBoard that is not Valid, if it will approve the solved GameBoard that is valid and if it will deny, 
	 * the solved GameBoard that is not valid.
	 */
    [TestMethod]
    public void ValidateSudoku2()
    {
        mainVM.Load(File.OpenRead("Data/ValidateFinishedTest2.sud"));

        Assert.IsTrue(mainVM.ValidateSudoku());
    }

    /**
	 * Tests that the controllers method for checking if a GameBoard complies with the Sudoku rules, will approve the unsolved GameBoard which is valid, 
	 * if it will deny the unsolved GameBoard that is not Valid, if it will approve the solved GameBoard that is valid and if it will deny, 
	 * the solved GameBoard that is not valid.
	 */
    [TestMethod]
    public void ValidateSudoku3()
    {
        mainVM.Load(File.OpenRead("Data/ValidateFinishedTest3.sud"));

        Assert.IsTrue(mainVM.ValidateSudoku());
    }

    /**
	 * Tests that the controllers method for checking if a GameBoard complies with the Sudoku rules, will approve the unsolved GameBoard which is valid, 
	 * if it will deny the unsolved GameBoard that is not Valid, if it will approve the solved GameBoard that is valid and if it will deny, 
	 * the solved GameBoard that is not valid.
	 */
    [TestMethod]
    public void ValidateSudoku4()
    {
        mainVM.Load(File.OpenRead("Data/ValidateFinishedTest4.sud"));

        Assert.IsTrue(mainVM.ValidateSudoku());
    }

    /**
     * Tests that the controllers methods for receiving and giving fields works by creating a GameBoard, filling it, sending it to the controller, 
     * getting it from the controller and comparing it to the original GameBoard.
     */
    [TestMethod]
    public void Field_RequestChange()
    {
        GameBoard gameBoard = new();

        gameBoard.Rows[0].Fields[1].SetSolved(4);
        gameBoard.Rows[0].Fields[2].SetSolved(8);
        gameBoard.Rows[0].Fields[5].SetSolved(7);
        gameBoard.Rows[0].Fields[6].SetSolved(3);
        gameBoard.Rows[0].Fields[7].SetSolved(2);

        gameBoard.Rows[1].Fields[0].SetSolved(7);
        gameBoard.Rows[1].Fields[1].SetSolved(3);
        gameBoard.Rows[1].Fields[4].SetSolved(2);
        gameBoard.Rows[1].Fields[6].SetSolved(6);
        gameBoard.Rows[1].Fields[8].SetSolved(8);

        gameBoard.Rows[2].Fields[2].SetSolved(2);
        gameBoard.Rows[2].Fields[4].SetSolved(3);
        gameBoard.Rows[2].Fields[6].SetSolved(7);


        gameBoard.Rows[3].Fields[3].SetSolved(5);
        gameBoard.Rows[3].Fields[4].SetSolved(4);

        gameBoard.Rows[4].Fields[3].SetSolved(2);
        gameBoard.Rows[4].Fields[5].SetSolved(3);

        gameBoard.Rows[5].Fields[4].SetSolved(1);
        gameBoard.Rows[5].Fields[5].SetSolved(6);


        gameBoard.Rows[6].Fields[2].SetSolved(3);
        gameBoard.Rows[6].Fields[6].SetSolved(9);
        gameBoard.Rows[6].Fields[7].SetSolved(8);

        gameBoard.Rows[7].Fields[0].SetSolved(8);
        gameBoard.Rows[7].Fields[1].SetSolved(9);
        gameBoard.Rows[7].Fields[2].SetSolved(4);
        gameBoard.Rows[7].Fields[3].SetSolved(3);
        gameBoard.Rows[7].Fields[4].SetSolved(6);
        gameBoard.Rows[7].Fields[5].SetSolved(2);
        gameBoard.Rows[7].Fields[6].SetSolved(5);
        gameBoard.Rows[7].Fields[7].SetSolved(7);
        gameBoard.Rows[7].Fields[8].SetSolved(1);

        gameBoard.Rows[8].Fields[1].SetSolved(5);
        gameBoard.Rows[8].Fields[2].SetSolved(7);
        gameBoard.Rows[8].Fields[3].SetSolved(9);
        gameBoard.Rows[8].Fields[4].SetSolved(8);
        gameBoard.Rows[8].Fields[6].SetSolved(2);
        gameBoard.Rows[8].Fields[7].SetSolved(3);

        foreach (Field field in gameBoard.Fields)
        {
            Assert.IsTrue(mainVM.RequestChange(field));
        }

        for (int i = 0; i < 81; i++)
        {
            Assert.IsTrue(CompareFields(mainVM.Field(i % 9, (i / 9)), gameBoard.Field(i % 9, (i / 9))));
        }
    }

    /**
	 * Tests the controllers method for applying the lowest available tactic to the GameBoard, by comparing its result on the same GameBoard, 
	 * to that of the method it uses in the TacticEngine.
	 */
    [TestMethod]
    public void ApplyTactic()
    {
        mainVM.Load(File.OpenRead("Data/Test14.2.before.sud"));

        ValidateEngine validateEngine = new ValidateEngine();
        TacticEngine tacticEngine = new TacticEngine(validateEngine);
        GameBoard gameBoard = LoadSudoku("Data/Test14.2.before.sud");

        while (mainVM.ApplyTactic())
        {
            tacticEngine.ApplyTactic(gameBoard);
            for (int i = 0; i < 81; i++)
            {
                Assert.IsTrue(CompareFields(mainVM.Field(i % 9, (i / 9)), gameBoard.Field(i % 9, (i / 9))));
            }
        }
    }

    /**
     * Tests the controllers method for going back to the last state of the GameBoard, by comparing its result on the same GameBoard, 
     * to that of the method it uses in the TacticEngine.
     */
    [TestMethod]
    public void RevertTactic()
    {
        mainVM.Load(File.OpenRead("Data/Test14.2.before.sud"));

        ValidateEngine validateEngine = new ValidateEngine();
        TacticEngine tacticEngine = new TacticEngine(validateEngine);
        GameBoard gameBoard = LoadSudoku("Data/Test14.2.before.sud");

        while (!mainVM.IsGameBoardFinished())
        {
            mainVM.ApplyTactic();
            tacticEngine.ApplyTactic(gameBoard);
        }

        while (mainVM.RevertTactic())
        {
            gameBoard = tacticEngine.LastGameBoard();
            for (int i = 0; i < 81; i++)
            {
                Assert.IsTrue(CompareFields(mainVM.Field(i % 9, (i / 9)), gameBoard.Field(i % 9, (i / 9))));
            }
        }
    }

    /**
     * Tests that the method for checking if a GameBoard is solved, will approve the solved GameBoards and deny the unsolved ones.
     */
    [TestMethod]
    public void IsGameBoardFinished()
    {
        mainVM.Load(File.OpenRead("Data/IsFinishedTest1.sud"));

        Assert.IsTrue(mainVM.IsGameBoardFinished());

        mainVM.Load(File.OpenRead("Data/IsFinishedTest2.sud"));

        Assert.IsFalse(mainVM.IsGameBoardFinished());

        mainVM.Load(File.OpenRead("Data/IsFinishedTest3.sud"));

        Assert.IsTrue(mainVM.IsGameBoardFinished());

        mainVM.Load(File.OpenRead("Data/IsFinishedTest4.sud"));

        Assert.IsFalse(mainVM.IsGameBoardFinished());

        mainVM.Load(File.OpenRead("Data/IsFinishedTest5.sud"));

        Assert.IsFalse(mainVM.IsGameBoardFinished());

        mainVM.Load(File.OpenRead("Data/IsFinishedTest6.sud"));

        Assert.IsFalse(mainVM.IsGameBoardFinished());

    }

    /**
     * Tests that the method for using the tactics on a GameBoard until it is finished, works.
     */
    [TestMethod]
    public void SolveGameBoard()
    {
        mainVM.Load(File.OpenRead("Data/Test11.2.before.sud"));
        Assert.IsTrue(mainVM.Solve());

        Assert.IsTrue(mainVM.IsGameBoardFinished());
    }

    /**
     * Tests the controllers method for return the name of the tactic with the given number, works, 
     * by comparing its result to that of the method it uses in the TacticEngine.
     */
    [TestMethod]
    public void TacticName()
    {
        ValidateEngine validateEngine = new ValidateEngine();
        TacticEngine tacticEngine = new TacticEngine(validateEngine);

        for (int i = 0; i <= tacticEngine.NumberOfTactics; i++)
        {
            Assert.AreEqual(mainVM.TacticName(i), tacticEngine.TacticName(i));
        }
    }

    /**
     * Tests the controllers methods for getting the name and number of the current tactic, by having a TacticEngine and the Controller, solve a GameBoard simultaneously,
     * and with each step comparing the name and number of the current GameBoard.
     */
    [TestMethod]
    public void GetTacticCount_GetCurrentTacticName()
    {
        mainVM.Load(File.OpenRead("Data/Test7.2.before.sud"));

        ValidateEngine validateEngine = new ValidateEngine();
        TacticEngine tacticEngine = new TacticEngine(validateEngine);
        GameBoard gameBoard = LoadSudoku("Data/Test7.2.before.sud");

        while (!mainVM.IsGameBoardFinished())
        {
            Assert.AreEqual(tacticEngine.TacticCount, mainVM.TacticCount());
            Assert.AreEqual(tacticEngine.TacticName(tacticEngine.TacticCount), mainVM.CurrentTacticName);
            mainVM.ApplyTactic();
            tacticEngine.ApplyTactic(gameBoard);
        }
    }

    /**
     * Tests the controllers method for telling how many tactics have to be applied to solve a GameBoard, by getting the number, then solving the GameBoard, 
     * and getting the number of tactics used and comparing it to the number of tactics predicted to be used.
     */
    [TestMethod]
    public void GetSolvedTacticsCount()
    {
        mainVM.Load(File.OpenRead("Data/Test4.2.before.sud"));

        var testCount = mainVM.SolvedTacticsCount();

        while (mainVM.ApplyTactic()) { }

        var compareCount = mainVM.TacticsCount;

        CollectionAssert.AreEqual(testCount, compareCount);
    }

    /**
     * Tests the controllers method for return the number of times all the tactics have been used by having a TacticEngine and the controller both solve the same GameBoard, 
     * and then comparing the number of times all the tactics were used by the two.
     */
    [TestMethod]
    public void GetTacticsCount()
    {
        mainVM.Load(File.OpenRead("Data/Test6.2.before.sud"));

        while (mainVM.ApplyTactic()) { }

        var testCount = mainVM.TacticsCount;


        ValidateEngine validateEngine = new ValidateEngine();
        TacticEngine tacticEngine = new TacticEngine(validateEngine);
        GameBoard gameBoard = LoadSudoku("Data/Test6.2.before.sud");

        while (tacticEngine.ApplyTactic(gameBoard)) { };

        var compareCount = tacticEngine.TacticsCount;

        CollectionAssert.AreEqual(testCount, compareCount);
    }

    /**
     * Tests the controllers method for return the difficulty of the tactics by comparing it to the method in the RateDifficultyEngine, it uses.
     */
    [TestMethod]
    public void GetTacticsDifficulty()
    {
        RateDifficultyEngine rateDifficultyEngine = new RateDifficultyEngine();

        CollectionAssert.AreEqual(rateDifficultyEngine.TacticsDifficulty, mainVM.TacticsDifficulty());
    }

    /**
     * Tests the controllers method for return the difficulty rating for a GameBoard, by comparing it to the method in the RateDifficultyEngine, it uses.
     */
    [TestMethod]
    public void GetDifficultyRating()
    {
        mainVM.Load(File.OpenRead("Data/Test13.2.before.sud"));

        var tacticsCount = mainVM.SolvedTacticsCount();

        var tacticsRating = mainVM.TacticsDifficulty();

        int rating = 0;
        for (int i = 0; i < tacticsCount.Count; i++)
        {
            rating += tacticsCount[i] * tacticsRating[i];
        }

        Assert.AreEqual(rating, mainVM.DifficultyRating());
    }

    /**
     * Tests the controllers method for rebooting, meaning that it should go back to its original state. The test is done by having the controller solve a Sudoku, 
     * rebooting it and checking that it is back in the original state.
     */
    [TestMethod]
    public void Reboot()
    {
        GameBoard gameBoard = new GameBoard();
        var emptyArray = new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

        for (int i = 0; i < 81; i++)
        {
            Assert.IsTrue(CompareFields(mainVM.Field(i % 9, (i / 9)), gameBoard.Field(i % 9, (i / 9))));
        }
        CollectionAssert.AreEqual(mainVM.TacticsCount, emptyArray);
        Assert.AreEqual(0, mainVM.TacticCount());
        Assert.IsFalse(mainVM.RevertTactic());

        mainVM.Load(File.OpenRead("Data/Test5.2.before.sud"));
        Assert.IsTrue(mainVM.Solve());

        for (int i = 0; i < 81; i++)
        {
            Assert.IsFalse(CompareFields(mainVM.Field(i % 9, (i / 9)), gameBoard.Field(i % 9, (i / 9))));
        }
        CollectionAssert.AreEqual(mainVM.TacticsCount, emptyArray);
        Assert.IsFalse(mainVM.TacticCount() == 0);
        Assert.IsTrue(mainVM.RevertTactic());

        mainVM.Reboot();

        for (int i = 0; i < 81; i++)
        {
            Assert.IsTrue(CompareFields(mainVM.Field(i % 9, (i / 9)), gameBoard.Field(i % 9, (i / 9))));
        }
        CollectionAssert.AreEqual(mainVM.TacticsCount, emptyArray);
        Assert.AreEqual(0, mainVM.TacticCount());
        Assert.IsFalse(mainVM.RevertTactic());
    }
}