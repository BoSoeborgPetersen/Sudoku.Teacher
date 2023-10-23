using Sudoku.Teacher.Model;
using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
///	The constraint graph search can determinate, if a given sudoku can be solved,
///	(as long as it upholds the sudoku-rules when recieved) as it solves the sudoku 
///	by backtracking search.
///	At the same time, it can determinate, if a sudoku has multiple solutions
/// In the class tbe Boolean printOut should be set to false. It is used in testing
/// of the algorithm, as when true, information during runtime is shown in terminal. 
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.Engine
{
    public class ConstraintGraphSearchEngine{
	
        private bool hasEndedCalculation = true;
        private bool useposVals = true;	
        private bool printOut = true;
        private int maxcount;
        private int[,] solution = new int[9, 9];
        private int[,] sudokuStart = new int[9, 9];
        private bool[,,] candidateList = new bool[9, 9, 10];//bool[0]=true -> is solved
	
        private long statesExpanded = 0;
        private int backTraceSteps = 0;
        private int solutionCount = 0;
        private long maxsteps;


        /// <summary>
        /// <returns>the number of solutions counted so far</returns>
        /// </summary>
        public int SolutionsCount { get { return solutionCount; } }
        /// <summary>
        /// <returns>an integer 2 d array containing a possible solution (if any)</returns>
        /// </summary>
        public int[,] Solution { get { return solution; } }
        /// <summary>
        /// <returns>the times, the algorithm backtracked to find find all found solutions</returns>
        /// </summary>
        public int BackTraceSteps { get { return backTraceSteps; } }
        public bool HasEndedCalculation { get { return hasEndedCalculation; } }
        /// <summary>
        /// <returns>the total amount of unique states visited in all search-graphs.</returns>
        /// </summary>
        public long StatesExpanded { get { return statesExpanded; } }
	
        /// <summary>
        /// <param name="sudoku">a integer 2d array, containing the sudoku to be solved.</param>
        /// <param name="printout">print info in the terminal while calculating</param>
        /// <param name="countnumber">the algorithm will stop when maxcount solutions found.</param>
        /// <param name="maxsteps">how long (many states) may the algorithm run before terminate</param>
        /// </summary>
        public ConstraintGraphSearchEngine(int[, ] sudoku, bool printout, int countnumber, long maxsteps){
            this.maxsteps = maxsteps;
            Field[,] felter = new Field[9, 9];
            for(int y = 0; y < 9; y++){
                for(int x = 0; x < 9; x++){
                    Field f = new Field(null, x, y);
                    if(!(sudoku[x, y] == 0)) f.Final = sudoku[x, y];
                    felter[x, y] = f;
                }
            }
            run(felter, false, printout, countnumber);
        }

        /// <summary>
        /// <param name="gb">a GameBoard object, containing the sudoku to be solved.</param>
        /// <param name="useposvalues">set to false to ignore candidate-lists </param>
        /// <param name="printout">print info in the terminal while calculating</param>
        /// <param name="maxcount">the algorithm will stop when maxcount solutions found.</param>
        /// <param name="maxsteps"></param>
        /// </summary>
        public ConstraintGraphSearchEngine(GameBoard gb, bool useposvalues, bool printout, int maxcount, long maxsteps){
            this.maxsteps = maxsteps;
            Field[,] felter = new Field[9, 9];
            for(int y = 0; y < 9; y++) for(int x = 0; x < 9; x++) felter[x, y] = gb.Field(x, y);
            run(felter, useposvalues, printout, maxcount);
        }
	
        /// <summary>
        /// <param name="felter">a 9x9 grid of Field-objects creating the sudoku to be solved.</param>
        /// <param name="useposvalues">set to false to ignore candidate-lists.</param>
        /// <param name="printout">print info in the terminal while calculating.</param>
        /// <param name="maxcount">the algorithm will stop when maxcount solutions found.</param>
        /// </summary>
        public ConstraintGraphSearchEngine(Field[, ] felter, bool useposvalues, bool printout, int maxcount, long maxsteps){
            this.maxsteps = maxsteps;
            run(felter, useposvalues, printout, maxcount);
        }
	
        /// <summary>
        /// This method is called, to set up the datastructures used in the search
        /// then the search is done
        /// <param name="felter">an array of Field-objects, representing the sudoku.</param>
        /// <param name="useposvalues">false: the search ignores candidate-lists in search.</param>
        /// <param name="printout">print out information to the standard out, as searching.</param>
        /// <param name="maxcount"></param>
        /// </summary>
        private void run(Field[, ] felter, bool useposvalues, bool printout, int maxcount){
            //initialize fields:
            this.maxcount = maxcount; 
            useposVals = useposvalues;
            this.printOut = printout;
            //set up sudoku structure...
            Field field;
            for(int y = 0; y < 9; y++){
                for(int x = 0; x < 9; x++){
                    field = felter[x, y];
                    if(field.Solved){
                        sudokuStart[x, y] = field.Final;
                        candidateList[x, y, 0] = true;
                    }
                    else{
                        for(int candidate = 1; candidate <= 9; candidate++) if(field.HasCandidate(candidate)) candidateList[x, y, candidate] = true;
                    }
                }
            }
		
            for(int i = 0; i < 9; i++) for(int ii = 0; ii < 9; ii++) solution[i, ii] = sudokuStart[i, ii];
		
            //if(printOut) Console.WriteLine("wil solve this sudoku:");
            //if(printOut) PrintSolution(sudokuStart);
            //if(printOut) Console.WriteLine("* * * *");
            //use system timer, to indicate runtime of algorithm
            long starttime = DateTime.Now.Millisecond * 1000;
            ////calling the recursive solve()-method for the field (0,0) to begin the search
            //if(solve(0,0)){
                //if(printOut) Console.WriteLine("solution found");
                //if(printOut) PrintSolution(solution);
                //if(printOut) Console.WriteLine(">evaluated " + statesExpanded + " states in search-graph");
                //if(printOut) Console.WriteLine(">backtraced " + backTraceSteps + " times");
            //}
            //else{
                //if(printOut) Console.WriteLine("no solution !!!!");
            //}
            long endtime= DateTime.Now.Millisecond  * 1000 - starttime;
            //if(printOut) Console.WriteLine(">calculated in " + endtime + " ns = " + (endtime / 1000000) + " ms");
         
            //do some functional validate tests on the result... 
            //bool validate = true;
            //if(printOut) Console.Write("validate: ");
            //List<int> antalTal = new List<int>();
            List<int> antalTal = new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            for(int x = 0; x < 9; x++){
                for(int y = 0; y < 9; y++){
                    //if(sudokuStart[x, y] != 0){
                    //    if(solution[x, y] != sudokuStart[x, y]){
                    //        if(printOut) Console.WriteLine("error in algorithm at (x,y)=(" + x + "," + y + ") saw:" + solution[x, y] + " suspected:" + sudokuStart[x, y]);
                    //    }
                    //}
                    antalTal[solution[x, y]] += 1; 
                }
            }

            //for(int ii = 1; ii < 10; ii++) if(antalTal[ii] != 9) validate = false;
            //for(int i = 0; i < 10; i++) if(printOut) Console.Write(" " + antalTal[i]);

            //if(printOut) Console.WriteLine();
            //if(!useposVals) if(printOut) Console.WriteLine("CALCULATED WITHOUT CONCERNING POSIBLE VALUES/CANDIDATES");

            //if(validate==false ){
            //    if(printOut) Console.WriteLine("validate Failure");
            //    //validate failed, set solutions to -1 to indicate this
            //}
            //else if(printOut) Console.WriteLine("validate complete");

            //if(printOut){
                //Console.WriteLine("id:9,7,2=" + candidateList[8, 7, 2]);
                //Console.WriteLine("solutions found/wanted: " + solutionCount + "/" + maxcount);
            //}
        }
	
        /// <summary>
        /// This method searches recursively though the sudoku. 
        /// A recursive call returns, when a state is met, not leading to 
        /// a solution, or the max-amount of allowed steps are met.
        /// <param name="xpos">the current xpos on the sudoku-board to be searched.</param>
        /// <param name="ypos">the current ypos on the sudoku-board to be searched.</param>
        /// <returns>bool - true, if a solution is found in allowed steps.</returns>
        /// </summary>
        private bool solve(int xpos,int ypos){
            //see if max-statestep are met:
            if(statesExpanded > this.maxsteps){
                //if(printOut) Trace.WriteLine("terminate maxstep reached"+statesExpanded);
                hasEndedCalculation = false;
                return false;
            }
            for(int candidate = 1; candidate <= 9; candidate++){
                statesExpanded++;
                if(CanBeThis(xpos, ypos, candidate)){
                    setSolved(xpos, ypos, candidate);
                    int nextx = xpos + 1;
                    int nexty = ypos;
                    if(nextx > 8){ nexty++; nextx=0; }
                    if(nexty > 8){
                        //	solved al way down to last field ;)
                        solutionCount++;
                        //if(printOut) Console.WriteLine("solution nr. "+solutionCount);
                        if(solutionCount<maxcount){
                            //if(printOut) PrintSolution(solution);
                            return false;
                        }
                        return true;
                    }
                    if(solve(nextx,nexty) == true){
                        //hurra solution found:)
                        return true;
                    }
                    else{
                        //solution not found, error here, backtraced to here.
                        //reverts the changes done by this step (backtracking)
                        setSolved(xpos, ypos, sudokuStart[xpos, ypos]);
                    }
				
                }
            }
            backTraceSteps++;
            return false;
        }
	
        /// <summary>
        /// This method is a auxillary-method to the solve-method
        /// <param name="x">current xposition in the sudoku</param>
        /// <param name="y">current yposition in the sudoku</param>
        /// <param name="val">the value, the position (x,y) should be set to.</param>
        /// </summary>
        private void setSolved(int x,int y,int val){
            int startval = sudokuStart[x, y];
            if(startval == 0 || startval == val)
                solution[x, y] = val;
            //else{
                //if(printOut){
                        //Console.WriteLine("in (x,y)" + x + " " + y + " tried to insert +" + val + " but " + startval + " is given> algorithm error");
                //}
            //}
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
        private bool CanBeThis(int x, int y, int candidate){		
            if(sudokuStart[x, y] == candidate){
                return true;
            }
            else if(sudokuStart[x, y] != 0){
                return false;
            }
            else if(useposVals){
                if(candidateList[x, y, candidate] == false){
                    return false;
                }
            }
            //if we have not yet returned, the number is possible and must be tested against
            //sudoku-rules!!!!
            for(int i = 0; i < 9; i++){//yline & xline
                if(solution[x, i] == candidate && i != y){
                    return false;
                }
            }
            for(int i = 0; i < 9; i++){//yline & xline
                if(solution[i, y] == candidate && i != x){
                    return false;
                }
            }
            //box - a bit tricky:)
            int xbox = x / 3;
            int ybox = y / 3;
            for(int i = xbox * 3; i < xbox * 3 + 3; i++){
                for(int i2 = ybox * 3; i2 < ybox * 3 + 3; i2++){
                    if(solution[i, i2] == candidate && i != x && i2 != y) return false;
                }
            }
			
            return true;
        }
	
        ///// <summary>
        ///// This method writes the content of a sudoku to the standard out.
        ///// <param name="sud">the sudoku as an array of integers.</param>
        ///// </summary>
        //private void PrintSolution(int[, ] sud){
        //    for(int x = 0; x < 9; x++){
        //        for(int y = 0; y < 9; y++) Console.Write(" " + sud[y, x]);
        //        Console.WriteLine("");
        //    }
        //}	
    }
}