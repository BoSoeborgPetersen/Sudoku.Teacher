namespace Sudoku.Teacher.Test;

/**
 * Test of the Field class.
 */
[TestClass]
public class FieldTest
{
	//Constant for holding the x position of the test field.
	private int xPosition = 3;//0-8.

	//Constant for holding the y position of the test field.
	private int yPosition = 7;//0-8.

	//Constant for holding a GameBoard, which is given to the field initializer, which is required.
	private GameBoard oneGameBoard = new GameBoard();

	//Variable for holding the field to be tested.
	private Field oneField;

	//Variable for holding possible values (candidates), used by the tests.
	private List<int> possibleValuesList;

	//Constant for holding the first number, used by the tests.
	private int twoNumber = 4;//0-8.

	//Constant for holding the second number, used by the tests.
	private int oneNumber = 2;//0-8.

	/**
	 * Creates the field with the x and y position.
	 */
	[TestInitialize]
	public void SetUp()
	{
		oneField = new Field(oneGameBoard, xPosition, yPosition);
	}

	/**
	 * Sets the variables holding the test field and test possible values (candidates) to null, 
	 * to make sure the same field and possible values (candidates) are not used in different tests.
	 */
	[TestCleanup]
	public void TearDown()
	{
		oneField = null;
		possibleValuesList = null;
	}

	/**
	 * It is tested that the field is initialized correctly.
	 */
	[TestMethod]
	public void InitialState()
	{
		Assert.IsTrue(oneField.X == xPosition);
		Assert.IsTrue(oneField.Position(true) == xPosition);
		Assert.IsTrue(oneField.Y == yPosition);
		Assert.IsTrue(oneField.Position(false) == yPosition);
		Assert.IsTrue(oneField.ArrayPosition == xPosition + (yPosition * 9));
		Assert.IsTrue(oneField.GameBoard == oneGameBoard);

		Assert.IsTrue(oneField.Final == 0);
		Assert.IsTrue(oneField.CandidateCount == 9);

		possibleValuesList = oneField.Candidates;
		for (int i = 0; i < possibleValuesList.Count; i++)
		{
			Assert.IsTrue(possibleValuesList[i] == i + 1);
		}

		possibleValuesList = oneField.Candidates;
		for (int i = 0; i < possibleValuesList.Count; i++)
		{
			Assert.IsTrue(possibleValuesList[i] == i + 1);
		}

		Assert.IsTrue(oneField.Solved == false);

		for (int i = 1; i <= 9; i++)
		{
			Assert.IsTrue(oneField.HasCandidate(i) == true);
		}
	}

	/**
	 * Tests that the method for setting the solved state of the field works correctly.
	 */
	[TestMethod]
	public void SolvedSetter()
	{
		oneField.Solved = true;

		Assert.IsTrue(oneField.Solved == true);

		oneField.Solved = false;

		Assert.IsTrue(oneField.Solved == false);
	}

	/**
	 * Tests that the method for setting the value of the field works correctly.
	 */
	[TestMethod]
	public void SetFinalValue()
	{
		oneField.Final = oneNumber;

		Assert.IsTrue(oneField.Final == oneNumber);

		oneField.Final = twoNumber;

		Assert.IsTrue(oneField.Final == twoNumber);
	}

	/**
	 * Tests that the method for setting whether or not the field has the possible value (candidate) works correctly.
	 */
	[TestMethod]
	public void SetCandidateValue()
	{
		oneField.SetCandidateValue(oneNumber, true);

		Assert.IsTrue(oneField.HasCandidate(oneNumber) == true);

		oneField.SetCandidateValue(twoNumber, false);

		Assert.IsTrue(oneField.HasCandidate(twoNumber) == false);
	}

	/**
	 * Tests that the method for solving the field with the given possible value (candidate) works correctly.
	 */
	[TestMethod]
	public void SetSolvedValue()
	{
		oneField.SetSolved(oneNumber);

		Assert.IsTrue(oneField.Final == oneNumber);

		Assert.IsTrue(oneField.Solved == true);

		for (int i = 1; i <= 9; i++)
		{
			if (i == oneNumber)
			{
				Assert.IsTrue(oneField.HasCandidate(i));
			}
			else
			{
				Assert.IsFalse(oneField.HasCandidate(i));
			}
		}
	}

