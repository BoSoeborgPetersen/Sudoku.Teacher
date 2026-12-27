using Sudoku.Teacher.ViewModel;
using Sudoku.Teacher.ViewModel.Messages;

namespace Sudoku.Teacher.Test;

/**
* Test of the Controller class.
*/
[TestClass]
public class MainViewModelTest : TestMethods
{
    //Variable for holding the RateDifficultyEngine to be tested.
    private MainVM mainVM = new();

    /**
     * Tests that the controllers load method works by creating a GameBoard, filling it, and then having the load method load the same GameBoard from file and comparing them.
     */
    [TestMethod]
    public void Load()
    {
        GameBoard gameBoard = new();

        int[,] data = new[,] { { 0, 1, 4 }, { 0, 2, 8 }, { 0, 5, 7 }, { 0, 6, 3 }, { 0, 7, 2 }, { 1, 0, 7 }, { 1, 1, 3 }, { 1, 4, 2 }, { 1, 6, 6 }, { 1, 8, 8 }, { 2, 2, 2 }, { 2, 4, 3 }, { 2, 6, 7 }, { 3, 3, 5 }, { 3, 4, 4 }, { 4, 3, 2 }, { 4, 5, 3 }, { 5, 4, 1 }, { 5, 5, 6 }, { 6, 2, 3 }, { 6, 6, 9 }, { 6, 7, 8 }, { 7, 0, 8 }, { 7, 1, 9 }, { 7, 2, 4 }, { 7, 3, 3 }, { 7, 4, 6 }, { 7, 5, 2 }, { 7, 6, 5 }, { 7, 7, 7 }, { 7, 8, 1 }, { 8, 1, 5 }, { 8, 2, 7 }, { 8, 3, 9 }, { 8, 4, 8 }, { 8, 6, 2 }, { 8, 7, 3 } };

        for (int i = 0; i < data.GetLength(0); i++)
            gameBoard.Rows[data[i, 0]].Fields[data[i, 1]].SetSolved(data[i, 2]);

        Load("Data/LoadTest1.sud");

        for (int y = 0; y < 9; y++)
            for (int x = 0; x < 9; x++)
                FieldsAreEqual(mainVM.Field(x, y), gameBoard.Field(x, y));
    }

    /**
     * Tests that the controllers save method works by creating a GameBoard, filling it, sending it to the controller, having the controller save to file,
     * then creating a new instance of the controller class, having it load the file, and comparing the GameBoard in the file to the original GameBoard.
     */
    [TestMethod]
    public void Save()
    {
        GameBoard gameBoard = new();

        int[,] data = new[,] { { 0, 1, 4 }, { 0, 2, 8 }, { 0, 5, 7 }, { 0, 6, 3 }, { 0, 7, 2 }, { 1, 0, 7 }, { 1, 1, 3 }, { 1, 4, 2 }, { 1, 6, 6 }, { 1, 8, 8 }, { 2, 2, 2 }, { 2, 4, 3 }, { 2, 6, 7 }, { 3, 3, 5 }, { 3, 4, 4 }, { 4, 3, 2 }, { 4, 5, 3 }, { 5, 4, 1 }, { 5, 5, 6 }, { 6, 2, 3 }, { 6, 6, 9 }, { 6, 7, 8 }, { 7, 0, 8 }, { 7, 1, 9 }, { 7, 2, 4 }, { 7, 3, 3 }, { 7, 4, 6 }, { 7, 5, 2 }, { 7, 6, 5 }, { 7, 7, 7 }, { 7, 8, 1 }, { 8, 1, 5 }, { 8, 2, 7 }, { 8, 3, 9 }, { 8, 4, 8 }, { 8, 6, 2 }, { 8, 7, 3 } };

        for (int i = 0; i < data.GetLength(0); i++)
            gameBoard.Rows[data[i, 0]].Fields[data[i, 1]].SetSolved(data[i, 2]);

        mainVM.Reset();
        foreach (Field field in gameBoard.Fields)
            Assert.IsTrue(mainVM.RequestChange(field));

        using (Stream stream = File.OpenWrite("Data/temp.sud")) mainVM.SaveStream(stream);

        mainVM = new MainVM();
        Load("Data/temp.sud");

        for (int y = 0; y < 9; y++)
            for (int x = 0; x < 9; x++)
                FieldsAreEqual(mainVM.Field(x, y), gameBoard.Field(x, y));
    }

