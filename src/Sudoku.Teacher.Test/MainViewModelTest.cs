//using Sudoku.Teacher.ViewModel;

//namespace Sudoku.Teacher.Test;

///**
//* Test of the Controller class.
//*/
//public class MainViewModelTest : TestMethods
//{
//    //Variable for holding the RateDifficultyEngine to be tested.
//    private MainViewModel mainVM;

//    /**
//     * Creates a new instance of the Controller class and sets the variable to it, before each test is run.
//     */
//    [TestInitialize]
//    public void SetUp()
//    {
//        mainVM = new MainViewModel();
//    }

//    /**
//     * Sets the variable for holding the Controller to null, after each class, to make sure the same Controller is not used in two tests.
//     */
//    [TestCleanup]
//    public void TearDown()
//    {
//        mainVM = null;
//    }

//    /**
//     * Tests that the controllers load method works by creating a GameBoard, filling it, and then having the load method load the same GameBoard from file and comparing them.
//     */
//    [TestMethod]
//    public void Load()
//    {
//        //Fill twoGameBoard.
//        GameBoard oneGameBoard = new GameBoard();

//        oneGameBoard.Rows[0].Fields[1].SetSolved(4);
//        oneGameBoard.Rows[0].Fields[2].SetSolved(8);
//        oneGameBoard.Rows[0].Fields[5].SetSolved(7);
//        oneGameBoard.Rows[0].Fields[6].SetSolved(3);
//        oneGameBoard.Rows[0].Fields[7].SetSolved(2);

//        oneGameBoard.Rows[1].Fields[0].SetSolved(7);
//        oneGameBoard.Rows[1].Fields[1].SetSolved(3);
//        oneGameBoard.Rows[1].Fields[4].SetSolved(2);
//        oneGameBoard.Rows[1].Fields[6].SetSolved(6);
//        oneGameBoard.Rows[1].Fields[8].SetSolved(8);

//        oneGameBoard.Rows[2].Fields[2].SetSolved(2);
//        oneGameBoard.Rows[2].Fields[4].SetSolved(3);
//        oneGameBoard.Rows[2].Fields[6].SetSolved(7);


//        oneGameBoard.Rows[3].Fields[3].SetSolved(5);
//        oneGameBoard.Rows[3].Fields[4].SetSolved(4);

//        oneGameBoard.Rows[4].Fields[3].SetSolved(2);
//        oneGameBoard.Rows[4].Fields[5].SetSolved(3);

//        oneGameBoard.Rows[5].Fields[4].SetSolved(1);
//        oneGameBoard.Rows[5].Fields[5].SetSolved(6);


//        oneGameBoard.Rows[6].Fields[2].SetSolved(3);
//        oneGameBoard.Rows[6].Fields[6].SetSolved(9);
//        oneGameBoard.Rows[6].Fields[7].SetSolved(8);

//        oneGameBoard.Rows[7].Fields[0].SetSolved(8);
//        oneGameBoard.Rows[7].Fields[1].SetSolved(9);
//        oneGameBoard.Rows[7].Fields[2].SetSolved(4);
//        oneGameBoard.Rows[7].Fields[3].SetSolved(3);
//        oneGameBoard.Rows[7].Fields[4].SetSolved(6);
//        oneGameBoard.Rows[7].Fields[5].SetSolved(2);
//        oneGameBoard.Rows[7].Fields[6].SetSolved(5);
//        oneGameBoard.Rows[7].Fields[7].SetSolved(7);
//        oneGameBoard.Rows[7].Fields[8].SetSolved(1);

//        oneGameBoard.Rows[8].Fields[1].SetSolved(5);
//        oneGameBoard.Rows[8].Fields[2].SetSolved(7);
//        oneGameBoard.Rows[8].Fields[3].SetSolved(9);
//        oneGameBoard.Rows[8].Fields[4].SetSolved(8);
//        oneGameBoard.Rows[8].Fields[6].SetSolved(2);
//        oneGameBoard.Rows[8].Fields[7].SetSolved(3);

