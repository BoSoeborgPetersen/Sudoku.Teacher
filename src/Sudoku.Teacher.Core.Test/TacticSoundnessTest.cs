namespace Sudoku.Teacher.Test;

/**
 * Tests that the tactics never conclude anything wrong, and that the TacticEngine handles GameBoards that can not be solved.
 */
[TestClass]
public class TacticSoundnessTest : TestMethods
{
    private readonly TacticEngine tacticEngine = new(new ValidateEngine());

    public static IEnumerable<object[]> Sudokus => Directory.GetFiles("Data", "Test*.before.sud").Order().Select(path => new object[] { path });

    /**
     * Tests every tactic in every step of solving a Sudoku, by checking that the solution is never removed from the candidates.
     */
    [TestMethod]
    [DynamicData(nameof(Sudokus))]
    public void TacticsKeepTheSolution(string path)
    {
        GameBoard gameBoard = LoadSudoku(path);
        ConstraintGraphSearchEngine search = new(gameBoard.Fields, 2, 100000000);
        Assert.AreEqual(1, search.SolutionsCount, "The Sudoku should have exactly one solution.");

        do
        {
            // The later tactics assume that the candidates have been cleaned.
            if (gameBoard.CleanUnits() is null)
            {
                for (int tactic = 2; tactic <= tacticEngine.NumberOfTactics; tactic++)
                {
                    GameBoard copy = gameBoard.Copy;
                    if (tacticEngine.Calc(copy, tactic) is { } opportunity) tacticEngine.Execute(opportunity);
                    AssertHasSolution(copy, search.Solution, tactic);
                }
            }
        }
        while (tacticEngine.ApplyTactic(gameBoard));

        AssertHasSolution(gameBoard, search.Solution, tacticEngine.LastTacticNumber);
    }

    private static void AssertHasSolution(GameBoard gameBoard, int[,] solution, int tactic)
    {
        foreach (Field field in gameBoard.Fields)
            Assert.IsTrue(field.Solved ? field.Final == solution[field.X, field.Y] : field.HasCandidate(solution[field.X, field.Y]), $"Tactic {tactic} is wrong about {field.NumberX}{field.LetterY}.");
    }

    /**
     * Tests that a line can claim a box for every candidate, by only having the candidate in the first box of the first row.
     */
    [TestMethod]
    [DataRow(1)]
    [DataRow(9)]
    public void LineClaimsBox_EveryCandidate(int candidate)
    {
        GameBoard gameBoard = new();
        for (int x = 3; x < 9; x++) gameBoard.Field(x, 0).RemoveCandidate(candidate);

        tacticEngine.Execute(gameBoard.LineClaimsBox());

        for (int y = 1; y < 3; y++) for (int x = 0; x < 3; x++) Assert.IsFalse(gameBoard.Field(x, y).HasCandidate(candidate));
        Assert.IsTrue(gameBoard.Field(0, 0).HasCandidate(candidate));
    }

    /**
     * Tests that a box can claim a line for every candidate, by only having the candidate in the first row of the first box.
     */
    [TestMethod]
    [DataRow(1)]
    [DataRow(9)]
    public void BoxClaimsLine_EveryCandidate(int candidate)
    {
        GameBoard gameBoard = new();
        for (int y = 1; y < 3; y++) for (int x = 0; x < 3; x++) gameBoard.Field(x, y).RemoveCandidate(candidate);

        tacticEngine.Execute(gameBoard.BoxClaimsLine());

        for (int x = 3; x < 9; x++) Assert.IsFalse(gameBoard.Field(x, 0).HasCandidate(candidate));
        Assert.IsTrue(gameBoard.Field(0, 0).HasCandidate(candidate));
    }

    /**
     * Tests that a GameBoard that breaks the rules is stopped, instead of throwing an exception.
     */
    [TestMethod]
    [DataRow(1, 0)]
    [DataRow(0, 1)]
    [DataRow(1, 1)]
    public void ApplyTactic_InvalidGameBoard(int x, int y)
    {
        GameBoard gameBoard = new();
        gameBoard.Field(0, 0).SetSolved(5);
        gameBoard.Field(x, y).SetSolved(5);

        while (tacticEngine.ApplyTactic(gameBoard)) ;

        Assert.IsFalse(tacticEngine.HasApplicableTactic);
        Assert.AreEqual("STUCK!!!", tacticEngine.CurrentTacticName);
    }

    /**
     * Tests that every applied tactic is explained, and that the state of every step is restored when going back.
     */
    [TestMethod]
    [DynamicData(nameof(Sudokus))]
    public void ApplyAndRevert(string path)
    {
        GameBoard gameBoard = LoadSudoku(path);
        Stack<(GameBoard GameBoard, int Number, string Description, bool Color)> steps = new();
        (GameBoard, int, string, bool) Step() => (gameBoard.Copy, tacticEngine.LastTacticNumber, tacticEngine.LastTacticDescription, tacticEngine.DidLastTacticColor);

        steps.Push(Step());
        while (tacticEngine.ApplyTactic(gameBoard))
        {
            Assert.AreNotEqual("", tacticEngine.LastTacticDescription);
            steps.Push(Step());
        }

        // The last step is the current state.
        steps.Pop();
        while (tacticEngine.LastGameBoard() is { } lastGameBoard)
        {
            var step = steps.Pop();
            GameBoardsAreEqual(step.GameBoard, lastGameBoard);
            Assert.AreEqual(step.Number, tacticEngine.LastTacticNumber);
            Assert.AreEqual(step.Description, tacticEngine.LastTacticDescription);
            Assert.AreEqual(step.Color, tacticEngine.DidLastTacticColor);
        }
        Assert.AreEqual(0, steps.Count);
    }

    /**
     * Tests that the explanation tells which fields and candidates a tactic is about.
     */
    [TestMethod]
    public void Description()
    {
        GameBoard gameBoard = new();
        gameBoard.Field(2, 1).KeepCandidates([7]);

        Opportunity? opportunity = gameBoard.NakedSingles();
        Assert.IsNotNull(opportunity);
        Assert.AreEqual("The candidate 7 is the solution to the field 3B, because the field has no other candidates", TacticEngine.Describe(opportunity));
    }

    /**
     * Tests that the explanation of a hidden single tells where the candidate is not possible in any other field.
     */
    [TestMethod]
    [DataRow(6, "row G")]
    [DataRow(9 + 4, "column 5")]
    [DataRow(18 + 7, "the box")]
    public void Description_HiddenSingle(int block, string expected)
    {
        GameBoard gameBoard = new();
        Field field = gameBoard.Field(4, 6);
        foreach (Field f in gameBoard.Blocks[block].Fields.Where(f => f != field)) f.RemoveCandidate(3);

        Opportunity? opportunity = gameBoard.HiddenSingles();
        Assert.IsNotNull(opportunity);
        Assert.AreEqual($"The candidate 3 is the solution to the field 5G, because it is not possible in any other field of {expected}", TacticEngine.Describe(opportunity));
    }

    /**
     * Tests that a field belongs to its own row, column and box.
     */
    [TestMethod]
    public void FieldBlocks()
    {
        foreach (Field field in new GameBoard().Fields)
        {
            Assert.AreEqual(3, field.Blocks.Count);
            Assert.IsTrue(field.Blocks.All(b => b.Fields.Contains(field)));
        }
    }
}