	/**
	 * Tests that the method for removing the given possible value (candidate) from the field works correctly.
	 */
	[TestMethod]
	public void RemoveCandidate()
	{
		oneField.RemoveCandidate(oneNumber);

		for (int i = 1; i <= 9; i++)
		{
			if (i == oneNumber)
			{
				Assert.IsFalse(oneField.HasCandidate(i));
			}
			else
			{
				Assert.IsTrue(oneField.HasCandidate(i));
			}
		}
	}

	/**
	 * Tests that the method for removing the given possible values (candidates) from the field works correctly.
	 */
	[TestMethod]
	public void RemoveCandidates()
	{
		List<int> oneList = new List<int>();
		oneList.Add(1);
		oneList.Add(2);
		oneList.Add(4);
		oneList.Add(5);
		oneList.Add(7);
		oneList.Add(8);

		oneField.RemoveCandidates(oneList);

		for (int i = 1; i <= 9; i++)
		{
			if (oneList.Contains(i))
			{
				Assert.IsFalse(oneField.HasCandidate(i));
			}
			else
			{
				Assert.IsTrue(oneField.HasCandidate(i));
			}
		}
	}

	/**
	 * Tests that the method for removing all the possible values (candidates) not given works correctly.
	 */
	[TestMethod]
	public void RemoveReversedCandidates()
	{
		List<int> oneList = new List<int>();
		oneList.Add(3);
		oneList.Add(6);
		oneList.Add(9);

		oneField.RemoveReversedCandidates(oneList);

		for (int i = 1; i <= 9; i++)
		{
			if (oneList.Contains(i))
			{
				Assert.IsTrue(oneField.HasCandidate(i));
			}
			else
			{
				Assert.IsFalse(oneField.HasCandidate(i));
			}
		}
	}

	/**
	 * Tests that the methods for getting and setting the color of the possible value (candidate) works correctly.
	 */
	[TestMethod]
	public void GetANDSetCandidateColor()
	{
		for (int i = 1; i <= 9; i++)
		{
			Assert.IsTrue(oneField.CandidateColor(i) == 0);
		}

		oneField.SetCandidateColor(5, 3);

		for (int i = 1; i <= 9; i++)
		{
			if (i == 5)
			{
				Assert.IsTrue(oneField.CandidateColor(i) == 3);
			}
			else
			{
				Assert.IsTrue(oneField.CandidateColor(i) == 0);
			}
		}
	}

	/**
	 * Tests that the methods for setting the color of the possible values (candidates) works correctly.
	 */
	[TestMethod]
	public void SetCandidatesColor()
	{
		for (int i = 1; i <= 9; i++)
		{
			Assert.IsTrue(oneField.CandidateColor(i) == 0);
		}

		List<int> oneList = new List<int>();
		oneList.Add(1);
		oneList.Add(3);
		oneList.Add(5);
		oneList.Add(7);
		oneList.Add(9);

		oneField.SetCandidatesColor(oneList, 4);

		for (int i = 1; i <= 9; i++)
		{
			if (oneList.Contains(i))
			{
				Assert.IsTrue(oneField.CandidateColor(i) == 4);
			}
			else
			{
				Assert.IsTrue(oneField.CandidateColor(i) == 0);
			}
		}
	}

	/**
	 * Tests that the methods for setting the color of the possible values (candidates) not given, works correctly.
	 */
	[TestMethod]
	public void SetReversedCandidatesColor()
	{
		for (int i = 1; i <= 9; i++)
		{
			Assert.IsTrue(oneField.CandidateColor(i) == 0);
		}

		List<int> oneList = new List<int>();
		oneList.Add(5);
		oneList.Add(6);
		oneList.Add(7);

		oneField.SetReversedCandidatesColor(oneList, 2);

		for (int i = 1; i <= 9; i++)
		{
			if (oneList.Contains(i))
			{
				Assert.IsTrue(oneField.CandidateColor(i) == 0);
			}
			else
			{
				Assert.IsTrue(oneField.CandidateColor(i) == 2);
			}
		}
	}

	/**
	 * Tests that the methods for getting and setting the color of the field works correctly.
	 */
	[TestMethod]
	public void GetANDSetColor()
	{
		Assert.IsTrue(oneField.Color == 0);

		oneField.Color = 3;

		Assert.IsTrue(oneField.Color == 3);
	}

