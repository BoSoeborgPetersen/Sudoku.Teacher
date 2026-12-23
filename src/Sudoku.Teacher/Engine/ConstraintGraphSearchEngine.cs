namespace Sudoku.Teacher.Engine;

public class ConstraintGraphSearchEngine
{
    private bool hasEndedCalculation = true;
    private bool useposVals = true;
    private int maxcount;
    private readonly int[,] current = new int[9, 9]; // The search state.
    private readonly int[,] solution = new int[9, 9]; // The last solution found.
    private readonly int[,] sudokuStart = new int[9, 9];
    private readonly bool[,,] candidateList = new bool[9, 9, 10];//bool[0]=true -> is solved

    private long statesExpanded = 0;
    private int backTraceSteps = 0;
    private int solutionCount = 0;
    private readonly long maxsteps;

    /// <summary>
    /// <returns>the number of solutions counted so far</returns>
    /// </summary>
    public int SolutionsCount => solutionCount;
    /// <summary>
    /// <returns>an integer 2 d array containing a possible solution (if any)</returns>
    /// </summary>
    public int[,] Solution => solution;
    /// <summary>
    /// <returns>the times, the algorithm backtracked to find all found solutions</returns>
    /// </summary>
    public int BackTraceSteps => backTraceSteps;
    public bool HasEndedCalculation => hasEndedCalculation;
    /// <summary>
    /// <returns>the total amount of unique states visited in all search-graphs.</returns>
    /// </summary>
    public long StatesExpanded => statesExpanded;

    /// <summary>
    /// <param name="sudoku">a integer 2d array, containing the sudoku to be solved.</param>
    /// <param name="printout">not used, kept for compatibility.</param>
    /// <param name="countnumber">the algorithm will stop when maxcount solutions found.</param>
    /// <param name="maxsteps">how long (many states) may the algorithm run before terminate</param>
    /// </summary>
    public ConstraintGraphSearchEngine(int[,] sudoku, bool printout, int countnumber, long maxsteps)
    {
        this.maxsteps = maxsteps;
        Field[,] felter = new Field[9, 9];
        for (int x = 0; x < 9; x++)
            for (int y = 0; y < 9; y++)
            {
                Field f = new(null, x, y);
                if (sudoku[x, y] != 0) f.Final = sudoku[x, y];
                felter[x, y] = f;
            }
        Run(felter, false, printout, countnumber);
    }

    /// <summary>
    /// <param name="gb">a GameBoard object, containing the sudoku to be solved.</param>
    /// <param name="useposvalues">set to false to ignore candidate-lists </param>
    /// <param name="printout">not used, kept for compatibility.</param>
    /// <param name="maxcount">the algorithm will stop when maxcount solutions found.</param>
    /// <param name="maxsteps"></param>
    /// </summary>
    public ConstraintGraphSearchEngine(GameBoard gb, bool useposvalues, bool printout, int maxcount, long maxsteps)
    {
        this.maxsteps = maxsteps;
        Field[,] felter = new Field[9, 9];
        for (int y = 0; y < 9; y++) for (int x = 0; x < 9; x++) felter[x, y] = gb.Field(x, y);
        Run(felter, useposvalues, printout, maxcount);
    }

    /// <summary>
    /// <param name="felter">a 9x9 grid of Field-objects creating the sudoku to be solved.</param>
    /// <param name="useposvalues">set to false to ignore candidate-lists.</param>
    /// <param name="printout">not used, kept for compatibility.</param>
    /// <param name="maxcount">the algorithm will stop when maxcount solutions found.</param>
    /// </summary>
    public ConstraintGraphSearchEngine(Field[,] felter, bool useposvalues, bool printout, int maxcount, long maxsteps)
    {
        this.maxsteps = maxsteps;
        Run(felter, useposvalues, printout, maxcount);
    }

