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

    // The positions of the fields in each row, column and box.
    private static readonly (int X, int Y)[][] Blocks =
    [
        .. Enumerable.Range(0, 9).Select(y => Enumerable.Range(0, 9).Select(x => (x, y)).ToArray()),
        .. Enumerable.Range(0, 9).Select(x => Enumerable.Range(0, 9).Select(y => (x, y)).ToArray()),
        .. Enumerable.Range(0, 9).Select(b => Enumerable.Range(0, 9).Select(i => (b % 3 * 3 + i % 3, b / 3 * 3 + i / 3)).ToArray())
    ];

    // The numbers used in each row, column and box of the search state, where bit n is set for the number n.
    private readonly int[] rowNumbers = new int[9];
    private readonly int[] columnNumbers = new int[9];
    private readonly int[] boxNumbers = new int[9];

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

        for (int x = 0; x < 9; x++) for (int y = 0; y < 9; y++) if (sudokuStart[x, y] != 0) Place(x, y, sudokuStart[x, y]);
        Array.Copy(sudokuStart, solution, solution.Length);

        Solve();
    }

    /// <summary>
    /// This method searches recursively though the sudoku, by trying the possible placements where there are the fewest of them.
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

        List<(int X, int Y, int Candidate)>? placements = NextPlacements();

        // No unsolved fields left, so this is a solution.
        if (placements is null)
        {
            solutionCount++;
            Array.Copy(current, solution, solution.Length);
            return solutionCount >= maxcount;
        }

        foreach ((int x, int y, int candidate) in placements)
        {
            statesExpanded++;
            Place(x, y, candidate);
            if (Solve()) return true;
            // Revert the change done by this step (backtracking).
            Remove(x, y, candidate);
        }

        backTraceSteps++;
        return false;
    }

    /// <summary>
    /// Finds the placements to try next, where exactly one of them has to be right. It is either the numbers that are possible in a field,
    /// or the fields where a number is possible in a row, column or box, depending on which of them has the fewest.
    /// Looking at both is what keeps the search short for a sudoku without a solution.
    /// <returns>the placements (none if the state can not lead to a solution), or null if there are no unsolved fields.</returns>
    /// </summary>
    private List<(int X, int Y, int Candidate)>? NextPlacements()
    {
        List<(int, int, int)>? next = null;

        for (int x = 0; x < 9; x++)
            for (int y = 0; y < 9; y++)
            {
                if (current[x, y] != 0) continue;

                List<(int, int, int)> placements = [];
                for (int c = 1; c <= 9; c++) if (CanBeThis(x, y, c)) placements.Add((x, y, c));
                if (next is null || placements.Count < next.Count) next = placements;
                if (next.Count == 0) return next;
            }

        if (next is null || next.Count == 1) return next;

        foreach ((int X, int Y)[] block in Blocks)
            for (int c = 1; c <= 9; c++)
            {
                if (block.Any(f => current[f.X, f.Y] == c)) continue;

                List<(int, int, int)> placements = [];
                foreach ((int x, int y) in block) if (current[x, y] == 0 && CanBeThis(x, y, c)) placements.Add((x, y, c));
                if (placements.Count < next.Count) next = placements;
                if (next.Count == 0) return next;
            }

        return next;
    }

    private void Place(int x, int y, int number)
    {
        current[x, y] = number;
        rowNumbers[y] |= 1 << number;
        columnNumbers[x] |= 1 << number;
        boxNumbers[Box(x, y)] |= 1 << number;
    }

    private void Remove(int x, int y, int number)
    {
        current[x, y] = 0;
        rowNumbers[y] &= ~(1 << number);
        columnNumbers[x] &= ~(1 << number);
        boxNumbers[Box(x, y)] &= ~(1 << number);
    }

    private static int Box(int x, int y) => x / 3 + y / 3 * 3;

    /// <summary>
    /// This auxillary-method determinate wheather a given number can be
    /// placed as solution to a given unsolved field in the sudoku. This is determined
    /// by the candidate-list for the field (if wanted) and the sudoku-rules.
    /// </summary>
    private bool CanBeThis(int x, int y, int candidate) =>
        (!useposVals || candidateList[x, y, candidate]) && ((rowNumbers[y] | columnNumbers[x] | boxNumbers[Box(x, y)]) & (1 << candidate)) == 0;
}