	/**
	 * Tests that the methods for getting the color of the possible values (candidates), works correctly.
	 */
	[TestMethod]
	public void CandidateColors()
	{
		var oneList = oneField.CandidateColors;

		for (int i = 1; i <= 9; i++)
		{
			Assert.IsTrue(oneList[i - 1] == 0);
		}

		oneField.SetCandidateColor(3, 3);

		for (int i = 1; i <= 9; i++)
		{
			if (i == 3)
			{
				Assert.IsTrue(oneList[i - 1] == 3);
			}
			else
			{
				Assert.IsTrue(oneList[i - 1] == 0);
			}
		}
	}

	/**
	 * Tests that the methods for checking, that the field has the given amount of the possible values (candidates),
	 * from the given list, works correctly.
	 */
	[TestMethod]
	public void HasCandidateCount()
	{
		List<int> oneList = new List<int>();
		oneList.Add(2);
		oneList.Add(5);
		oneList.Add(6);
		oneList.Add(8);

		Assert.IsTrue(oneField.HasCandidateCount(oneList, 4));

		oneField.RemoveCandidate(1);
		oneField.RemoveCandidate(3);
		oneField.RemoveCandidate(4);
		oneField.RemoveCandidate(7);
		oneField.RemoveCandidate(9);

		Assert.IsTrue(oneField.HasCandidateCount(oneList, 4));

		oneField.RemoveCandidate(5);

		Assert.IsFalse(oneField.HasCandidateCount(oneList, 4));
		Assert.IsTrue(oneField.HasCandidateCount(oneList, 3));
		Assert.IsFalse(oneField.HasCandidateCount(oneList, 0));

		oneField.RemoveCandidate(2);
		oneField.RemoveCandidate(6);
		oneField.RemoveCandidate(8);

		Assert.IsTrue(oneField.HasCandidateCount(oneList, 0));
	}

	/**
	 * Tests that the methods for checking, that the field at least has the given amount of the possible values (candidates),
	 * from the given list, works correctly.
	 */
	[TestMethod]
	public void HasAtLeastCandidateCount()
	{
		List<int> oneList = new List<int>();
		oneList.Add(2);
		oneList.Add(5);
		oneList.Add(6);
		oneList.Add(8);

		Assert.IsTrue(oneField.HasAtLeastCandidateCount(oneList, 4));

		oneField.RemoveCandidate(1);
		oneField.RemoveCandidate(3);
		oneField.RemoveCandidate(4);
		oneField.RemoveCandidate(7);
		oneField.RemoveCandidate(9);

		Assert.IsTrue(oneField.HasAtLeastCandidateCount(oneList, 4));

		oneField.RemoveCandidate(5);

		Assert.IsFalse(oneField.HasAtLeastCandidateCount(oneList, 4));
		Assert.IsTrue(oneField.HasAtLeastCandidateCount(oneList, 3));
		Assert.IsTrue(oneField.HasAtLeastCandidateCount(oneList, 0));

		oneField.RemoveCandidate(2);
		oneField.RemoveCandidate(6);
		oneField.RemoveCandidate(8);

		Assert.IsTrue(oneField.HasAtLeastCandidateCount(oneList, 0));
	}

	/**
	 * Tests that the methods for checking, that the field at least has the given amount of the possible values (candidates),
	 * not in the given list, works correctly.
	 */
	[TestMethod]
	public void HasAtLeastReversedCandidateCount()
	{
		List<int> oneList = new List<int>();
		oneList.Add(2);
		oneList.Add(5);
		oneList.Add(6);
		oneList.Add(8);

		Assert.IsTrue(oneField.HasAtLeastReversedCandidateCount(oneList, 5));

		oneField.RemoveCandidate(2);
		oneField.RemoveCandidate(5);
		oneField.RemoveCandidate(6);
		oneField.RemoveCandidate(8);

		Assert.IsTrue(oneField.HasAtLeastReversedCandidateCount(oneList, 5));

		oneField.RemoveCandidate(4);

		Assert.IsFalse(oneField.HasAtLeastReversedCandidateCount(oneList, 5));
		Assert.IsTrue(oneField.HasAtLeastReversedCandidateCount(oneList, 4));
		Assert.IsTrue(oneField.HasAtLeastReversedCandidateCount(oneList, 0));

		oneField.RemoveCandidate(1);
		oneField.RemoveCandidate(3);
		oneField.RemoveCandidate(7);
		oneField.RemoveCandidate(9);

		Assert.IsTrue(oneField.HasAtLeastReversedCandidateCount(oneList, 0));
	}
}