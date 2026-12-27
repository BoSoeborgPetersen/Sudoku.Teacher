namespace Sudoku.Teacher.Test;

[TestClass]
public class GenerateEngineTest
{
    public static IEnumerable<object[]> Levels => Enumerable.Range(0, RateDifficultyEngine.LevelCount).Select(level => new object[] { level });

    /**
     * Tests that a new Sudoku has the wanted level, exactly one solution that the tactics can find, and is symmetric.
     */
    [TestMethod]
    [DynamicData(nameof(Levels))]
    public void Generate(int level)
    {
        GameBoard gameBoard = new GenerateEngine().Generate(level);

        Assert.AreEqual(1, new ValidateEngine().CountSolutions(gameBoard, max: 2));
        foreach (Field f in gameBoard.Fields) Assert.AreEqual(f.Solved, gameBoard.Fields[80 - f.ArrayPosition].Solved);

        (GameBoard result, List<int> tacticsCount) = TacticEngine.SolveCopy(gameBoard);
        RateDifficultyEngine rateDifficultyEngine = new();
        Assert.IsTrue(result.Solved);
        Assert.IsFalse(gameBoard.Solved);
        Assert.AreEqual(level, rateDifficultyEngine.Level(rateDifficultyEngine.DifficultyPercent(rateDifficultyEngine.DifficultyRating(tacticsCount))));
    }

    [TestMethod]
    public void Generate_IsRandom()
    {
        GenerateEngine generateEngine = new();
        string[] sudokus = [.. Enumerable.Range(0, 5).Select(_ => string.Concat(generateEngine.Generate(1).Fields.Select(f => f.Final)))];

        Assert.HasCount(5, sudokus.Distinct());
    }

    [TestMethod]
    [DataRow(-1)]
    [DataRow(7)]
    public void Generate_UnknownLevel(int level) =>
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new GenerateEngine().Generate(level));

    [TestMethod]
    public void Generate_Canceled() =>
        Assert.ThrowsExactly<OperationCanceledException>(() => new GenerateEngine().Generate(6, new CancellationToken(canceled: true)));
}