//        mainVM.Load("Data/LoadTest1.sud");

//        for (int i = 0; i < 81; i++)
//        {
//            Assert.IsTrue(CompareFields(mainVM.Field(i % 9, (int)Math.Floor(i / 9d)), oneGameBoard.Field(i % 9, (int)Math.Floor(i / 9d))));
//        }
//    }

//    /**
//     * Tests that the controllers save method works by creating a GameBoard, filling it, sending it to the controller, having the controller save to file, 
//     * then creating a new instance of the controller class, having it load the file, and comparing the GameBoard in the file to the original GameBoard.
//     */
//    [TestMethod]
//    public void Save()
//    {
//        //Fill twoGameBoard.
//        GameBoard oneGameBoard = new GameBoard();

//        oneGameBoard.Rows[0].Fields[1].SetSolved(4);
//        oneGameBoard.Rows[0].Fields[2].SetSolved(8);
//        oneGameBoard.Rows[0].Fields[5].SetSolved(7);
//        oneGameBoard.Rows[0].Fields[6].SetSolved(3);
//        oneGameBoard.Rows[0].Fields[7].SetSolved(2);

//        oneGameBoard.Rows[1].Fields[0].SetSolved(7);
//        oneGameBoard.Rows[1].Fields[1].SetSolved(3);
//        oneGameBoard.Rows[1].Fields[4].SetSolved(2);
//        oneGameBoard.Rows[1].Fields[6].SetSolved(6);
//        oneGameBoard.Rows[1].Fields[8].SetSolved(8);

//        oneGameBoard.Rows[2].Fields[2].SetSolved(2);
//        oneGameBoard.Rows[2].Fields[4].SetSolved(3);
//        oneGameBoard.Rows[2].Fields[6].SetSolved(7);


//        oneGameBoard.Rows[3].Fields[3].SetSolved(5);
//        oneGameBoard.Rows[3].Fields[4].SetSolved(4);

//        oneGameBoard.Rows[4].Fields[3].SetSolved(2);
//        oneGameBoard.Rows[4].Fields[5].SetSolved(3);

//        oneGameBoard.Rows[5].Fields[4].SetSolved(1);
//        oneGameBoard.Rows[5].Fields[5].SetSolved(6);


//        oneGameBoard.Rows[6].Fields[2].SetSolved(3);
//        oneGameBoard.Rows[6].Fields[6].SetSolved(9);
//        oneGameBoard.Rows[6].Fields[7].SetSolved(8);

//        oneGameBoard.Rows[7].Fields[0].SetSolved(8);
//        oneGameBoard.Rows[7].Fields[1].SetSolved(9);
//        oneGameBoard.Rows[7].Fields[2].SetSolved(4);
//        oneGameBoard.Rows[7].Fields[3].SetSolved(3);
//        oneGameBoard.Rows[7].Fields[4].SetSolved(6);
//        oneGameBoard.Rows[7].Fields[5].SetSolved(2);
//        oneGameBoard.Rows[7].Fields[6].SetSolved(5);
//        oneGameBoard.Rows[7].Fields[7].SetSolved(7);
//        oneGameBoard.Rows[7].Fields[8].SetSolved(1);

//        oneGameBoard.Rows[8].Fields[1].SetSolved(5);
//        oneGameBoard.Rows[8].Fields[2].SetSolved(7);
//        oneGameBoard.Rows[8].Fields[3].SetSolved(9);
//        oneGameBoard.Rows[8].Fields[4].SetSolved(8);
//        oneGameBoard.Rows[8].Fields[6].SetSolved(2);
//        oneGameBoard.Rows[8].Fields[7].SetSolved(3);

//        foreach (Field oneField in oneGameBoard.Fields)
//        {
//            mainVM.requestChange(oneField);
//        }

