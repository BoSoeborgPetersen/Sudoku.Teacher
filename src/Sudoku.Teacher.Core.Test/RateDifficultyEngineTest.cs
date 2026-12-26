namespace Sudoku.Teacher.Test;

[TestClass]
public class RateDifficultyEngineTest
{
    /**
	 * Tests that the method for giving the difficulties of the tactics returns a list with the correct number of difficulties,
	 * and each difficulty is set to a positive number.
	 */
    [TestMethod]
    public void TacticsDifficulty()
    {
        var rateDifficultyEngine = new RateDifficultyEngine();
        var tacticsDifficulty = rateDifficultyEngine.TacticsDifficulty;

        ValidateEngine validateEngine = new();
        TacticEngine tacticEngine = new(validateEngine);

        int tacticCount = tacticEngine.NumberOfTactics;

        Assert.AreEqual(tacticCount, tacticsDifficulty.Count);

        foreach (int difficulty in tacticsDifficulty)
            Assert.AreNotEqual(0, difficulty);
    }

    [TestMethod]
    public void DifficultyRating()
    {
        var tacticsCount = new List<int>() { 8, 3, 5, 0, 5, 0, 6, 7, 5, 4, 8, 9, 4, 5, 3, 6, 8, 0, 4 };

        var rateDifficultyEngine = new RateDifficultyEngine();
        var tacticsDifficulty = rateDifficultyEngine.TacticsDifficulty;

        int difficultyRating = tacticsCount.Zip(tacticsDifficulty, (x, y) => x * y).Sum();

        Assert.AreEqual(rateDifficultyEngine.DifficultyRating(tacticsCount), difficultyRating);
    }

    [TestMethod]
    [DataRow(0, 0, "very easy")]
    [DataRow(116, 6, "very easy")]
    [DataRow(117, 7, "newspaper easy")]
    [DataRow(250, 15, "newspaper hard")]
    [DataRow(1700, 102, "almost unsolvable")]
    public void DifficultyLevel(int rating, int expectedPercent, string expectedLevel)
    {
        RateDifficultyEngine rateDifficultyEngine = new();
        int percent = rateDifficultyEngine.DifficultyPercent(rating);

        Assert.AreEqual(expectedPercent, percent);
        Assert.AreEqual(expectedLevel, rateDifficultyEngine.DifficultyLevel(percent));
    }
}
