namespace Sudoku.Teacher.Test;

/** 
 * The test class to ConstraintGraphSearchEngine. 
 */
[TestClass]
public class ConstraintGraphSearchEngineTest
{
    Field[,] sudoku;
    long MAXSTEPS = 1000000000;

    /** 
     * Sets up the test fixture. 
     * 
     * Called before every test case method. 
     */
    [TestInitialize]
    public void SetUp()
    {
        sudoku = new Field[9, 9];
        for (int x = 0; x < 9; x++)
            for (int y = 0; y < 9; y++)
            {
                Field f = new Field(null, x, y);
                sudoku[x, y] = f;
            }

        sudoku[0, 0].Final = 3;
        sudoku[0, 0].Solved = true;
        sudoku[1, 0].Final = 4;
        sudoku[1, 0].Solved = true;


        sudoku[1, 2].Final = 6;
        sudoku[1, 2].Solved = true;
        sudoku[2, 2].Final = 8;
        sudoku[2, 2].Solved = true;

        sudoku[3, 0].Final = 6;
        sudoku[3, 0].Solved = true;
        sudoku[3, 1].Final = 3;
        sudoku[3, 1].Solved = true;
        sudoku[5, 2].Final = 2;
        sudoku[5, 2].Solved = true;

        sudoku[7, 1].Final = 9;
        sudoku[7, 1].Solved = true;
        sudoku[6, 2].Final = 3;
        sudoku[6, 2].Solved = true;


        sudoku[0, 3].Final = 9;
        sudoku[0, 3].Solved = true;
        sudoku[2, 3].Final = 1;
        sudoku[2, 3].Solved = true;
        sudoku[1, 4].Final = 5;
        sudoku[1, 4].Solved = true;
        sudoku[1, 5].Final = 7;
        sudoku[1, 5].Solved = true;
        sudoku[3, 4].Final = 1;
        sudoku[3, 4].Solved = true;
        sudoku[5, 4].Final = 6;
        sudoku[5, 4].Solved = true;

        sudoku[7, 3].Final = 6;
        sudoku[7, 3].Solved = true;
        sudoku[7, 4].Final = 3;
        sudoku[7, 4].Solved = true;
        sudoku[6, 5].Final = 8;
        sudoku[6, 5].Solved = true;
        sudoku[8, 5].Final = 1;
        sudoku[8, 5].Solved = true;

        sudoku[2, 6].Final = 2;
        sudoku[2, 6].Solved = true;
        sudoku[1, 7].Final = 8;
        sudoku[1, 7].Solved = true;

        sudoku[3, 6].Final = 5;
        sudoku[3, 6].Solved = true;
        sudoku[5, 7].Final = 9;
        sudoku[5, 7].Solved = true;
        sudoku[5, 8].Final = 3;
        sudoku[5, 8].Solved = true;

        sudoku[6, 6].Final = 9;
        sudoku[6, 6].Solved = true;
        sudoku[7, 6].Final = 4;
        sudoku[7, 6].Solved = true;
        sudoku[7, 8].Final = 5;
        sudoku[7, 8].Solved = true;
        sudoku[8, 8].Final = 8;
        sudoku[8, 8].Solved = true;

    }

    /**
     * Tests, that the search can locate sulution
     */
    [TestMethod]
    public void TestPossitiveFindSolution()
    {
        ConstraintGraphSearchEngine t;

        //positive search for one, find one solution 
        t = new ConstraintGraphSearchEngine(sudoku, true, false, 1, MAXSTEPS);
        Assert.AreEqual(1, t.SolutionsCount);
    }

    /**
     * Tests, that the search can locate a single sulution
     */
    [TestMethod]
    public void TestFindOnlyOneSolution()
    {
        ConstraintGraphSearchEngine t;
        //search for two, find the only one 
        t = new ConstraintGraphSearchEngine(sudoku, true, false, 2, MAXSTEPS);
        Assert.AreEqual(1, t.SolutionsCount);


    }

    /**
     * Tests, that the search can locate multiple sulutions
     */
    [TestMethod]
    public void TestCFindMultipleSolutions()
    {
        ConstraintGraphSearchEngine t;
        //positive search for one, find one solution
        sudoku[0, 0].Solved = false;
        sudoku[3, 6].Solved = false;//sudokuen har nu 19 l�sninger!
        t = new ConstraintGraphSearchEngine(sudoku, true, false, 10, MAXSTEPS);
        //find 10 l�sninger.
        Assert.AreEqual(10, t.SolutionsCount);
        //System.out.println(t.SolutionsCount);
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
                Field f = new Field(null, x, y);
                sudoku[x, y] = f;
            }

        ConstraintGraphSearchEngine t;

        //remove one possible candidate at a time from [0,0]
        t = new ConstraintGraphSearchEngine(sudoku, true, false, 1, MAXSTEPS);
        int[,] s = t.Solution;
        Assert.AreEqual(1, s[0, 0]);
        sudoku[0, 0].SetCandidateValue(1, false);
        t = new ConstraintGraphSearchEngine(sudoku, true, false, 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(2, s[0, 0]);
        sudoku[0, 0].SetCandidateValue(2, false);
        t = new ConstraintGraphSearchEngine(sudoku, true, false, 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(3, s[0, 0]);
        sudoku[0, 0].SetCandidateValue(3, false);
        t = new ConstraintGraphSearchEngine(sudoku, true, false, 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(4, s[0, 0]);
        sudoku[0, 0].SetCandidateValue(4, false);
        t = new ConstraintGraphSearchEngine(sudoku, true, false, 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(5, s[0, 0]);
        sudoku[0, 0].SetCandidateValue(5, false);
        t = new ConstraintGraphSearchEngine(sudoku, true, false, 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(6, s[0, 0]);
        sudoku[0, 0].SetCandidateValue(6, false);
        t = new ConstraintGraphSearchEngine(sudoku, true, false, 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(7, s[0, 0]);
        sudoku[0, 0].SetCandidateValue(7, false);
        t = new ConstraintGraphSearchEngine(sudoku, true, false, 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(8, s[0, 0]);
        sudoku[0, 0].SetCandidateValue(8, false);
        t = new ConstraintGraphSearchEngine(sudoku, true, false, 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(9, s[0, 0]);

        //candidatelist is empty, no solution
        sudoku[0, 0].SetCandidateValue(9, false);
        t = new ConstraintGraphSearchEngine(sudoku, true, false, 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(0, t.SolutionsCount);

        //open up for candidate 4:
        sudoku[0, 0].SetCandidateValue(4, true);
        t = new ConstraintGraphSearchEngine(sudoku, true, false, 10, MAXSTEPS);
        s = t.Solution;
        Assert.AreEqual(4, s[0, 0]);

    }
}