//        mainVM.Save("Data/temp.sud");


//        Controller oneController = new Controller();

//        oneController.LoadSudoku("Data/temp.sud");

//        for (int i = 0; i < 81; i++)
//        {
//            Assert.IsTrue(CompareFields(oneController.Field(i % 9, (int)Math.Floor(i / 9d)), oneGameBoard.Field(i % 9, (int)Math.Floor(i / 9d))));
//        }
//    }

//    /**
//	 * Tests that the controllers method for checking if a GameBoard complies with the Sudoku rules, will approve the unsolved GameBoard which is valid, 
//	 * if it will deny the unsolved GameBoard that is not Valid, if it will approve the solved GameBoard that is valid and if it will deny, 
//	 * the solved GameBoard that is not valid.
//	 */
//    [TestMethod]
//    public void validateSudoku()
//    {
//        //Fill oneGameBoard.
//        Controller oneController = new Controller();

//        oneController.LoadSudoku("Data/ValidateFinishedTest1.sud");

//        Assert.IsTrue(oneController.validateSudoku());

//        //Fill oneGameBoard.
//        Controller twoController = new Controller();

//        twoController.LoadSudoku("Data/ValidateFinishedTest2.sud");

//        Assert.IsFalse(twoController.validateSudoku());

//        //Fill oneGameBoard.
//        Controller threeController = new Controller();

//        threeController.LoadSudoku("Data/ValidateFinishedTest3.sud");

//        Assert.IsTrue(threeController.validateSudoku());

//        //Fill oneGameBoard.
//        Controller fourController = new Controller();

//        fourController.LoadSudoku("Data/ValidateFinishedTest4.sud");

//        Assert.IsFalse(fourController.validateSudoku());
//    }

//    /**
//     * Tests that the controllers methods for receiving and giving fields works by creating a GameBoard, filling it, sending it to the controller, 
//     * getting it from the controller and comparing it to the original GameBoard.
//     */
//    [TestMethod]
//    public void Field_requestChange()
//    {
//        //Fill twoGameBoard.
//        GameBoard oneGameBoard = new GameBoard();

//        oneGameBoard.Rows[0].Fields[1].SetSolved(4);
//        oneGameBoard.Rows[0].Fields[2].SetSolved(8);
//        oneGameBoard.Rows[0].Fields[5].SetSolved(7);
//        oneGameBoard.Rows[0].Fields[6].SetSolved(3);
//        oneGameBoard.Rows[0].Fields[7].SetSolved(2);

//        oneGameBoard.Rows[1].Fields[0].SetSolved(7);
//        oneGameBoard.Rows[1].Fields[1].SetSolved(3);
//        oneGameBoard.Rows[1].Fields[4].SetSolved(2);
//        oneGameBoard.Rows[1].Fields[6].SetSolved(6);
//        oneGameBoard.Rows[1].Fields[8].SetSolved(8);

//        oneGameBoard.Rows[2].Fields[2].SetSolved(2);
//        oneGameBoard.Rows[2].Fields[4].SetSolved(3);
//        oneGameBoard.Rows[2].Fields[6].SetSolved(7);


//        oneGameBoard.Rows[3].Fields[3].SetSolved(5);
//        oneGameBoard.Rows[3].Fields[4].SetSolved(4);

//        oneGameBoard.Rows[4].Fields[3].SetSolved(2);
//        oneGameBoard.Rows[4].Fields[5].SetSolved(3);

//        oneGameBoard.Rows[5].Fields[4].SetSolved(1);
//        oneGameBoard.Rows[5].Fields[5].SetSolved(6);


//        oneGameBoard.Rows[6].Fields[2].SetSolved(3);
//        oneGameBoard.Rows[6].Fields[6].SetSolved(9);
//        oneGameBoard.Rows[6].Fields[7].SetSolved(8);

