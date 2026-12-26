namespace Sudoku.Teacher.Test;

[TestClass]
public class TestMethods
{
    /**
	 * Test for loading GameBoard from file, by unserializing the GameBoard class.
	 * @param path, the path to the file to load.
	 * @return GameBoard, Returns the GameBoard, gotten from the file.
	 */
    protected GameBoard LoadSudoku(string path)
    {
        using Stream stream = File.OpenRead(path);
        var fields = JsonSerializer.Deserialize<List<Field>>(stream);
        Assert.IsNotNull(fields);

        var GameBoard = new GameBoard();
        fields.ForEach(f => GameBoard.Field(f.X, f.Y).Overwrite(f));
        return GameBoard;
    }

    // The tactics in the order they have to be tried. It is not taken from the engine, so the order there is tested too.
    private static readonly Func<GameBoard, Opportunity?>[] tactics =
    [
        CleanTactics.CleanUnits, NakedTactics.NakedSingles, HiddenTactics.HiddenSingles, NakedTactics.NakedPairs, HiddenTactics.HiddenPairs,
        NakedTactics.NakedTriples, HiddenTactics.HiddenTriples, NakedTactics.NakedQuads, HiddenTactics.HiddenQuads, ClaimTactics.LineClaimsBox,
        ClaimTactics.BoxClaimsLine, GridTactics.X_Wing, GridTactics.Sword_Fish, GridTactics.Jelly_Fish, ColoringTactics.SimpleColoring,
        ColoringTactics.MultiColoring, WingTactics.XY_Wing, WingTactics.XYZ_Wing, WingTactics.WXYZ_Wing
    ];

    /// <summary>
    /// Counts the number of times each tactic is used to solve the GameBoard.
    /// </summary>
    protected int[] CountSolution(GameBoard gameBoard)
    {
        List<int> trace = TraceSolution(gameBoard);
        return [.. Enumerable.Range(1, tactics.Length).Select(number => trace.Count(t => t == number))];
    }

    /// <summary>
    /// Finds the number of each tactic used to solve the GameBoard, in the order they are used, and ending with 20.
    /// </summary>
    protected List<int> TraceSolution(GameBoard gameBoard)
    {
        TacticEngine tacticEngine = new(new());
        GameBoard copy = gameBoard.Copy;
        List<int> trace = [];
        do trace.Add(Array.FindIndex(tactics, tactic => tacticEngine.Execute(tactic(copy)) is not null) + 1);
        while (trace[^1] != 0);
        trace[^1] = tactics.Length + 1;
        return trace;
    }

    /**
     * Tests if two fields have the same data, not including x and y positions.
     * @param f1, first field.
     * @param f2, second field.
     * @return bool, true if the test is passed.
     */
    protected void FieldsAreEqual(Field f1, Field f2)
    {
        Assert.AreEqual(f1.Solved, f2.Solved);
        Assert.AreEqual(f1.Final, f2.Final);
        Assert.AreEqual(f1.Color, f2.Color);
        CollectionAssert.AreEqual(f1.Candidates, f2.Candidates);
        CollectionAssert.AreEqual(f1.CandidateColors, f2.CandidateColors);
    }

    protected void FieldsAreNotEqual(Field f1, Field f2) =>
        Assert.IsFalse(CompareFields(f1, f2));

    protected bool CompareFields(Field f1, Field f2) =>
        f1.Solved == f2.Solved && f1.Final == f2.Final && f1.Color == f2.Color && f1.Candidates.SequenceEqual(f2.Candidates) && f1.CandidateColors.SequenceEqual(f2.CandidateColors);

    protected void GameBoardsAreEqual(GameBoard correctGameBoard, GameBoard gameBoard) =>
        gameBoard.Fields.ForEach(f => FieldsAreEqual(correctGameBoard.Field(f.X, f.Y), f));

    protected void GameBoardsAreNotEqual(GameBoard gameBoard, GameBoard correctGameBoard) =>
        Assert.IsFalse(gameBoard.Fields.All(f => CompareFields(f, correctGameBoard.Field(f.X, f.Y))));

    /**
      * Tests the method for returning the number of times each tactic is used to solve a GameBoard,
      * by comparing the results of the method to number of times gotten manually, by hand.
      */
    [TestMethod]
    public void SelftestCountSolution() =>
        CollectionAssert.AreEqual(new int[] { 36, 46, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0 },
            CountSolution(LoadSudoku("Data/Test18.2.before.sud")));

    /**
     * Tests the method for returning a list with the number for each tactic used to solve the GameBoard, in the order they are used,
     * by comparing the results of the method with the number of each tactic used in the order they are used, calculated manually.
     */
    [TestMethod]
    public void SelftestTraceSolution() =>
        CollectionAssert.AreEqual(new int[] { 1, 2, 1, 3, 3, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 3, 1, 2, 1, 3, 1, 3, 1, 3, 1, 3, 1, 3, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 2, 1, 2, 2, 1, 2, 1, 2, 2, 1, 2, 1, 2, 1, 2, 1, 2, 1, 2, 2, 1, 2, 1, 2, 2, 2, 2, 2, 2, 2, 20 },
            TraceSolution(LoadSudoku("Data/Test1.1.before.sud")));

