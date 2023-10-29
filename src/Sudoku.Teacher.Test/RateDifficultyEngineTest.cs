namespace Sudoku.Teacher.Test;

[TestClass]
public class RateDifficultyEngineTest
{
	private RateDifficultyEngine theRateDifficultyEngine;

	[TestInitialize]
	public void SetUp()
	{
		theRateDifficultyEngine = new RateDifficultyEngine();
	}

	/**
	 * Tests that the method for giving the difficulties of the tactics returns a list with the correct number of difficulties, 
	 * and each difficulty is set to a positive number.
	 */
	[TestMethod]
	public void TacticsDifficulty()
	{
		var theTacticsDifficulty = theRateDifficultyEngine.TacticsDifficulty;

		ValidateEngine oneValidateEngine = new ValidateEngine();
		TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);

		int tacticCount = oneTacticEngine.NumberOfTactics;

		Assert.IsTrue(theTacticsDifficulty.Count == tacticCount);

		foreach (int difficulty in theTacticsDifficulty)
		{
			Assert.IsTrue(difficulty != 0);
		}
	}

	[TestMethod]
	public void DifficultyRating()
	{
		var tacticsCount = new List<int>() { 8, 3, 5, 0, 5, 0, 6, 7, 5, 4, 8, 9, 4, 5, 3, 6, 8, 0, 4 };

		var tacticsDifficulty = theRateDifficultyEngine.TacticsDifficulty;

		int difficultyRating = tacticsCount.Zip(tacticsDifficulty, (x, y) => x * y).Sum();

        Assert.AreEqual(theRateDifficultyEngine.DifficultyRating(tacticsCount), difficultyRating);
	}
}