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

        Assert.AreEqual(tacticsDifficulty.Count, tacticCount);

        foreach (int difficulty in tacticsDifficulty)
            Assert.AreNotEqual(difficulty, 0);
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
}