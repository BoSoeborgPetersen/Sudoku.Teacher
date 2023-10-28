//import sudoku.controller.*;
//import sudoku.model.*;

///** 
// * The test class to ConstraintGraphSearch. 
// */ 
//public class TestConstraintGraphSearch extends junit.framework.TestCase 
//{ 
	
//	Field[][] sudoku;
//	final long MAXSTEPS=1000000000;
//    /** 
//     * Default constructor for test class 
//     */ 
//    public TestConstraintGraphSearch() 
//    { 
//    } 
//    /** 
//     * Sets up the test fixture. 
//     * 
//     * Called before every test case method. 
//     */ 
//    protected void setUp() 
//    { 
//    	sudoku=new Field[9][9];
//    	for(int x=0;x<9;x++)
//    		for(int y=0;y<9;y++){
//    			Field f=new Field(null,x,y);
//    			sudoku[x][y]=f;
//    		}
    	
//    	sudoku[0][0].setFinalValue(3);
//    	sudoku[0][0].setSolved(true);
//    	sudoku[1][0].setFinalValue(4);
//    	sudoku[1][0].setSolved(true);
    	
    	
//    	sudoku[1][2].setFinalValue(6);
//    	sudoku[1][2].setSolved(true);
//    	sudoku[2][2].setFinalValue(8);
//    	sudoku[2][2].setSolved(true);
    	
//    	sudoku[3][0].setFinalValue(6);
//    	sudoku[3][0].setSolved(true);
//    	sudoku[3][1].setFinalValue(3);
//    	sudoku[3][1].setSolved(true);
//    	sudoku[5][2].setFinalValue(2);
//    	sudoku[5][2].setSolved(true);
    	
//    	sudoku[7][1].setFinalValue(9);
//    	sudoku[7][1].setSolved(true);
//    	sudoku[6][2].setFinalValue(3);
//    	sudoku[6][2].setSolved(true);
    	
    	
//    	sudoku[0][3].setFinalValue(9);
//    	sudoku[0][3].setSolved(true);
//    	sudoku[2][3].setFinalValue(1);
//    	sudoku[2][3].setSolved(true);
//    	sudoku[1][4].setFinalValue(5);
//    	sudoku[1][4].setSolved(true);
//    	sudoku[1][5].setFinalValue(7);
//    	sudoku[1][5].setSolved(true);
//    	sudoku[3][4].setFinalValue(1);
//    	sudoku[3][4].setSolved(true);
//    	sudoku[5][4].setFinalValue(6);
//    	sudoku[5][4].setSolved(true);
    	
//    	sudoku[7][3].setFinalValue(6);
//    	sudoku[7][3].setSolved(true);
//    	sudoku[7][4].setFinalValue(3);
//    	sudoku[7][4].setSolved(true);
//    	sudoku[6][5].setFinalValue(8);
//    	sudoku[6][5].setSolved(true);
//    	sudoku[8][5].setFinalValue(1);
//    	sudoku[8][5].setSolved(true);
    	
//    	sudoku[2][6].setFinalValue(2);
//    	sudoku[2][6].setSolved(true);
//    	sudoku[1][7].setFinalValue(8);
//    	sudoku[1][7].setSolved(true);
    	
//    	sudoku[3][6].setFinalValue(5);
//    	sudoku[3][6].setSolved(true);
//    	sudoku[5][7].setFinalValue(9);
//    	sudoku[5][7].setSolved(true); 
//    	sudoku[5][8].setFinalValue(3);
//    	sudoku[5][8].setSolved(true);
    	
//    	sudoku[6][6].setFinalValue(9);
//    	sudoku[6][6].setSolved(true);
//    	sudoku[7][6].setFinalValue(4);
//    	sudoku[7][6].setSolved(true);
//    	sudoku[7][8].setFinalValue(5);
//    	sudoku[7][8].setSolved(true);
//    	sudoku[8][8].setFinalValue(8);
//    	sudoku[8][8].setSolved(true);
    	
//    } 
//    /** 
//     * Tears down the test fixture. 
//     * 
//     * Called after every test case method. 
//     */ 
//    protected void tearDown() 
//    { 
//    } 
	
//	/**
//	 * Tests, that the search can locate sulution
//	 */
//    public void testPossitiveFindSolution() 
//    {	
//    	ConstraintGraphSearch t; 
    	
