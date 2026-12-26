namespace Sudoku.Teacher.Test;

/**
 * The test class to ConstraintGraphSearchEngine.
 */
[TestClass]
public class ConstraintGraphSearchEngineTest
{
    Field[,] sudoku;
    readonly long MAXSTEPS = 1000000000;

    /**
     * Sets up the test fixture.
     *
     * Called before every test case method.
     */
    public ConstraintGraphSearchEngineTest()
    {
        sudoku = new Field[9, 9];
        for (int x = 0; x < 9; x++)
            for (int y = 0; y < 9; y++)
            {
                Field f = new(null, x, y);
                sudoku[x, y] = f;
            }

        sudoku[0, 0].Final = 3;
        sudoku[1, 0].Final = 4;

        sudoku[1, 2].Final = 6;
        sudoku[2, 2].Final = 8;

        sudoku[3, 0].Final = 6;
        sudoku[3, 1].Final = 3;
        sudoku[5, 2].Final = 2;

        sudoku[7, 1].Final = 9;
        sudoku[6, 2].Final = 3;

        sudoku[0, 3].Final = 9;
        sudoku[2, 3].Final = 1;
        sudoku[1, 4].Final = 5;
        sudoku[1, 5].Final = 7;
        sudoku[3, 4].Final = 1;
        sudoku[5, 4].Final = 6;

        sudoku[7, 3].Final = 6;
        sudoku[7, 4].Final = 3;
        sudoku[6, 5].Final = 8;
        sudoku[8, 5].Final = 1;

        sudoku[2, 6].Final = 2;
        sudoku[1, 7].Final = 8;

        sudoku[3, 6].Final = 5;
        sudoku[5, 7].Final = 9;
        sudoku[5, 8].Final = 3;

        sudoku[6, 6].Final = 9;
        sudoku[7, 6].Final = 4;
        sudoku[7, 8].Final = 5;
        sudoku[8, 8].Final = 8;
    }

    /**
     * Tests, that the search can locate sulution
     */
    [TestMethod]
    public void TestPossitiveFindSolution()
    {
        //positive search for one, find one solution 
        ConstraintGraphSearchEngine t = new(sudoku.Cast<Field>(), 1, MAXSTEPS);
        Assert.AreEqual(1, t.SolutionsCount);
    }

    /**
     * Tests, that the search can locate a single sulution
     */
    [TestMethod]
    public void TestFindOnlyOneSolution()
    {
        //search for two, find the only one 
        ConstraintGraphSearchEngine t = new ConstraintGraphSearchEngine(sudoku.Cast<Field>(), 2, MAXSTEPS);
        Assert.AreEqual(1, t.SolutionsCount);
    }

    /**
     * Tests, that the search can locate multiple sulutions
     */
    [TestMethod]
    public void TestCFindMultipleSolutions()
    {
        ConstraintGraphSearchEngine t;
        sudoku[0, 0].Final = 0;
        sudoku[3, 6].Final = 0;//the sudoku now has 19 solutions!
        t = new ConstraintGraphSearchEngine(sudoku.Cast<Field>(), 10, MAXSTEPS);
        //find 10 solutions.
        Assert.AreEqual(10, t.SolutionsCount);
    }

    /**
     * Tests, that the search can use candidatelists
     */
    [TestMethod]
    public void TestCUseCandidateList()
    {
        sudoku = new Field[9, 9];
        for (int x = 0; x < 9; x++)
            for (int y = 0; y < 9; y++)
            {
                Field f = new(null, x, y);
                sudoku[x, y] = f;
            }

        ConstraintGraphSearchEngine t;

        //remove one possible candidate at a time from [0,0]
        t = new ConstraintGraphSearchEngine(sudoku.Cast<Field>(), 1, MAXSTEPS);
        int[,] s = t.Solution;
        Assert.AreEqual(1, s[0, 0]);
        sudoku[0, 0].RemoveCandidate(1);
        t = new ConstraintGraphSearchEngine(sudoku.Cast<Field>(), 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(2, s[0, 0]);
        sudoku[0, 0].RemoveCandidate(2);
        t = new ConstraintGraphSearchEngine(sudoku.Cast<Field>(), 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(3, s[0, 0]);
        sudoku[0, 0].RemoveCandidate(3);
        t = new ConstraintGraphSearchEngine(sudoku.Cast<Field>(), 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(4, s[0, 0]);
        sudoku[0, 0].RemoveCandidate(4);
        t = new ConstraintGraphSearchEngine(sudoku.Cast<Field>(), 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(5, s[0, 0]);
        sudoku[0, 0].RemoveCandidate(5);
        t = new ConstraintGraphSearchEngine(sudoku.Cast<Field>(), 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(6, s[0, 0]);
        sudoku[0, 0].RemoveCandidate(6);
        t = new ConstraintGraphSearchEngine(sudoku.Cast<Field>(), 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(7, s[0, 0]);
        sudoku[0, 0].RemoveCandidate(7);
        t = new ConstraintGraphSearchEngine(sudoku.Cast<Field>(), 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(8, s[0, 0]);
        sudoku[0, 0].RemoveCandidate(8);
        t = new ConstraintGraphSearchEngine(sudoku.Cast<Field>(), 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(9, s[0, 0]);

        //candidatelist is empty, no solution
        sudoku[0, 0].RemoveCandidate(9);
        t = new ConstraintGraphSearchEngine(sudoku.Cast<Field>(), 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(0, t.SolutionsCount);

        //open up for candidate 4:
        sudoku[0, 0].Candidates.Add(4);
        t = new ConstraintGraphSearchEngine(sudoku.Cast<Field>(), 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(4, s[0, 0]);
    }

    /**
     * Tests, that the search quickly finds out that a sudoku has no solution, also when it does not break the rules.
     */
    [TestMethod]
    [DataRow(".....5.8....6.1.43..........1.5........1.6...3.......553.....61........4.........")]
    [DataRow("..9.287..8.6..4..5..3.....46.........2.71345.........23.....5..9..4..8.7..125.3..")]
    public void TestNoSolution(string numbers)
    {
        GameBoard gameBoard = new();
        for (int i = 0; i < 81; i++) if (numbers[i] != '.') gameBoard.Fields[i].SetSolved(numbers[i] - '0');

        ConstraintGraphSearchEngine t = new(gameBoard.Fields, 1, 100000);

        Assert.IsTrue(new ValidateEngine().ValidateGameBoard(gameBoard));
        Assert.IsTrue(t.HasEndedCalculation);
        Assert.AreEqual(0, t.SolutionsCount);
    }
}
