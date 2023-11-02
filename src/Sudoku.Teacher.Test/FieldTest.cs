namespace Sudoku.Teacher.Test;

/**
 * Test of the Field class.
 */
[TestClass]
public class FieldTest
{
	//Constant for holding the x position of the test field.
	private int x = 3;//0-8.

	//Constant for holding the y position of the test field.
	private int y = 7;//0-8.

	//Constant for holding a GameBoard, which is given to the field initializer, which is required.
	private GameBoard gameBoard = new();

	//Variable for holding the field to be tested.
	private Field field;

	//Variable for holding possible values (candidates), used by the tests.
	//private List<int> candidates;

	//Constant for holding the first number, used by the tests.
	private int final2 = 4;//0-8.

	//Constant for holding the second number, used by the tests.
	private int final1 = 2;//0-8.

	/**
	 * Creates the field with the x and y position.
	 */
	[TestInitialize]
	public void SetUp()
	{
		field = new Field(gameBoard, x, y);
	}

	/**
	 * Sets the variables holding the test field and test possible values (candidates) to null, 
	 * to make sure the same field and possible values (candidates) are not used in different tests.
	 */
	[TestCleanup]
	public void TearDown()
	{
		field = null;
		//candidates = null;
	}

	/**
	 * It is tested that the field is initialized correctly.
	 */
	[TestMethod]
	public void Initialization()
	{
		Assert.AreEqual(x, field.X);
		Assert.AreEqual(x, field.Position(true));
		Assert.AreEqual(y, field.Y);
		Assert.AreEqual(y, field.Position(false));
		Assert.AreEqual(x + y * 9, field.ArrayPosition);
		Assert.AreEqual(gameBoard, field.GameBoard);

		Assert.AreEqual(0, field.Final);
		Assert.AreEqual(9, field.CandidateCount);

        CollectionAssert.AreEqual(field.Candidates, Enumerable.Range(1, 9).ToList());

        Assert.AreEqual(false, field.Solved);

		Assert.IsTrue(Enumerable.Range(1, 9).ToList().TrueForAll(c => field.HasCandidate(c)));
	}

	/**
	 * Tests that the method for setting the value of the field works correctly.
	 */
	[TestMethod]
	public void SetFinal()
	{
		field.Final = final1;

		Assert.AreEqual(final1, field.Final);
        Assert.AreEqual(true, field.Solved);

        field.Final = final2;

		Assert.AreEqual(final2, field.Final);
        Assert.AreEqual(true, field.Solved);

        field.Final = 0;

        Assert.AreEqual(0, field.Final);
        Assert.AreEqual(false, field.Solved);
    }

	/**
	 * Tests that the method for setting whether or not the field has the possible value (candidate) works correctly.
	 */
	[TestMethod]
	public void SetCandidateValue()
	{
		field.SetCandidateValue(final1, true);

		Assert.AreEqual(true, field.HasCandidate(final1));

		field.SetCandidateValue(final2, false);

		Assert.AreEqual(false, field.HasCandidate(final2));
	}

	/**
	 * Tests that the method for solving the field with the given possible value (candidate) works correctly.
	 */
	[TestMethod]
	public void SetSolved()
	{
		field.SetSolved(final1);

		Assert.AreEqual(final1, field.Final);

		Assert.AreEqual(true, field.Solved);

		CollectionAssert.AreEqual(new List<int>() { final1 }, field.CandidatesList);
    }

	/**
	 * Tests that the method for removing the given possible value (candidate) from the field works correctly.
	 */
	[TestMethod]
	public void RemoveCandidate()
	{
		field.RemoveCandidate(final1);

        CollectionAssert.AreEqual(Enumerable.Range(1, 9).Except(new List<int>() { final1 }).ToList(), field.CandidatesList);
    }

	/**
	 * Tests that the method for removing the given possible values (candidates) from the field works correctly.
	 */
	[TestMethod]
	public void RemoveCandidates()
	{
        List<int> candidates = new(){ 1, 2, 4, 5, 7, 8 };

        field.RemoveCandidates(candidates);

        CollectionAssert.AreEqual(Enumerable.Range(1, 9).Except(candidates).ToList(), field.CandidatesList);
    }

	/**
	 * Tests that the method for removing all the possible values (candidates) not given works correctly.
	 */
	[TestMethod]
	public void KeepCandidates()
	{
        List<int> candidates = new() { 3, 6, 9 };

        field.KeepCandidates(candidates);

        CollectionAssert.AreEqual(candidates, field.CandidatesList);
    }

	/**
	 * Tests that the methods for getting and setting the color of the possible value (candidate) works correctly.
	 */
	[TestMethod]
	public void GetANDSetCandidateColor()
	{
		CollectionAssert.AreEqual(Enumerable.Repeat(0, 9).ToList(), field.CandidateColors);

		field.SetCandidateColor(5, 3);

		Enumerable.Range(1, 9).ToList().ForEach(c => Assert.AreEqual(c == 5 ? 3 : 0, field.CandidateColor(c)));
    }