//    	//positive search for one, find one solution 
//    	t=new ConstraintGraphSearch(sudoku,true,false,1,MAXSTEPS);
//    	assertEquals(1, t.solutionsCounted());
//    } 
    
//	/**
//	 * Tests, that the search can locate a single sulution
//	 */
//    public void testFindOnlyOneSolution() 
//    { 
//    	ConstraintGraphSearch t;
//    	//search for two, find the only one 
//    	t=new ConstraintGraphSearch(sudoku,true,false,2,MAXSTEPS);
//    	assertEquals(1, t.solutionsCounted());
    	
    	
//    } 
    
//	/**
//	 * Tests, that the search can locate multiple sulutions
//	 */
//    public void testCFindMultipleSolutions() 
//    { 
//    	ConstraintGraphSearch t;
//    	//positive search for one, find one solution
//    	sudoku[0][0].setSolved(false);
//    	sudoku[3][6].setSolved(false);//sudokuen har nu 19 l�sninger!
//    	t=new ConstraintGraphSearch(sudoku,true,false,10,MAXSTEPS);
//    	//find 10 l�sninger.
//    	assertEquals(10, t.solutionsCounted());
//    	//System.out.println(t.solutionsCounted());
//    } 

//	/**
//	 * Tests, that the search can use candidatelists
//	 */
//    public void testCUseCandidateList() 
//    {
//    	sudoku=new Field[9][9];
//    	for(int x=0;x<9;x++)
//    		for(int y=0;y<9;y++){
//    			Field f=new Field(null,x,y);
//    			sudoku[x][y]=f;
//    		}
    	
//    	ConstraintGraphSearch t;
    	
//    	//remove one possible candidate at a time from [0][0]
//    	t=new ConstraintGraphSearch(sudoku,true,false,1,MAXSTEPS);
//    	int[][] s=t.getSolution();
//    	assertEquals(1, s[0][0]);
//    	sudoku[0][0].setPossibleValue(1, false);
//    	t=new ConstraintGraphSearch(sudoku,true,false,10,MAXSTEPS);
//    	s=t.getSolution();
//    	assertEquals(2, s[0][0]);
//    	sudoku[0][0].setPossibleValue(2, false);
//    	t=new ConstraintGraphSearch(sudoku,true,false,10,MAXSTEPS);
//    	s=t.getSolution();
//    	assertEquals(3, s[0][0]);
//    	sudoku[0][0].setPossibleValue(3, false);
//    	t=new ConstraintGraphSearch(sudoku,true,false,10,MAXSTEPS);
//    	s=t.getSolution();
//    	assertEquals(4, s[0][0]);
//    	sudoku[0][0].setPossibleValue(4, false);
//    	t=new ConstraintGraphSearch(sudoku,true,false,10,MAXSTEPS);
//    	s=t.getSolution();
//    	assertEquals(5, s[0][0]);
//    	sudoku[0][0].setPossibleValue(5, false);
//    	t=new ConstraintGraphSearch(sudoku,true,false,10,MAXSTEPS);
//    	s=t.getSolution();
//    	assertEquals(6, s[0][0]);
//    	sudoku[0][0].setPossibleValue(6, false);
//    	t=new ConstraintGraphSearch(sudoku,true,false,10,MAXSTEPS);
//    	s=t.getSolution();
//    	assertEquals(7, s[0][0]);
//    	sudoku[0][0].setPossibleValue(7, false);
//    	t=new ConstraintGraphSearch(sudoku,true,false,10,MAXSTEPS);
//    	s=t.getSolution();
//    	assertEquals(8, s[0][0]);
//    	sudoku[0][0].setPossibleValue(8, false);
//    	t=new ConstraintGraphSearch(sudoku,true,false,10,MAXSTEPS);
//    	s=t.getSolution();
//    	assertEquals(9, s[0][0]);
    	
//    	//candidatelist is empty, no solution
//    	sudoku[0][0].setPossibleValue(9, false);
//    	t=new ConstraintGraphSearch(sudoku,true,false,10,MAXSTEPS);
//    	s=t.getSolution();
//    	assertEquals(0,t.solutionsCounted());
    	
//    	//open up for candidate 4:
//    	sudoku[0][0].setPossibleValue(4, true);
//    	t=new ConstraintGraphSearch(sudoku,true,false,10,MAXSTEPS);
//    	s=t.getSolution();
//    	assertEquals(4, s[0][0]);
    	
//    }
//}