    /**
	 * Tests that the controllers method for checking if a GameBoard complies with the Sudoku rules, will approve the unsolved GameBoard which is valid,
	 * if it will deny the unsolved GameBoard that is not Valid, if it will approve the solved GameBoard that is valid and if it will deny,
	 * the solved GameBoard that is not valid.
	 */
    [TestMethod]
    public void ValidateSudoku1()
    {
        Load("Data/ValidateFinishedTest1.sud");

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
        Load("Data/ValidateFinishedTest2.sud");

        Assert.IsFalse(mainVM.ValidateSudoku());
    }

    /**
	 * Tests that the controllers method for checking if a GameBoard complies with the Sudoku rules, will approve the unsolved GameBoard which is valid,
	 * if it will deny the unsolved GameBoard that is not Valid, if it will approve the solved GameBoard that is valid and if it will deny,
	 * the solved GameBoard that is not valid.
	 */
    [TestMethod]
    public void ValidateSudoku3()
    {
        Load("Data/ValidateFinishedTest3.sud");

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
        Load("Data/ValidateFinishedTest4.sud");

        Assert.IsFalse(mainVM.ValidateSudoku());
    }

    /**
     * Tests that the controllers methods for receiving and giving fields works by creating a GameBoard, filling it, sending it to the controller,
     * getting it from the controller and comparing it to the original GameBoard.
     */
    [TestMethod]
    public void Field_RequestChange()
    {
        GameBoard gameBoard = new();

        int[,] data = new[,] { { 0, 1, 4 }, { 0, 2, 8 }, { 0, 5, 7 }, { 0, 6, 3 }, { 0, 7, 2 }, { 1, 0, 7 }, { 1, 1, 3 }, { 1, 4, 2 }, { 1, 6, 6 }, { 1, 8, 8 }, { 2, 2, 2 }, { 2, 4, 3 }, { 2, 6, 7 }, { 3, 3, 5 }, { 3, 4, 4 }, { 4, 3, 2 }, { 4, 5, 3 }, { 5, 4, 1 }, { 5, 5, 6 }, { 6, 2, 3 }, { 6, 6, 9 }, { 6, 7, 8 }, { 7, 0, 8 }, { 7, 1, 9 }, { 7, 2, 4 }, { 7, 3, 3 }, { 7, 4, 6 }, { 7, 5, 2 }, { 7, 6, 5 }, { 7, 7, 7 }, { 7, 8, 1 }, { 8, 1, 5 }, { 8, 2, 7 }, { 8, 3, 9 }, { 8, 4, 8 }, { 8, 6, 2 }, { 8, 7, 3 } };

        for (int i = 0; i < data.GetLength(0); i++)
            gameBoard.Rows[data[i, 0]].Fields[data[i, 1]].SetSolved(data[i, 2]);

        mainVM.Reset();
        foreach (Field field in gameBoard.Fields)
            Assert.IsTrue(mainVM.RequestChange(field));

        for (int y = 0; y < 9; y++)
            for (int x = 0; x < 9; x++)
                FieldsAreEqual(mainVM.Field(x, y), gameBoard.Field(x, y));
    }

    /**
	 * Tests the controllers method for applying the lowest available tactic to the GameBoard, by comparing its result on the same GameBoard,
	 * to that of the method it uses in the TacticEngine.
	 */
    [TestMethod]
    public void ApplyTactic()
    {
        Load("Data/Test14.2.before.sud");

        ValidateEngine validateEngine = new();
        TacticEngine tacticEngine = new(validateEngine);
        GameBoard gameBoard = LoadSudoku("Data/Test14.2.before.sud");

        while (mainVM.ApplyTactic())
        {
            tacticEngine.ApplyTactic(gameBoard);
            for (int y = 0; y < 9; y++)
                for (int x = 0; x < 9; x++)
                    FieldsAreEqual(mainVM.Field(x, y), gameBoard.Field(x, y));
        }
    }

    /**
     * Tests the controllers method for going back to the last state of the GameBoard, by comparing its result on the same GameBoard,
     * to that of the method it uses in the TacticEngine.
     */
    [TestMethod]
    public void RevertTactic()
    {
        Load("Data/Test14.2.before.sud");

        ValidateEngine validateEngine = new();
        TacticEngine tacticEngine = new(validateEngine);
        GameBoard gameBoard = LoadSudoku("Data/Test14.2.before.sud");

        while (!mainVM.IsGameBoardFinished())
        {
            mainVM.ApplyTactic();
            tacticEngine.ApplyTactic(gameBoard);
        }

        while (mainVM.RevertTactic())
        {
            GameBoard? lastGameBoard = tacticEngine.LastGameBoard();
            Assert.IsNotNull(lastGameBoard);
            for (int y = 0; y < 9; y++)
                for (int x = 0; x < 9; x++)
                    FieldsAreEqual(mainVM.Field(x, y), lastGameBoard.Field(x, y));
        }
    }