//        oneGameBoard.Rows[7].Fields[0].SetSolved(8);
//        oneGameBoard.Rows[7].Fields[1].SetSolved(9);
//        oneGameBoard.Rows[7].Fields[2].SetSolved(4);
//        oneGameBoard.Rows[7].Fields[3].SetSolved(3);
//        oneGameBoard.Rows[7].Fields[4].SetSolved(6);
//        oneGameBoard.Rows[7].Fields[5].SetSolved(2);
//        oneGameBoard.Rows[7].Fields[6].SetSolved(5);
//        oneGameBoard.Rows[7].Fields[7].SetSolved(7);
//        oneGameBoard.Rows[7].Fields[8].SetSolved(1);

//        oneGameBoard.Rows[8].Fields[1].SetSolved(5);
//        oneGameBoard.Rows[8].Fields[2].SetSolved(7);
//        oneGameBoard.Rows[8].Fields[3].SetSolved(9);
//        oneGameBoard.Rows[8].Fields[4].SetSolved(8);
//        oneGameBoard.Rows[8].Fields[6].SetSolved(2);
//        oneGameBoard.Rows[8].Fields[7].SetSolved(3);

//        Controller oneController = new Controller();

//        for (Field oneField : oneGameBoard.Fields)
//        {
//            Assert.IsTrue(oneController.requestChange(oneField));
//        }

//        for (int i = 0; i < 81; i++)
//        {
//            Assert.IsTrue(CompareFields(oneController.Field(i % 9, (int)Math.Floor(i / 9d)), oneGameBoard.Field(i % 9, (int)Math.Floor(i / 9d))));
//        }
//    }

//    /**
//	 * Tests the controllers method for applying the lowest available tactic to the GameBoard, by comparing its result on the same GameBoard, 
//	 * to that of the method it uses in the TacticEngine.
//	 */
//    [TestMethod]
//    public void applyOneTactic()
//    {
//        mainVM.LoadSudoku("Data/Test14.2.before.sud");

//        ValidateEngine oneValidateEngine = new ValidateEngine();
//        TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);
//        GameBoard oneGameBoard = LoadSudoku("Data/Test14.2.before.sud");

//        while (mainVM.applyOneTactic())
//        {
//            oneTacticEngine.ApplyTactic(oneGameBoard);
//            for (int i = 0; i < 81; i++)
//            {
//                Assert.IsTrue(CompareFields(mainVM.Field(i % 9, (int)Math.Floor(i / 9d)), oneGameBoard.Field(i % 9, (int)Math.Floor(i / 9d))));
//            }
//        }
//    }

//    /**
//     * Tests the controllers method for going back to the last state of the GameBoard, by comparing its result on the same GameBoard, 
//     * to that of the method it uses in the TacticEngine.
//     */
//    [TestMethod]
//    public void revertOneTactic()
//    {
//        mainVM.LoadSudoku("Data/Test14.2.before.sud");

//        ValidateEngine oneValidateEngine = new ValidateEngine();
//        TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);
//        GameBoard oneGameBoard = LoadSudoku("Data/Test14.2.before.sud");

//        while (!mainVM.isGameBoardFinished())
//        {
//            mainVM.applyOneTactic();
//            oneTacticEngine.ApplyTactic(oneGameBoard);
//        }

//        while (mainVM.revertOneTactic())
//        {
//            oneGameBoard = oneTacticEngine.LastGameBoard();
//            for (int i = 0; i < 81; i++)
//            {
//                Assert.IsTrue(CompareFields(mainVM.Field(i % 9, (int)Math.Floor(i / 9d)), oneGameBoard.Field(i % 9, (int)Math.Floor(i / 9d))));
//            }
//        }
//    }

//    /**
//     * Tests that the method for checking if a GameBoard is solved, will approve the solved GameBoards and deny the unsolved ones.
//     */
//    [TestMethod]
//    public void isGameBoardFinished()
//    {
//        Controller oneController = new Controller();