    /**
     * Tests the method for loading a GameBoard from file, by comparing it to the GameBoard, entered manually.
     */
    [TestMethod]
    public void SelftestLoad1()
    {
        GameBoard gameBoard = LoadSudoku("Data/LoadTest1.sud");

        GameBoard gameBoard2 = new();

        var data = new[,] { { 0, 1, 4 }, { 0, 2, 8 }, { 0, 5, 7 }, { 0, 6, 3 }, { 0, 7, 2 }, { 1, 0, 7 }, { 1, 1, 3 }, { 1, 4, 2 }, { 1, 6, 6 }, { 1, 8, 8 }, { 2, 2, 2 }, { 2, 4, 3 }, { 2, 6, 7 }, { 3, 3, 5 }, { 3, 4, 4 }, { 4, 3, 2 }, { 4, 5, 3 }, { 5, 4, 1 }, { 5, 5, 6 }, { 6, 2, 3 }, { 6, 6, 9 }, { 6, 7, 8 }, { 7, 0, 8 }, { 7, 1, 9 }, { 7, 2, 4 }, { 7, 3, 3 }, { 7, 4, 6 }, { 7, 5, 2 }, { 7, 6, 5 }, { 7, 7, 7 }, { 7, 8, 1 }, { 8, 1, 5 }, { 8, 2, 7 }, { 8, 3, 9 }, { 8, 4, 8 }, { 8, 6, 2 }, { 8, 7, 3 } };

        for (int i = 0; i < data.GetLength(0); i++)
            gameBoard2.Rows[data[i, 0]].Fields[data[i, 1]].SetSolved(data[i, 2]);

        //Test Load Method.
        GameBoardsAreEqual(gameBoard, gameBoard2);
    }

    /**
     * Tests the method for loading a GameBoard from file, by comparing it to the GameBoard, entered manually.
     */
    [TestMethod]
    public void SelftestLoad2()
    {
        GameBoard gameBoard = LoadSudoku("Data/LoadTest2.sud");

        int[,] expected = new[,] {
            { 1, 4, 8, 6, 5, 7, 3, 2, 9 },
            { 7, 3, 5, 1, 2, 9, 6, 4, 8 },
            { 9, 6, 2, 8, 3, 4, 7, 1, 5 },
            { 3, 7, 6, 5, 4, 8, 1, 9, 2 },
            { 5, 8, 1, 2, 9, 3, 4, 6, 7 },
            { 4, 2, 9, 7, 1, 6, 8, 5, 3 },
            { 2, 1, 3, 4, 7, 5, 9, 8, 6 },
            { 8, 9, 4, 3, 6, 2, 5, 7, 1 },
            { 6, 5, 7, 9, 8, 1, 2, 3, 4 }
        };

        foreach (int y in Enumerable.Range(0, 9))
            foreach (int x in Enumerable.Range(0, 9))
                Assert.AreEqual(expected[y, x], gameBoard.Rows[y].Fields[x].Final);
    }

    [TestMethod]
    public void SelftestCompareFields()
    {
        var gameBoard = LoadSudoku("Data/CompareFieldsTest1.sud");
        var gameBoard2 = LoadSudoku("Data/CompareFieldsTest2.sud");

        bool[,] expected = new[,] {
            { true, true, true, true, true, false, true, true, false },
            { true, false, false, true, true, true, false, false, false },
            { true, false, false, false, false, true, false, true, true },
            { true, true, true, true, false, true, true, true, false },
            { true, true, true, true, true, true, false, false, false },
            { true, true, true, true, true, true, true, false, true },
            { true, true, false, true, false, false, false, false, false },
            { false, true, true, false, true, false, false, false, true },
            { true, true, true, true, true, false, true, true, false },
        };

        foreach (int y in Enumerable.Range(0, 9))
            foreach (int x in Enumerable.Range(0, 9))
                if (expected[y, x])
                    FieldsAreEqual(gameBoard.Field(x, y), gameBoard2.Field(x, y));
                else
                    FieldsAreNotEqual(gameBoard.Field(x, y), gameBoard2.Field(x, y));
    }

    /**
     * Tests the method for comparing the fields of two GameBoards, by comparing eighteen identical and eighteen different GameBoards.
     */
    [TestMethod]
    public void SelftestCompareGameBoards()
    {
        for (int i = 2; i <= 19; i++)
        {
            GameBoardsAreEqual(LoadSudoku("Data/Test" + i + ".1.before.sud"), LoadSudoku("Data/Test" + i + ".3.before.sud"));
            GameBoardsAreNotEqual(LoadSudoku("Data/Test" + i + ".1.before.sud"), LoadSudoku("Data/Test" + i + ".1.after.sud"));
        }
    }
}