	/**
	 * Tests that the methods for setting the color of the possible values (candidates) works correctly.
	 */
	[TestMethod]
	public void SetCandidatesColor()
	{
        CollectionAssert.AreEqual(Enumerable.Repeat(0, 9).ToList(), field.CandidateColors);

        List<int> candidates = new() { 1, 3, 5, 7, 9 };

        field.SetCandidatesColor(candidates, 4);

        CollectionAssert.AreEqual(Enumerable.Range(1, 9).Select(c => candidates.Contains(c) ? 4 : 0).ToList(), field.CandidateColors);
    }

	/**
	 * Tests that the methods for setting the color of the possible values (candidates) not given, works correctly.
	 */
	[TestMethod]
	public void SetReversedCandidatesColor()
	{
        CollectionAssert.AreEqual(Enumerable.Repeat(0, 9).ToList(), field.CandidateColors);

        List<int> candidates = new() { 5, 6, 7 };

        field.SetReversedCandidatesColor(candidates, 2);

        CollectionAssert.AreEqual(Enumerable.Range(1, 9).Select(c => candidates.Contains(c) ? 0 : 2).ToList(), field.CandidateColors);
    }

	/**
	 * Tests that the methods for getting and setting the color of the field works correctly.
	 */
	[TestMethod]
	public void GetANDSetColor()
	{
		Assert.AreEqual(0, field.Color);

		field.Color = 3;

		Assert.AreEqual(3, field.Color);
	}

	/**
	 * Tests that the methods for getting the color of the possible values (candidates), works correctly.
	 */
	[TestMethod]
	public void CandidateColors()
	{
		var candidateColors = field.CandidateColors;

        CollectionAssert.AreEqual(Enumerable.Repeat(0, 9).ToList(), candidateColors);

        field.SetCandidateColor(3, 3);

        CollectionAssert.AreEqual(Enumerable.Range(1, 9).Select(c => c == 3 ? 3 : 0).ToList(), field.CandidateColors);
    }

	/**
	 * Tests that the methods for checking, that the field has the given amount of the possible values (candidates),
	 * from the given list, works correctly.
	 */
	[TestMethod]
	public void HasCandidateCount()
	{
        List<int> candidates = new() { 2, 5, 6, 8 };

        Assert.IsTrue(field.HasCandidateCount(candidates, 4));

		field.RemoveCandidate(1);
		field.RemoveCandidate(3);
		field.RemoveCandidate(4);
		field.RemoveCandidate(7);
		field.RemoveCandidate(9);

		Assert.IsTrue(field.HasCandidateCount(candidates, 4));

		field.RemoveCandidate(5);

		Assert.IsFalse(field.HasCandidateCount(candidates, 4));
		Assert.IsTrue(field.HasCandidateCount(candidates, 3));
		Assert.IsFalse(field.HasCandidateCount(candidates, 0));

		field.RemoveCandidate(2);
		field.RemoveCandidate(6);
		field.RemoveCandidate(8);

		Assert.IsTrue(field.HasCandidateCount(candidates, 0));
	}

	/**
	 * Tests that the methods for checking, that the field at least has the given amount of the possible values (candidates),
	 * from the given list, works correctly.
	 */
	[TestMethod]
	public void HasAtLeastCandidateCount()
	{
        List<int> candidates = new() { 2, 5, 6, 8 };

        Assert.IsTrue(field.HasAtLeastCandidateCount(candidates, 4));

		field.RemoveCandidate(1);
		field.RemoveCandidate(3);
		field.RemoveCandidate(4);
		field.RemoveCandidate(7);
		field.RemoveCandidate(9);

		Assert.IsTrue(field.HasAtLeastCandidateCount(candidates, 4));

		field.RemoveCandidate(5);

		Assert.IsFalse(field.HasAtLeastCandidateCount(candidates, 4));
		Assert.IsTrue(field.HasAtLeastCandidateCount(candidates, 3));
		Assert.IsTrue(field.HasAtLeastCandidateCount(candidates, 0));

		field.RemoveCandidate(2);
		field.RemoveCandidate(6);
		field.RemoveCandidate(8);

		Assert.IsTrue(field.HasAtLeastCandidateCount(candidates, 0));
	}

	/**
	 * Tests that the methods for checking, that the field at least has the given amount of the possible values (candidates),
	 * not in the given list, works correctly.
	 */
	[TestMethod]
	public void HasAtLeastReversedCandidateCount()
	{
        List<int> candidates = new() { 2, 5, 6, 8 };

        Assert.IsTrue(field.HasAtLeastReversedCandidateCount(candidates, 5));

		field.RemoveCandidate(2);
		field.RemoveCandidate(5);
		field.RemoveCandidate(6);
		field.RemoveCandidate(8);

		Assert.IsTrue(field.HasAtLeastReversedCandidateCount(candidates, 5));

		field.RemoveCandidate(4);

		Assert.IsFalse(field.HasAtLeastReversedCandidateCount(candidates, 5));
		Assert.IsTrue(field.HasAtLeastReversedCandidateCount(candidates, 4));
		Assert.IsTrue(field.HasAtLeastReversedCandidateCount(candidates, 0));

		field.RemoveCandidate(1);
		field.RemoveCandidate(3);
		field.RemoveCandidate(7);
		field.RemoveCandidate(9);

		Assert.IsTrue(field.HasAtLeastReversedCandidateCount(candidates, 0));
	}
}