    /// <summary>
    /// This method is called, to set up the datastructures used in the search
    /// then the search is done
    /// <param name="felter">an array of Field-objects, representing the sudoku.</param>
    /// <param name="useposvalues">false: the search ignores candidate-lists in search.</param>
    /// <param name="printout">not used, kept for compatibility.</param>
    /// <param name="maxcount"></param>
    /// </summary>
    private void Run(Field[,] felter, bool useposvalues, bool printout, int maxcount)
    {
        //initialize fields:
        this.maxcount = maxcount;
        useposVals = useposvalues;
        //set up sudoku structure...
        Field field;
        for (int x = 0; x < 9; x++)
            for (int y = 0; y < 9; y++)
            {
                field = felter[x, y];
                if (field.Solved)
                {
                    sudokuStart[x, y] = field.Final;
                    candidateList[x, y, 0] = true;
                }
                else
                {
                    for (int candidate = 1; candidate <= 9; candidate++) if (field.HasCandidate(candidate)) candidateList[x, y, candidate] = true;
                }
            }

        Array.Copy(sudokuStart, current, current.Length);
        Array.Copy(sudokuStart, solution, solution.Length);

        Solve();
    }

    /// <summary>
    /// This method searches recursively though the sudoku, by trying the possible numbers for the unsolved field with the fewest of them.
    /// A recursive call returns, when a state is met, not leading to
    /// a solution, or the max-amount of allowed steps are met.
    /// <returns>bool - true, if the wanted number of solutions is found in allowed steps.</returns>
    /// </summary>
    private bool Solve()
    {
        // See if the maximum number of steps are met.
        if (statesExpanded > maxsteps)
        {
            hasEndedCalculation = false;
            return false;
        }

        (int xpos, int ypos, List<int> candidates) = NextField();

        // No unsolved fields left, so this is a solution.
        if (candidates is null)
        {
            solutionCount++;
            Array.Copy(current, solution, solution.Length);
            return solutionCount >= maxcount;
        }

        foreach (int candidate in candidates)
        {
            statesExpanded++;
            current[xpos, ypos] = candidate;
            if (Solve()) return true;
        }

        // Revert the change done by this step (backtracking).
        current[xpos, ypos] = 0;
        backTraceSteps++;
        return false;
    }

    /// <summary>
    /// Finds the unsolved field with the fewest possible numbers, where the candidates is null, if there are no unsolved fields.
    /// </summary>
    private (int X, int Y, List<int> Candidates) NextField()
    {
        (int X, int Y, List<int> Candidates) next = (0, 0, null);
        for (int x = 0; x < 9; x++)
            for (int y = 0; y < 9; y++)
            {
                if (current[x, y] != 0) continue;

                List<int> candidates = Enumerable.Range(1, 9).Where(c => CanBeThis(x, y, c)).ToList();
                if (next.Candidates is null || candidates.Count < next.Candidates.Count) next = (x, y, candidates);
                if (candidates.Count == 0) return next;
            }
        return next;
    }

    /// <summary>
    /// This auxillary-method determinate wheather a given number can be
    /// placed as solution to a given field in the sudoku. This is determined
    /// by the candidate-list for the field (if wanted) and the sudoku-rules.
    /// <param name="xpos">the x-position in the sudoku</param>
    /// <param name="ypos">the y-position in the sudoku</param>
    /// <param name="candidate">the number to be testet as solution.</param>
    /// <returns>bool - true if the number might be the solution.</returns>
    /// </summary>
    private bool CanBeThis(int x, int y, int candidate)
    {
        if (useposVals && !candidateList[x, y, candidate])
        {
            return false;
        }
        //if we have not yet returned, the number is possible and must be tested against
        //sudoku-rules!!!!
        for (int i = 0; i < 9; i++)
        {//yline & xline
            if (current[x, i] == candidate && i != y)
            {
                return false;
            }
        }
        for (int i = 0; i < 9; i++)
        {//yline & xline
            if (current[i, y] == candidate && i != x)
            {
                return false;
            }
        }
        //box - a bit tricky:)
        int xbox = x / 3;
        int ybox = y / 3;
        for (int i = xbox * 3; i < xbox * 3 + 3; i++)
        {
            for (int i2 = ybox * 3; i2 < ybox * 3 + 3; i2++)
            {
                if (current[i, i2] == candidate && i != x && i2 != y) return false;
            }
        }

        return true;
    }
}