    /**
     * Tests that the method for checking if a GameBoard is solved, will approve the solved GameBoards and deny the unsolved ones.
     */
    [TestMethod]
    public void IsGameBoardFinished()
    {
        Load("Data/IsFinishedTest1.sud");

        Assert.IsTrue(mainVM.IsGameBoardFinished());

        Load("Data/IsFinishedTest2.sud");

        Assert.IsFalse(mainVM.IsGameBoardFinished());

        Load("Data/IsFinishedTest3.sud");

        Assert.IsTrue(mainVM.IsGameBoardFinished());

        Load("Data/IsFinishedTest4.sud");

        Assert.IsFalse(mainVM.IsGameBoardFinished());

        Load("Data/IsFinishedTest5.sud");

        Assert.IsFalse(mainVM.IsGameBoardFinished());

        Load("Data/IsFinishedTest6.sud");

        Assert.IsFalse(mainVM.IsGameBoardFinished());
    }

    /**
     * Tests that the method for using the tactics on a GameBoard until it is finished, works.
     */
    [TestMethod]
    public void SolveGameBoard()
    {
        Load("Data/Test11.2.before.sud");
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
        ValidateEngine validateEngine = new();
        TacticEngine tacticEngine = new(validateEngine);

        for (int i = 0; i <= tacticEngine.NumberOfTactics; i++)
            Assert.AreEqual(mainVM.TacticName(i), tacticEngine.TacticName(i));
    }