//        //Fill oneGameBoard.
//        oneController.LoadSudoku("Data/IsFinishedTest1.sud");

//        Assert.IsTrue(oneController.isGameBoardFinished());

//        //Fill oneGameBoard.
//        oneController.LoadSudoku("Data/IsFinishedTest2.sud");

//        Assert.IsFalse(oneController.isGameBoardFinished());

//        //Fill oneGameBoard.
//        oneController.LoadSudoku("Data/IsFinishedTest3.sud");

//        Assert.IsTrue(oneController.isGameBoardFinished());

//        //Fill oneGameBoard.
//        oneController.LoadSudoku("Data/IsFinishedTest4.sud");

//        Assert.IsFalse(oneController.isGameBoardFinished());

//        //Fill oneGameBoard.
//        oneController.LoadSudoku("Data/IsFinishedTest5.sud");

//        Assert.IsFalse(oneController.isGameBoardFinished());

//        //Fill oneGameBoard.
//        oneController.LoadSudoku("Data/IsFinishedTest6.sud");

//        Assert.IsFalse(oneController.isGameBoardFinished());

//    }

//    /**
//     * Tests that the method for using the tactics on a GameBoard until it is finished, works.
//     */
//    [TestMethod]
//    public void solveGameBoard()
//    {
//        mainVM.LoadSudoku("Data/Test11.2.before.sud");
//        Assert.IsTrue(mainVM.solveGameBoard());

//        Assert.IsTrue(mainVM.isGameBoardFinished());
//    }

//    /**
//     * Tests the controllers method for return the name of the tactic with the given number, works, 
//     * by comparing its result to that of the method it uses in the TacticEngine.
//     */
//    [TestMethod]
//    public void TacticName()
//    {
//        ValidateEngine oneValidateEngine = new ValidateEngine();
//        TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);

//        for (int i = 0; i < oneTacticEngine.NumberOfTactics; i++)
//        {
//            Assert.IsTrue(oneTacticEngine.TacticName(i) == mainVM.TacticName(i));
//        }
//    }

//    /**
//     * Tests the controllers methods for getting the name and number of the current tactic, by having a TacticEngine and the Controller, solve a GameBoard simultaneously,
//     * and with each step comparing the name and number of the current GameBoard.
//     */
//    [TestMethod]
//    public void getTacticCount_getCurrentTacticName()
//    {
//        mainVM.LoadSudoku("Data/Test7.2.before.sud");

//        ValidateEngine oneValidateEngine = new ValidateEngine();
//        TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);
//        GameBoard oneGameBoard = LoadSudoku("Data/Test7.2.before.sud");

//        while (!mainVM.isGameBoardFinished())
//        {
//            Assert.IsTrue(mainVM.TacticCount == oneTacticEngine.TacticCount);
//            Assert.IsTrue(mainVM.getCurrentTacticName() == oneTacticEngine.TacticName(oneTacticEngine.TacticCount));
//            mainVM.applyOneTactic();
//            oneTacticEngine.ApplyTactic(oneGameBoard);
//        }
//    }

//    /**
//     * Tests the controllers method for telling how many tactics have to be applied to solve a GameBoard, by getting the number, then solving the GameBoard, 
//     * and getting the number of tactics used and comparing it to the number of tactics predicted to be used.
//     */
//    [TestMethod]
//    public void getSolvedTacticsCount()
//    {
//        mainVM.LoadSudoku("Data/Test4.2.before.sud");

//        var testCount = mainVM.getSolvedTacticsCount();

//        while (mainVM.applyOneTactic()) { }

//        var compareCount = mainVM.TacticsCount;

//        CollectionAssert.AreEqual(testCount, compareCount);
//    }

//    /**
//     * Tests the controllers method for return the number of times all the tactics have been used by having a TacticEngine and the controller both solve the same GameBoard, 
//     * and then comparing the number of times all the tactics were used by the two.
//     */
//    [TestMethod]
//    public void getTacticsCount()
//    {
//        mainVM.LoadSudoku("Data/Test6.2.before.sud");