    /**
     * Tests the controllers methods for getting the name and number of the current tactic, by having a TacticEngine and the Controller, solve a GameBoard simultaneously,
     * and with each step comparing the name and number of the current GameBoard.
     */
    [TestMethod]
    public void GetTacticCount_GetCurrentTacticName()
    {
        Load("Data/Test7.2.before.sud");

        ValidateEngine validateEngine = new();
        TacticEngine tacticEngine = new(validateEngine);
        GameBoard gameBoard = LoadSudoku("Data/Test7.2.before.sud");

        while (!mainVM.IsGameBoardFinished())
        {
            Assert.AreEqual(tacticEngine.LastTacticNumber, mainVM.TacticCount);
            Assert.AreEqual(tacticEngine.CurrentTacticName, mainVM.CurrentTacticName);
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
        Load("Data/Test4.2.before.sud");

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
        Load("Data/Test6.2.before.sud");

        while (mainVM.ApplyTactic()) { }

        var testCount = mainVM.TacticsCount;

        ValidateEngine validateEngine = new();
        TacticEngine tacticEngine = new(validateEngine);
        GameBoard gameBoard = LoadSudoku("Data/Test6.2.before.sud");

        while (tacticEngine.ApplyTactic(gameBoard)) ;

        var compareCount = tacticEngine.TacticsCount;

        CollectionAssert.AreEqual(testCount, compareCount);
    }

    /**
     * Tests the controllers method for return the difficulty of the tactics by comparing it to the method in the RateDifficultyEngine, it uses.
     */
    [TestMethod]
    public void GetTacticsDifficulty()
    {
        RateDifficultyEngine rateDifficultyEngine = new();

        CollectionAssert.AreEqual(rateDifficultyEngine.TacticsDifficulty, mainVM.TacticsDifficulty());
    }

    /**
     * Tests the controllers method for return the difficulty rating for a GameBoard, by comparing it to the method in the RateDifficultyEngine, it uses.
     */
    [TestMethod]
    public void GetDifficultyRating()
    {
        Load("Data/Test13.2.before.sud");

        var tacticsCount = mainVM.SolvedTacticsCount();

        var tacticsRating = mainVM.TacticsDifficulty();

        int rating = Enumerable.Range(0, tacticsCount.Count).Sum(i => tacticsCount[i] * tacticsRating[i]);

        Assert.AreEqual(rating, mainVM.DifficultyRating());
    }

    /**
     * Tests the controllers method for rebooting, meaning that it should go back to its original state. The test is done by having the controller solve a Sudoku,
     * rebooting it and checking that it is back in the original state.
     */
    [TestMethod]
    public void Reboot()
    {
        GameBoard gameBoard = new();
        var emptyArray = Enumerable.Repeat(0, 19).ToArray();

        mainVM.Reset();
        for (int y = 0; y < 9; y++)
            for (int x = 0; x < 9; x++)
                FieldsAreEqual(mainVM.Field(x, y), gameBoard.Field(x, y));
        CollectionAssert.AreEqual(mainVM.TacticsCount, emptyArray);
        Assert.AreEqual(0, mainVM.TacticCount);
        Assert.IsFalse(mainVM.RevertTactic());

        Load("Data/Test5.2.before.sud");
        Assert.IsTrue(mainVM.Solve());

        for (int y = 0; y < 9; y++)
            for (int x = 0; x < 9; x++)
                FieldsAreNotEqual(mainVM.Field(x, y), gameBoard.Field(x, y));
        CollectionAssert.AreNotEqual(mainVM.TacticsCount, emptyArray);
        Assert.IsFalse(mainVM.TacticCount == 0);
        Assert.IsTrue(mainVM.RevertTactic());

        mainVM.Reset();

        for (int y = 0; y < 9; y++)
            for (int x = 0; x < 9; x++)
                FieldsAreEqual(mainVM.Field(x, y), gameBoard.Field(x, y));
        CollectionAssert.AreEqual(mainVM.TacticsCount, emptyArray);
        Assert.AreEqual(0, mainVM.TacticCount);
        Assert.IsFalse(mainVM.RevertTactic());
    }

    /**
     * Tests that saving to a file removes the old content of the file, also when the old content is longer than the new.
     */
    [TestMethod]
    public void Save_ReplacesTheOldContent()
    {
        using MemoryStream stream = new();
        stream.Write(new byte[100000]);
        stream.Position = 0;

        mainVM.SaveStream(stream);

        stream.Position = 0;
        mainVM.LoadStream(stream);
        Assert.IsTrue(mainVM.Solve());
    }

    /**
     * Tests that the current Sudoku is kept, when a file without a valid Sudoku is loaded.
     */
    [TestMethod]
    [DataRow("")]
    [DataRow("not a sudoku")]
    [DataRow("null")]
    [DataRow("[]")]
    [DataRow("[null]")]
    public void Load_InvalidFileKeepsTheSudoku(string content)
    {
        GameBoard gameBoard = mainVM.GameBoardVM.GameBoard;

        using MemoryStream stream = new(System.Text.Encoding.UTF8.GetBytes(content));
        try
        {
            mainVM.LoadStream(stream);
            Assert.Fail("The file should not be accepted.");
        }
        catch (Exception e) when (e is JsonException or InvalidDataException) { }

        Assert.AreSame(gameBoard, mainVM.GameBoardVM.GameBoard);
    }

    /**
     * Tests that the user is told about a file that can not be opened, instead of throwing an exception, and that the current Sudoku is kept.
     */
    [TestMethod]
    [DataRow("not a sudoku")]
    [DataRow("[]")]
    [DataRow(null)]
    public void LoadFile_Error(string? content)
    {
        string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        if (content is not null) File.WriteAllText(path, content);
        GameBoard gameBoard = mainVM.GameBoardVM.GameBoard;

        mainVM.LoadFile(path);

        File.Delete(path);
        Assert.AreSame(gameBoard, mainVM.GameBoardVM.GameBoard);
        Assert.AreEqual("The file could not be opened", mainVM.Message.Title);
    }

    /**
     * Tests that a Sudoku can be saved to a file and opened again, and that the user is told if it can not be saved.
     */
    [TestMethod]
    public void SaveFile()
    {
        string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        GameBoard gameBoard = mainVM.GameBoardVM.GameBoard;

        mainVM.SaveFile(path);
        mainVM.Reset();
        mainVM.LoadFile(path);
        File.Delete(path);

        GameBoardsAreEqual(gameBoard, mainVM.GameBoardVM.GameBoard);

        mainVM.SaveFile(Path.Combine(path, "missing folder", "file.sud"));
        Assert.AreEqual("The file could not be saved", mainVM.Message.Title);
    }

    /**
     * Tests that a file with 81 fields is not accepted, when a field is missing and another is there twice, or has an illegal number.
     */
    [TestMethod]
    [DataRow(0, 0, 5)]
    [DataRow(1, 0, 10)]
    [DataRow(9, 0, 5)]
    public void Load_InvalidField(int x, int y, int final)
    {
        List<Field> fields = new GameBoard().Fields;
        fields[1] = new Field(null, x, y) { Final = final };

        using MemoryStream stream = new(JsonSerializer.SerializeToUtf8Bytes(fields));
        try
        {
            mainVM.LoadStream(stream);
            Assert.Fail("The file should not be accepted.");
        }
        catch (InvalidDataException) { }
    }

    /**
     * Tests that a Sudoku entered by the user replaces the current, and that nothing is left from solving the old one.
     */
    [TestMethod]
    public void SaveNew()
    {
        Assert.IsTrue(mainVM.Solve());

        mainVM.TypeNew();
        Assert.IsTrue(mainVM.ShowEnterNewGameBoard);
        mainVM.NewGameBoard.Fields[0].Final = "5";
        mainVM.SaveNew();

        Assert.IsFalse(mainVM.ShowEnterNewGameBoard);
        Assert.AreEqual(5, mainVM.Field(0, 0).Final);
        Assert.AreEqual(80, mainVM.GameBoardVM.GameBoard.UnsolvedFields.Count());
        Assert.AreEqual(0, mainVM.TacticCount);
        Assert.IsTrue(mainVM.CanApplyTactic);
        Assert.IsFalse(mainVM.CanRevertTactic);
        Assert.IsFalse(mainVM.NewGameBoard.GameBoard.Field(0, 0).Solved);
    }

    /**
     * Tests that a new Sudoku can be made with a chosen difficulty, and that it replaces the current.
     */
    [TestMethod]
    [DataRow(0, "Very easy")]
    [DataRow(3, "Newspaper hard")]
    public async Task Generate(int level, string title)
    {
        Assert.IsTrue(mainVM.Solve());
        GenerateVM generate = mainVM.GenerateVM;
        generate.Open();
        Assert.IsTrue(generate.Show);
        generate.Level = level;
        Assert.AreEqual(title, generate.LevelTitle);

        await generate.GenerateCommand.ExecuteAsync(null);

        Assert.IsFalse(generate.Show);
        Assert.AreEqual("New Sudoku", mainVM.Message.Title);
        Assert.StartsWith(title, mainVM.Message.Detail);
        Assert.HasCount(mainVM.SolvedCount, mainVM.GameBoardVM.Fields.Where(f => f.IsGiven));
        Assert.IsFalse(mainVM.CanRevertTactic);
        mainVM.Rate();
        Assert.AreEqual(title, mainVM.DifficultyVM.Level);
        Assert.IsTrue(mainVM.Solve());
    }

    /**
     * Tests that the current Sudoku is kept, if the dialog is closed before the new one is made.
     */
    [TestMethod]
    public async Task Generate_Canceled()
    {
        GameBoardVM gameBoard = mainVM.GameBoardVM;
        GenerateVM generate = mainVM.GenerateVM;
        generate.Open();
        generate.Level = GenerateVM.HardestLevel;

        Task task = generate.GenerateCommand.ExecuteAsync(null);
        generate.Close();
        await task;

        Assert.IsFalse(generate.Show);
        Assert.IsFalse(generate.GenerateCommand.IsRunning);
        Assert.AreSame(gameBoard, mainVM.GameBoardVM);
    }

    /**
     * Tests that every level has its own explanation.
     */
    [TestMethod]
    public void GenerateLevels()
    {
        GenerateVM generate = mainVM.GenerateVM;
        List<string> details = [];
        for (int level = 0; level <= GenerateVM.HardestLevel; level++)
        {
            generate.Level = level;
            details.Add(generate.Detail);
        }
        Assert.HasCount(RateDifficultyEngine.LevelCount, details.Distinct());
    }

    /**
     * Tests that the version is the one in the manifest, and that the licenses are distributed with the application.
     */
    [TestMethod]
    public void About()
    {
        Assert.MatchesRegex(@"^Version [1-9]\d*\.\d+\.\d+$", AboutVM.Version);
        Assert.AreNotEqual("Version 1.0.0", AboutVM.Version);
        Assert.Contains("MIT", File.ReadAllText(AboutVM.LicensesPath));
    }

    /**
     * Tests that a Sudoku that breaks the rules is not accepted, and that the user can correct it.
     */
    [TestMethod]
    public void SaveNew_Invalid()
    {
        GameBoard gameBoard = mainVM.GameBoardVM.GameBoard;

        mainVM.TypeNew();
        mainVM.NewGameBoard.Fields[0].Final = "5";
        mainVM.NewGameBoard.Fields[1].Final = "5";
        mainVM.SaveNew();

        Assert.IsTrue(mainVM.ShowEnterNewGameBoard);
        Assert.AreNotEqual("", mainVM.NewError);
        CollectionAssert.AreEqual(new[] { 0, 1 }, mainVM.NewGameBoard.Fields.Where(f => f.IsConflict).Select(f => f.X).ToArray());
        Assert.AreSame(gameBoard, mainVM.GameBoardVM.GameBoard);
    }

    /**
     * Tests that only the numbers from 1 to 9 can be entered in a field.
     */
    [TestMethod]
    [DataRow("7", 7)]
    [DataRow("0", 0)]
    [DataRow("10", 0)]
    [DataRow("-1", 0)]
    [DataRow("a", 0)]
    [DataRow("", 0)]
    public void EnterField(string text, int expected)
    {
        FieldVM field = mainVM.NewGameBoard.Fields[0];
        field.Final = text;

        Assert.AreEqual(expected, field.Field.Final);
        Assert.AreEqual(expected == 0 ? "" : text, field.Final);
    }

    /**
     * Tests that the user can solve a field by selecting a candidate, that it is denied if it is wrong, and that it can be reverted.
     */
    [TestMethod]
    public void SelectCandidate()
    {
        GameBoard solution = mainVM.GameBoardVM.GameBoard.Copy;
        TacticEngine tacticEngine = new(new ValidateEngine());
        while (tacticEngine.ApplyTactic(solution)) ;
        Assert.IsTrue(solution.Solved);

        Field field = mainVM.Field(1, 0);
        int right = solution.Field(1, 0).Final;

        mainVM.Receive(new CandidateSelected(field, right % 9 + 1));
        Assert.IsFalse(field.Solved);
        Assert.IsFalse(mainVM.CanRevertTactic);

        mainVM.Receive(new CandidateSelected(field, right));
        Assert.AreEqual(right, field.Final);
        Assert.IsTrue(mainVM.CanRevertTactic);

        Assert.IsTrue(mainVM.RevertTactic());
        Assert.IsFalse(mainVM.Field(1, 0).Solved);
        Assert.AreEqual(9, mainVM.Field(1, 0).Candidates.Count);
    }

    /**
     * Tests that a number typed in a field solves it, that everything else is ignored, and that a field that is already solved is not changed.
     */
    [TestMethod]
    [DoNotParallelize] // The messages are received by the view models of all the tests that are running.
    public void EnterNumber()
    {
        FieldVM field = mainVM.GameBoardVM.Fields[1];
        MessageVM welcome = mainVM.Message;
        foreach (char c in "0x \r") field.Enter(c);
        Assert.AreSame(welcome, mainVM.Message);

        field.Enter('9');
        Assert.AreEqual("2A cannot be 9", mainVM.Message.Title);
        Assert.IsEmpty(mainVM.History);
        Assert.IsTrue(field.Unsolved);

        field.Enter('8');
        Assert.AreEqual("2A is 8", mainVM.Message.Title);
        Assert.AreEqual("8", field.Final);

        field.Enter('9');
        Assert.HasCount(1, mainVM.History);
        Assert.AreEqual("8", field.Final);
    }

    /**
     * Tests that the fields are kept and tell that they have changed, because the one with the keyboard focus would lose it if they were replaced.
     */
    [TestMethod]
    [DoNotParallelize] // The messages are received by the view models of all the tests that are running.
    public void FieldsAreKept()
    {
        List<FieldVM> fields = mainVM.GameBoardVM.Fields;
        List<FieldVM> boxFields = [.. mainVM.GameBoardVM.Boxes.SelectMany(b => b.Fields)];
        CollectionAssert.AreEquivalent(fields, boxFields);
        int changes = 0;
        fields[1].PropertyChanged += (_, _) => changes++;

        fields[1].Enter('8');
        Assert.AreEqual(1, changes);
        Assert.AreEqual("2A: 8", fields[1].Description);

        Assert.IsTrue(mainVM.RevertTactic());
        Assert.AreEqual(2, changes);
        Assert.AreEqual("2A: 1, 2, 3, 4, 5, 6, 7, 8, 9", fields[1].Description);

        Assert.AreSame(fields, mainVM.GameBoardVM.Fields);
        CollectionAssert.AreEqual(boxFields, mainVM.GameBoardVM.Boxes.SelectMany(b => b.Fields).ToList());
    }

    /**
     * Tests that the enlarged field stays inside the GameBoard.
     */
    [TestMethod]
    [DataRow(0, 0, 100, 100)]
    [DataRow(4, 4, 60, 70)]
    [DataRow(8, 8, 20, 40)]
    public void ZoomField(int x, int y, double expectedX, double expectedY)
    {
        ZoomFieldVM zoomField = new();
        zoomField.FieldSelected(new FieldVM(mainVM.Field(x, y)), new(100, 100, 40, 30));

        Assert.IsTrue(zoomField.ShowCurrentField);
        Assert.AreEqual(expectedX, zoomField.CurrentFieldX);
        Assert.AreEqual(expectedY, zoomField.CurrentFieldY);
        Assert.AreEqual(120, zoomField.CurrentFieldWidth);
        Assert.AreEqual(90, zoomField.CurrentFieldHeight);
    }

    /**
     * Tests that the user is told if the Sudoku has no solution, exactly one or more than one.
     */
    [TestMethod]
    public void Validate()
    {
        Validate("The Sudoku is valid");

        mainVM.Reset();
        Validate("The Sudoku has several solutions");

        // The first field can only be 9, but it is already used in its column.
        for (int x = 1; x < 9; x++) mainVM.Field(x, 0).SetSolved(x);
        mainVM.Field(0, 1).SetSolved(9);
        Validate("The Sudoku has no solution");

        mainVM.Field(0, 0).SetSolved(8);
        Validate("The Sudoku breaks the rules");

        void Validate(string expected)
        {
            mainVM.Validate();
            Assert.AreEqual(expected, mainVM.Message.Title);
        }
    }

    /**
     * Tests that the difficulty is shown with the tactics it comes from, and that the Sudoku is not changed by it.
     */
    [TestMethod]
    public void Rate()
    {
        mainVM.Rate();
        DifficultyVM difficulty = mainVM.DifficultyVM;
        int rating = mainVM.DifficultyRating();

        Assert.IsTrue(difficulty.Show);
        Assert.AreEqual(rating * 6 / 100, difficulty.Percent);
        Assert.IsTrue(difficulty.HasRating);
        Assert.AreEqual(rating, difficulty.Tactics.Sum(t => t.Points));
        CollectionAssert.AreEqual(mainVM.SolvedTacticsCount().Where(c => c > 0).ToList(), difficulty.Tactics.Select(t => t.Count).ToList());
        Assert.AreEqual(100, difficulty.Tactics.Sum(t => t.Share), 0.001);
        Assert.AreEqual(0, mainVM.TacticCount);
        Assert.IsFalse(mainVM.CanRevertTactic);

        difficulty.Close();
        Assert.IsFalse(difficulty.Show);

        // It is also the difficulty from the start, when some of it is solved.
        Assert.IsTrue(mainVM.Solve());
        mainVM.Rate();
        Assert.AreEqual(rating, difficulty.Tactics.Sum(t => t.Points));
    }

    [TestMethod]
    [DataRow("Data/IsFinishedTest1.sud", "Already solved")]
    [DataRow("Data/ValidateFinishedTest2.sud", "Breaks the rules")]
    [DataRow("Data/Test20.1.before.sud", "Too hard to rate")]
    public void Rate_NoDifficulty(string path, string expected)
    {
        Load(path);
        mainVM.Rate();

        Assert.AreEqual(expected, mainVM.DifficultyVM.Level);
        Assert.IsFalse(mainVM.DifficultyVM.HasRating);
    }

    /**
     * Tests that a tactic is first found and then applied, that it is told about, and that the user can see what the button does next.
     */
    [TestMethod]
    [DoNotParallelize] // The messages are received by the view models of all the tests that are running.
    public void Messages()
    {
        Assert.AreEqual("Find next tactic", mainVM.ApplyText);
        mainVM.ApplyTactic();
        Assert.AreEqual("Cleanup applied", mainVM.Message.Title);
        Assert.IsEmpty(mainVM.History);

        mainVM.ApplyTactic();
        string found = mainVM.Message.Title;
        Assert.EndsWith(" found", found);
        Assert.AreEqual("Apply tactic", mainVM.ApplyText);
        Assert.AreEqual("Cleanup applied", mainVM.History[0].Title);
        TacticVM selected = mainVM.Tactics.Single(t => t.Selected);
        Assert.AreEqual(found, $"{selected.Name} found");
        Assert.IsFalse(selected.IsUsed);
        mainVM.ExplainTactic();
        Assert.AreEqual(selected.Name, mainVM.TacticDescriptionVM.TacticName);
        mainVM.TacticDescriptionVM.Close();

        mainVM.ApplyTactic();
        Assert.AreEqual("Find next tactic", mainVM.ApplyText);
        Assert.AreEqual(1, selected.Count);

        mainVM.RevertTactic();
        Assert.AreEqual($"{selected.Name} undone", mainVM.Message.Title);

        mainVM.ClearHistory();
        Assert.IsEmpty(mainVM.History);
    }

    /**
     * Tests that the user is told when the last field is solved, and that there is nothing more to apply.
     */
    [TestMethod]
    public void Solved()
    {
        while (mainVM.CanApplyTactic) Assert.IsTrue(mainVM.ApplyTactic());

        Assert.IsTrue(mainVM.IsGameBoardFinished());
        Assert.AreEqual("The Sudoku is solved", mainVM.Message.Title);
        Assert.AreEqual("81 of 81 fields solved", mainVM.ProgressText);
    }

    /**
     * Tests that the Sudoku can be started over, and that the numbers it had from the start are known.
     */
    [TestMethod]
    public void StartOver()
    {
        GameBoard start = mainVM.GameBoardVM.GameBoard.Copy;
        List<FieldVM> given = mainVM.GameBoardVM.Fields.FindAll(f => f.IsGiven);
        Assert.HasCount(mainVM.SolvedCount, given);

        Assert.IsTrue(mainVM.Solve());
        CollectionAssert.AreEqual(given, mainVM.GameBoardVM.Fields.FindAll(f => f.IsGiven));

        mainVM.StartOver();
        GameBoardsAreEqual(start, mainVM.GameBoardVM.GameBoard);
        CollectionAssert.AreEqual(given, mainVM.GameBoardVM.Fields.FindAll(f => f.IsGiven));
        Assert.IsTrue(mainVM.CanApplyTactic);
        Assert.IsFalse(mainVM.CanRevertTactic);
        Assert.IsTrue(mainVM.Tactics.TrueForAll(t => !t.IsUsed));
    }

    /**
     * Tests that the candidates tell the view when they are changed, and only then.
     */
    [TestMethod]
    public void Candidates()
    {
        int changes = 0;
        foreach (CandidateVM c in mainVM.GameBoardVM.Fields.SelectMany(f => f.Candidates)) c.PropertyChanged += (_, _) => changes++;

        int before = mainVM.GameBoardVM.GameBoard.Fields.Sum(f => f.CandidateCount);
        mainVM.ApplyTactic();
        Assert.AreEqual(before - mainVM.GameBoardVM.GameBoard.Fields.Sum(f => f.CandidateCount), changes);
        Assert.AreEqual("", mainVM.GameBoardVM.Fields[1].Candidates[3].Value);
        Assert.AreEqual("8", mainVM.GameBoardVM.Fields[1].Candidates[7].Value);
    }

    /**
     * Tests that all tactics have a description, and that both rules can be shown for the tactics with two.
     */
    [TestMethod]
    public void TacticDescriptions()
    {
        TacticDescriptionVM description = new();
        foreach (int number in Enumerable.Range(1, 19))
        {
            description.Open(number, "");
            string first = description.Description;
            Assert.Contains("In the example", first);
            Assert.AreEqual(number is 15 or 16, description.HasOtherRule);
            Assert.AreEqual(number is 15 or 16, description.Paragraphs.Exists(p => p.IsHeading), $"{number}");
            Assert.AreEqual(1, description.Paragraphs.Count(p => p.IsExample), $"{number}");
            if (!description.HasOtherRule) continue;

            Assert.Contains("Rule 1", first);
            Assert.AreEqual("Show rule 2", description.OtherRuleText);
            description.ShowOtherRule();
            Assert.Contains("Rule 2", description.Description);
            Assert.AreEqual("Show rule 1", description.OtherRuleText);
            description.ShowOtherRule();
            Assert.AreEqual(first, description.Description);

            // The next description starts with the first rule.
            description.ShowOtherRule();
        }
        description.Open(15, "");
        Assert.AreEqual(1, description.Rule);
    }

    /**
     * Tests that the examples in the descriptions are right: They have one solution, which is not removed, and each of them shows what the tactic is based on.
     */
    [TestMethod]
    public void TacticExamples()
    {
        foreach (var (number, rule) in Enumerable.Range(2, 18).Select(n => (n, 1)).Append((15, 2)).Append((16, 2)))
        {
            GameBoard example = TacticDescriptionVM.ReadExample(number, rule).GameBoard;
            Assert.AreEqual(1, new ValidateEngine().CountSolutions(example, max: 2), $"{number}");
            int[,] solution = new ConstraintGraphSearchEngine(example.Fields, maxSolutions: 1).Solution;

            foreach (Field field in example.Fields)
            {
                int solved = solution[field.X, field.Y];
                foreach (int candidate in field.Candidates)
                {
                    int role = field.Solved ? 0 : field.CandidateColor(candidate);
                    if (role == (int)Role.Removed) Assert.AreNotEqual(solved, candidate, $"{number}: {field.NumberX}{field.LetterY}");
                    if (role == (int)Role.Solution) Assert.AreEqual(solved, candidate, $"{number}: {field.NumberX}{field.LetterY}");
                }
            }
            Assert.IsTrue(example.Fields.Exists(f => f.CandidateColors.Exists(r => r is (int)Role.Removed or (int)Role.Solution)), $"{number}");
        }

        // The cleanup is shown for a single number.
        GameBoard cleanup = TacticDescriptionVM.ReadExample(1).GameBoard;
        Assert.AreEqual(2, cleanup.Field(4, 1).Final);
        Assert.HasCount(20, cleanup.Fields.Where(f => f.CandidateColor(2) == (int)Role.Removed));
    }

    private void Load(string path)
    {
        using Stream stream = File.OpenRead(path);
        mainVM.LoadStream(stream);
    }
}