//        while (mainVM.applyOneTactic()) { }

//        var testCount = mainVM.TacticsCount;


//        ValidateEngine oneValidateEngine = new ValidateEngine();
//        TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);
//        GameBoard oneGameBoard = LoadSudoku("Data/Test6.2.before.sud");

//        while (oneTacticEngine.ApplyTactic(oneGameBoard)) { };

//        var compareCount = oneTacticEngine.TacticsCount;


//        CollectionAssert.AreEqual(testCount, compareCount);
//    }

//    /**
//     * Tests the controllers method for return the difficulty of the tactics by comparing it to the method in the RateDifficultyEngine, it uses.
//     */
//    [TestMethod]
//    public void getTacticsDifficulty()
//    {
//        RateDifficultyEngine oneRateDifficultyEngine = new RateDifficultyEngine();

//        CollectionAssert.AreEqual(oneRateDifficultyEngine.getTacticsDifficulty(), mainVM.getTacticsDifficulty());
//    }

//    /**
//     * Tests the controllers method for return the difficulty rating for a GameBoard, by comparing it to the method in the RateDifficultyEngine, it uses.
//     */
//    [TestMethod]
//    public void getDifficultyRating()
//    {
//        mainVM.LoadSudoku("Data/Test13.2.before.sud");

//        var tacticsCount = mainVM.getSolvedTacticsCount();

//        var tacticsRating = mainVM.getTacticsDifficulty();

//        int rating = 0;
//        for (int i = 0; i < tacticsCount.length; i++)
//        {
//            rating += tacticsCount[i] * tacticsRating[i];
//        }

//        Assert.IsTrue(mainVM.getDifficultyRating() == rating);
//    }

//    /**
//     * Tests the controllers method for rebooting, meaning that it should go back to its original state. The test is done by having the controller solve a Sudoku, 
//     * rebooting it and checking that it is back in the original state.
//     */
//    [TestMethod]
//    public void reboot()
//    {
//        GameBoard oneGameBoard = new GameBoard();
//        var emptyArray = new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };

//        for (int i = 0; i < 81; i++)
//        {
//            Assert.IsTrue(CompareFields(mainVM.Field(i % 9, (int)Math.Floor(i / 9d)), oneGameBoard.Field(i % 9, (int)Math.Floor(i / 9d))));
//        }
//        CollectionAssert.AreEqual(mainVM.TacticsCount, emptyArray);
//        Assert.IsTrue(mainVM.TacticCount == 0);
//        Assert.IsFalse(mainVM.revertOneTactic());

//        mainVM.LoadSudoku("Data/Test5.2.before.sud");
//        Assert.IsTrue(mainVM.solveGameBoard());

//        for (int i = 0; i < 81; i++)
//        {
//            Assert.IsFalse(CompareFields(mainVM.Field(i % 9, (int)Math.Floor(i / 9d)), oneGameBoard.Field(i % 9, (int)Math.Floor(i / 9d))));
//        }
//        Assert.IsFalse(CompareArrays(mainVM.TacticsCount, emptyArray));
//        Assert.IsFalse(mainVM.TacticCount == 0);
//        Assert.IsTrue(mainVM.revertOneTactic());

//        mainVM.reboot();

//        for (int i = 0; i < 81; i++)
//        {
//            Assert.IsTrue(CompareFields(mainVM.Field(i % 9, (int)Math.Floor(i / 9d)), oneGameBoard.Field(i % 9, (int)Math.Floor(i / 9d))));
//        }
//        CollectionAssert.AreEqual(mainVM.TacticsCount, emptyArray);
//        Assert.IsTrue(mainVM.TacticCount == 0);
//        Assert.IsFalse(mainVM.revertOneTactic());
//    }
//}