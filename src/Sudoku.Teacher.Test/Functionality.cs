//import static org.junit.Assert.*;

//import java.awt.Color;

//import javax.swing.JTextField;

//import org.junit.Test;

//import sudoku.controller.*;
//import sudoku.view.*;

///**
// * This class Contains the functional tests.
// * When appropriate, methods through the GUI has been used,
// * as close to the user-input, as considered releveant. 
// * (ie. instead of invoking methods directly in the controller,
// * methods in the GUI -called by the buttons- has been used,
// * to represent user-input).
// */
//public class TestFunctionality extends TestMethods
//{ 
	
//	/** 
//     * Default constructor for test class 
//     */ 
//    public TestFunctionality() 
//    { 
//    } 
//    /** 
//     * Sets up the test fixture. 
//     * 
//     * Called before every test case method. 
//     */ 
//    protected void setUp() 
//    {	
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
//	 * Tests, that the program can receive a sudoku through the GUI, 
//	 * and save it properly internal. 
//	 */
//    [TestMethod]
//    public void testMilestone1_ab1() 
//    {
//    	Controller c=new Controller();
//		GUI g=new GUI(c);

//		//inset numbers through the GUI (by the class FeltComponent, used in the GUI)
//		FeltComponent.removedCandidates("7", 0, 0);
//		FeltComponent.removedCandidates("8", 2, 0);
//		FeltComponent.removedCandidates("6", 0, 1);
//		FeltComponent.removedCandidates("5", 1, 1);
//		FeltComponent.removedCandidates("4", 1, 2);
//		FeltComponent.removedCandidates("4", 5, 1);
//		FeltComponent.removedCandidates("8", 3, 2);
//		FeltComponent.removedCandidates("9", 4, 2);
//		FeltComponent.removedCandidates("6", 5, 2);
		
//		FeltComponent.removedCandidates("6", 6, 6);
//		FeltComponent.removedCandidates("3", 6, 7);
//		FeltComponent.removedCandidates("4", 6, 8);
//		FeltComponent.removedCandidates("5", 5, 8);
//		FeltComponent.removedCandidates("2", 8, 8);
		
//		g.updateAll();
//		//read, what is saved internal in the program, through the controller:
//		Assert.AreEqual(GUI.controller.Field(0,0).Final,7);
//		Assert.AreEqual(GUI.controller.Field(2,0).Final,8);
//		Assert.AreEqual(GUI.controller.Field(0,1).Final,6);
//		Assert.AreEqual(GUI.controller.Field(1,1).Final,5);
//		Assert.AreEqual(GUI.controller.Field(1,2).Final,4);
//		Assert.AreEqual(GUI.controller.Field(5,1).Final,4);
//		Assert.AreEqual(GUI.controller.Field(3,2).Final,8);
//		Assert.AreEqual(GUI.controller.Field(4,2).Final,9);
//		Assert.AreEqual(GUI.controller.Field(5,2).Final,6);
//		Assert.AreEqual(GUI.controller.Field(6,6).Final,6);
//		Assert.AreEqual(GUI.controller.Field(6,7).Final,3);
//		Assert.AreEqual(GUI.controller.Field(6,8).Final,4);
//		Assert.AreEqual(GUI.controller.Field(5,8).Final,5);
//		Assert.AreEqual(GUI.controller.Field(8,8).Final,2);
		
//		g.closeProgram();

//    }
//    /**
//	 * Tests, that the program can receive a sudoku through the GUI.
//	 * Then, examines that the right sudoku is present in the visible gui.
//	 */
//    [TestMethod]
//    public void testMilestone1_ab2() 
//    {
//    	Controller c=new Controller();
//		GUI g=new GUI(c);

//		//inset numbers through the GUI (by the class FeltComponent, used in the GUI)
//		FeltComponent.removedCandidates("7", 0, 0);
//		FeltComponent.removedCandidates("8", 2, 0);
//		FeltComponent.removedCandidates("6", 0, 1);
//		FeltComponent.removedCandidates("5", 1, 1);
//		FeltComponent.removedCandidates("4", 1, 2);
//		FeltComponent.removedCandidates("4", 5, 1);
//		FeltComponent.removedCandidates("8", 3, 2);
//		FeltComponent.removedCandidates("9", 4, 2);
//		FeltComponent.removedCandidates("6", 5, 2);
		
//		FeltComponent.removedCandidates("6", 6, 6);
//		FeltComponent.removedCandidates("3", 6, 7);
//		FeltComponent.removedCandidates("4", 6, 8);
//		FeltComponent.removedCandidates("5", 5, 8);
//		FeltComponent.removedCandidates("2", 8, 8);
		
//		g.updateAll();
//		//read, what is visible in the GUI, by reading the text in the textfields:
//		FeltComponent t1=g.getSudokuBoard().fields[0][0];
//		FeltComponent t2=g.getSudokuBoard().fields[2][0];
//		FeltComponent t3=g.getSudokuBoard().fields[0][1];
//		FeltComponent t4=g.getSudokuBoard().fields[1][1];
//		FeltComponent t5=g.getSudokuBoard().fields[1][2];
//		FeltComponent t6=g.getSudokuBoard().fields[5][1];
//		FeltComponent t7=g.getSudokuBoard().fields[3][2];
//		FeltComponent t8=g.getSudokuBoard().fields[4][2];
//		FeltComponent t9=g.getSudokuBoard().fields[5][2];
		
//		FeltComponent t10=g.getSudokuBoard().fields[6][6];
//		FeltComponent t11=g.getSudokuBoard().fields[6][7];
//		FeltComponent t12=g.getSudokuBoard().fields[6][8];
//		FeltComponent t13=g.getSudokuBoard().fields[5][8];
//		FeltComponent t14=g.getSudokuBoard().fields[8][8];
	
//		Assert.AreEqual(((JTextField)t1.getComponent(0)).getText().trim(),"7");
//		Assert.AreEqual(((JTextField)t2.getComponent(0)).getText().trim(),"8");
//		Assert.AreEqual(((JTextField)t3.getComponent(0)).getText().trim(),"6");
//		Assert.AreEqual(((JTextField)t4.getComponent(0)).getText().trim(),"5");
//		Assert.AreEqual(((JTextField)t5.getComponent(0)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)t6.getComponent(0)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)t7.getComponent(0)).getText().trim(),"8");
//		Assert.AreEqual(((JTextField)t8.getComponent(0)).getText().trim(),"9");
//		Assert.AreEqual(((JTextField)t9.getComponent(0)).getText().trim(),"6");
		
//		Assert.AreEqual(((JTextField)t10.getComponent(0)).getText().trim(),"6");
//		Assert.AreEqual(((JTextField)t11.getComponent(0)).getText().trim(),"3");
//		Assert.AreEqual(((JTextField)t12.getComponent(0)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)t13.getComponent(0)).getText().trim(),"5");
//		Assert.AreEqual(((JTextField)t14.getComponent(0)).getText().trim(),"2");	
		
//		g.closeProgram();

//    }
    
//    /**
//     * If the user tries to input a symbol (or remove candidates) in a field, 
//     * which are not allowed (breaking the sudoku-rules),
//     * then the program rejects the changes to the field.
//     */
//    [TestMethod]
//    public void testMilestone1_c1() 
//    {
//    	//The user may not remove all candidates from a field
//    	Controller c=new Controller();
//		GUI g=new GUI(c);
//		FeltComponent.removedCandidates("", 0, 0);		
//		FeltComponent t=g.getSudokuBoard().fields[0][0];
//		g.updateAll();
//		Assert.AreEqual(((JTextField)t.getComponent(0)).getText().trim(),"1");
//		Assert.AreEqual(((JTextField)t.getComponent(1)).getText().trim(),"2");
//		Assert.AreEqual(((JTextField)t.getComponent(2)).getText().trim(),"3");
//		Assert.AreEqual(((JTextField)t.getComponent(3)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)t.getComponent(4)).getText().trim(),"5");
//		Assert.AreEqual(((JTextField)t.getComponent(5)).getText().trim(),"6");
//		Assert.AreEqual(((JTextField)t.getComponent(6)).getText().trim(),"7");
//		Assert.AreEqual(((JTextField)t.getComponent(7)).getText().trim(),"8");
//		Assert.AreEqual(((JTextField)t.getComponent(8)).getText().trim(),"9");
		
//		//the user may though remove a single candidate
//		FeltComponent.removedCandidates("12345678", 0, 0);		
//		t=g.getSudokuBoard().fields[0][0];
//		g.updateAll();
//		Assert.AreEqual(((JTextField)t.getComponent(0)).getText().trim(),"1");
//		Assert.AreEqual(((JTextField)t.getComponent(1)).getText().trim(),"2");
//		Assert.AreEqual(((JTextField)t.getComponent(2)).getText().trim(),"3");
//		Assert.AreEqual(((JTextField)t.getComponent(3)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)t.getComponent(4)).getText().trim(),"5");
//		Assert.AreEqual(((JTextField)t.getComponent(5)).getText().trim(),"6");
//		Assert.AreEqual(((JTextField)t.getComponent(6)).getText().trim(),"7");
//		Assert.AreEqual(((JTextField)t.getComponent(7)).getText().trim(),"8");
//		Assert.AreEqual(((JTextField)t.getComponent(8)).getText().trim(),"");
		
//		//the user may insert a candidate again
//		FeltComponent.removedCandidates("123456789", 0, 0);		
//		t=g.getSudokuBoard().fields[0][0];
//		g.updateAll();
//		Assert.AreEqual(((JTextField)t.getComponent(0)).getText().trim(),"1");
//		Assert.AreEqual(((JTextField)t.getComponent(1)).getText().trim(),"2");
//		Assert.AreEqual(((JTextField)t.getComponent(2)).getText().trim(),"3");
//		Assert.AreEqual(((JTextField)t.getComponent(3)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)t.getComponent(4)).getText().trim(),"5");
//		Assert.AreEqual(((JTextField)t.getComponent(5)).getText().trim(),"6");
//		Assert.AreEqual(((JTextField)t.getComponent(6)).getText().trim(),"7");
//		Assert.AreEqual(((JTextField)t.getComponent(7)).getText().trim(),"8");
//		Assert.AreEqual(((JTextField)t.getComponent(8)).getText().trim(),"9");
		
//		g.closeProgram();

//    }
    
//    /**
//     * The user mey not remove a candate if there then is no solution.
//     */
//    [TestMethod]
//    public void testMilestone1_c2()
//    {
//		Controller c=new Controller();
//		GUI g=new GUI(c);
//		//input a sudoku
//		FeltComponent.removedCandidates("7", 0, 0);
//		FeltComponent.removedCandidates("8", 2, 0);
//		FeltComponent.removedCandidates("6", 0, 1);
//		FeltComponent.removedCandidates("5", 1, 1);
//		FeltComponent.removedCandidates("4", 1, 2);
//		FeltComponent.removedCandidates("4", 5, 1);
//		FeltComponent.removedCandidates("8", 3, 2);
//		FeltComponent.removedCandidates("9", 4, 2);
//		FeltComponent.removedCandidates("6", 5, 2);
//		FeltComponent.removedCandidates("8", 6, 1);
//		FeltComponent.removedCandidates("3", 6, 2);
//		FeltComponent.removedCandidates("5", 7, 2);
//		FeltComponent.removedCandidates("7", 8, 2);
//		FeltComponent.removedCandidates("1", 0, 4);
//		FeltComponent.removedCandidates("7", 1, 4);
//		FeltComponent.removedCandidates("2", 4, 3);
//		FeltComponent.removedCandidates("7", 5, 3);
//		FeltComponent.removedCandidates("9", 3, 4);
//		FeltComponent.removedCandidates("3", 5, 4);
//		FeltComponent.removedCandidates("5", 3, 5);
//		FeltComponent.removedCandidates("6", 4, 5);		
//		FeltComponent.removedCandidates("4", 7, 4);
//		FeltComponent.removedCandidates("5", 8, 4);
//		FeltComponent.removedCandidates("4", 0, 6);
//		FeltComponent.removedCandidates("2", 1, 6);
//		FeltComponent.removedCandidates("5", 2, 6);
//		FeltComponent.removedCandidates("9", 2, 7);
//		FeltComponent.removedCandidates("3", 3, 6);
//		FeltComponent.removedCandidates("7", 4, 6);
//		FeltComponent.removedCandidates("9", 5, 6);
//		FeltComponent.removedCandidates("1", 3, 7);
//		FeltComponent.removedCandidates("6", 7, 6);
//		FeltComponent.removedCandidates("3", 7, 7);
//		FeltComponent.removedCandidates("4", 8, 7);
//		FeltComponent.removedCandidates("5", 6, 8);
//		FeltComponent.removedCandidates("2", 8, 8);
//		g.updateAll();
		
//		/*
//		 * from this sudoku, only a "2" can be placed in field 
//		 * (fieldnumber horizontal, fieldnumber vertical)=(1,3), to lead to
//		 * the solution 
//		 */ 

//		//placing another symbol will be rejected
//		FeltComponent t=g.getSudokuBoard().fields[0][2];
//		FeltComponent.removedCandidates("3", 0, 2);
//		g.updateAll();
//		Assert.AreEqual(((JTextField)t.getComponent(0)).getText().trim(),"1");
//		Assert.AreEqual(((JTextField)t.getComponent(1)).getText().trim(),"2");
//		Assert.AreEqual(((JTextField)t.getComponent(2)).getText().trim(),"3");
//		Assert.AreEqual(((JTextField)t.getComponent(3)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)t.getComponent(4)).getText().trim(),"5");
//		Assert.AreEqual(((JTextField)t.getComponent(5)).getText().trim(),"6");
//		Assert.AreEqual(((JTextField)t.getComponent(6)).getText().trim(),"7");
//		Assert.AreEqual(((JTextField)t.getComponent(7)).getText().trim(),"8");
//		Assert.AreEqual(((JTextField)t.getComponent(8)).getText().trim(),"9");		
//		//removing "2" as a candidate will be rejected
//		FeltComponent.removedCandidates("1345", 0, 2);
//		g.updateAll();
//		Assert.AreEqual(((JTextField)t.getComponent(0)).getText().trim(),"1");
//		Assert.AreEqual(((JTextField)t.getComponent(1)).getText().trim(),"2");
//		Assert.AreEqual(((JTextField)t.getComponent(2)).getText().trim(),"3");
//		Assert.AreEqual(((JTextField)t.getComponent(3)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)t.getComponent(4)).getText().trim(),"5");
//		Assert.AreEqual(((JTextField)t.getComponent(5)).getText().trim(),"6");
//		Assert.AreEqual(((JTextField)t.getComponent(6)).getText().trim(),"7");
//		Assert.AreEqual(((JTextField)t.getComponent(7)).getText().trim(),"8");
//		Assert.AreEqual(((JTextField)t.getComponent(8)).getText().trim(),"9");		
//		//placing 2 will be accepted
//		FeltComponent.removedCandidates("2", 0, 2);
//		g.updateAll();
//		Assert.AreEqual(((JTextField)t.getComponent(0)).getText().trim(),"2");
		
//		g.closeProgram();

//    }
    
//    /**
//     * Tests, that after the program have used a tactic on a
//     * valid sudoku, the sudoku is still valid.
//     */
//    [TestMethod]
//    public void testMilestone1_d1()
//    {
//		Controller c=new Controller();
//		GUI g=new GUI(c);
//		//input a sudoku
//		FeltComponent.removedCandidates("7", 0, 0);
//		FeltComponent.removedCandidates("8", 2, 0);
//		FeltComponent.removedCandidates("6", 0, 1);
//		FeltComponent.removedCandidates("5", 1, 1);
//		FeltComponent.removedCandidates("4", 1, 2);
//		FeltComponent.removedCandidates("4", 5, 1);
//		FeltComponent.removedCandidates("8", 3, 2);
//		FeltComponent.removedCandidates("9", 4, 2);
//		FeltComponent.removedCandidates("6", 5, 2);
//		FeltComponent.removedCandidates("8", 6, 1);
//		FeltComponent.removedCandidates("3", 6, 2);
//		FeltComponent.removedCandidates("5", 7, 2);
//		FeltComponent.removedCandidates("7", 8, 2);
//		FeltComponent.removedCandidates("1", 0, 4);
//		FeltComponent.removedCandidates("7", 1, 4);
//		FeltComponent.removedCandidates("2", 4, 3);
//		FeltComponent.removedCandidates("7", 5, 3);
//		FeltComponent.removedCandidates("9", 3, 4);
//		FeltComponent.removedCandidates("3", 5, 4);
//		FeltComponent.removedCandidates("5", 3, 5);
//		FeltComponent.removedCandidates("6", 4, 5);		
//		FeltComponent.removedCandidates("4", 7, 4);
//		FeltComponent.removedCandidates("5", 8, 4);
//		FeltComponent.removedCandidates("4", 0, 6);
//		FeltComponent.removedCandidates("2", 1, 6);
//		FeltComponent.removedCandidates("5", 2, 6);
//		FeltComponent.removedCandidates("9", 2, 7);
//		FeltComponent.removedCandidates("3", 3, 6);
//		FeltComponent.removedCandidates("7", 4, 6);
//		FeltComponent.removedCandidates("9", 5, 6);
//		FeltComponent.removedCandidates("1", 3, 7);
//		FeltComponent.removedCandidates("6", 7, 6);
//		FeltComponent.removedCandidates("3", 7, 7);
//		FeltComponent.removedCandidates("4", 8, 7);
//		FeltComponent.removedCandidates("5", 6, 8);
//		FeltComponent.removedCandidates("2", 8, 8);
//		g.updateAll();
//		g.applyOneTacticAction();
//		Assert.AreEqual(c.validateSudoku(),true);
//		g.closeProgram();
//    }
    
//    /**
//     * This test examin, that the program can correctly color 
//     * the fields and candidates, after the "ApplyTactic" 
//     * functionality is used.
//     */
//    [TestMethod]
//    public void testMilestone1e_correctColoring() 
//    {

//    	GUI g;
//	    Controller c=new Controller();
//		g=new GUI(c);
//	    String file="Data/Test8.3.before.sud";
//	    c.LoadSudoku(file);
//	    g.updateAll();
//	    g.applyOneTacticAction();
//	    //check that all color are as assumed:
//	    Color yellow=new Color(255,230,0);
//	    Color purple=new Color(200,100,200);
//	    Color red=new Color(200,100,100);
//	    //the fields color (by looking at a field-colored candidate):
//	    Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][0].
//	    		getComponent(0)).getBackground().toString(),yellow.toString());
//	    Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][1].
//	    		getComponent(0)).getBackground().toString(),yellow.toString());
//	    Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][2].
//	    		getComponent(0)).getBackground().toString(),yellow.toString());
//	    Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][3].
//	    		getComponent(0)).getBackground().toString(),yellow.toString());
//	    Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][4].
//	    		getComponent(0)).getBackground().toString(),yellow.toString());
//	    Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][5].
//	    		getComponent(0)).getBackground().toString(),yellow.toString());
//	    Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][6].
//	    		getComponent(0)).getBackground().toString(),yellow.toString());
//	    Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][7].
//	    		getComponent(0)).getBackground().toString(),yellow.toString());
//	    //the candidate color (helper-colored)
//	    Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][0].
//	    		getComponent(5)).getBackground().toString(),purple.toString());
//	    Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][0].
//	    		getComponent(5)).getBackground().toString(),purple.toString());
//	    Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][2].
//	    		getComponent(5)).getBackground().toString(),purple.toString());
//	    Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][2].
//	    		getComponent(5)).getBackground().toString(),purple.toString());
		
//	    Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][5].
//	    		getComponent(5)).getBackground().toString(),red.toString());
	    
//	    //close the GUI g.
//	    g.closeProgram();
//    }
    
    
//    /**
//     * Milestone 2a - solve an easy sudoku.
//     * The program returns a solution to the sudoku, when the command "complete solve"
//     * is wanted, and the input-sudoku is valid, and only has one solution
//     */
//    [TestMethod]
//    public void testMilestone2a() 
//    {
//    	Controller c=new Controller();
//		GUI g=new GUI(c);
//		//input a sudoku
//    	FeltComponent.removedCandidates("7", 0, 0);
//		FeltComponent.removedCandidates("8", 2, 0);
//		FeltComponent.removedCandidates("6", 0, 1);
//		FeltComponent.removedCandidates("5", 1, 1);
//		FeltComponent.removedCandidates("4", 1, 2);
//		FeltComponent.removedCandidates("4", 5, 1);
//		FeltComponent.removedCandidates("8", 3, 2);
//		FeltComponent.removedCandidates("9", 4, 2);
//		FeltComponent.removedCandidates("6", 5, 2);
//		FeltComponent.removedCandidates("8", 6, 1);
//		FeltComponent.removedCandidates("3", 6, 2);
//		FeltComponent.removedCandidates("5", 7, 2);
//		FeltComponent.removedCandidates("7", 8, 2);
//		FeltComponent.removedCandidates("1", 0, 4);
//		FeltComponent.removedCandidates("7", 1, 4);
//		FeltComponent.removedCandidates("2", 4, 3);
//		FeltComponent.removedCandidates("7", 5, 3);
//		FeltComponent.removedCandidates("9", 3, 4);
//		FeltComponent.removedCandidates("3", 5, 4);
//		FeltComponent.removedCandidates("5", 3, 5);
//		FeltComponent.removedCandidates("6", 4, 5);		
//		FeltComponent.removedCandidates("4", 7, 4);
//		FeltComponent.removedCandidates("5", 8, 4);
//		FeltComponent.removedCandidates("4", 0, 6);
//		FeltComponent.removedCandidates("2", 1, 6);
//		FeltComponent.removedCandidates("5", 2, 6);
//		FeltComponent.removedCandidates("9", 2, 7);
//		FeltComponent.removedCandidates("3", 3, 6);
//		FeltComponent.removedCandidates("7", 4, 6);
//		FeltComponent.removedCandidates("9", 5, 6);
//		FeltComponent.removedCandidates("1", 3, 7);
//		FeltComponent.removedCandidates("6", 7, 6);
//		FeltComponent.removedCandidates("3", 7, 7);
//		FeltComponent.removedCandidates("4", 8, 7);
//		FeltComponent.removedCandidates("5", 6, 8);
//		FeltComponent.removedCandidates("2", 8, 8);
//		g.updateAll();
//		//solve the sudoku, by callinig the solve-buttons method
//		g.solveGameBoardAction();
		
//		//controll, that the valid solution is shown in the GUI
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[0][0].getComponent(0)).getText().trim(),"7");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[1][0].getComponent(0)).getText().trim(),"9");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[2][0].getComponent(0)).getText().trim(),"8");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[3][0].getComponent(0)).getText().trim(),"2");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[4][0].getComponent(0)).getText().trim(),"3");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][0].getComponent(0)).getText().trim(),"5");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[6][0].getComponent(0)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[7][0].getComponent(0)).getText().trim(),"1");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[8][0].getComponent(0)).getText().trim(),"6");
		
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[0][1].getComponent(0)).getText().trim(),"6");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[1][1].getComponent(0)).getText().trim(),"5");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[2][1].getComponent(0)).getText().trim(),"3");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[3][1].getComponent(0)).getText().trim(),"7");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[4][1].getComponent(0)).getText().trim(),"1");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][1].getComponent(0)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[6][1].getComponent(0)).getText().trim(),"8");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[7][1].getComponent(0)).getText().trim(),"2");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[8][1].getComponent(0)).getText().trim(),"9");
		
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[0][2].getComponent(0)).getText().trim(),"2");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[1][2].getComponent(0)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[2][2].getComponent(0)).getText().trim(),"1");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[3][2].getComponent(0)).getText().trim(),"8");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[4][2].getComponent(0)).getText().trim(),"9");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][2].getComponent(0)).getText().trim(),"6");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[6][2].getComponent(0)).getText().trim(),"3");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[7][2].getComponent(0)).getText().trim(),"5");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[8][2].getComponent(0)).getText().trim(),"7");
		
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[0][3].getComponent(0)).getText().trim(),"5");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[1][3].getComponent(0)).getText().trim(),"3");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[2][3].getComponent(0)).getText().trim(),"6");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[3][3].getComponent(0)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[4][3].getComponent(0)).getText().trim(),"2");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][3].getComponent(0)).getText().trim(),"7");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[6][3].getComponent(0)).getText().trim(),"9");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[7][3].getComponent(0)).getText().trim(),"8");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[8][3].getComponent(0)).getText().trim(),"1");

//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[0][4].getComponent(0)).getText().trim(),"1");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[1][4].getComponent(0)).getText().trim(),"7");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[2][4].getComponent(0)).getText().trim(),"2");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[3][4].getComponent(0)).getText().trim(),"9");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[4][4].getComponent(0)).getText().trim(),"8");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][4].getComponent(0)).getText().trim(),"3");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[6][4].getComponent(0)).getText().trim(),"6");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[7][4].getComponent(0)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[8][4].getComponent(0)).getText().trim(),"5");
		
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[0][5].getComponent(0)).getText().trim(),"9");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[1][5].getComponent(0)).getText().trim(),"8");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[2][5].getComponent(0)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[3][5].getComponent(0)).getText().trim(),"5");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[4][5].getComponent(0)).getText().trim(),"6");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][5].getComponent(0)).getText().trim(),"1");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[6][5].getComponent(0)).getText().trim(),"2");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[7][5].getComponent(0)).getText().trim(),"7");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[8][5].getComponent(0)).getText().trim(),"3");
		
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[0][6].getComponent(0)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[1][6].getComponent(0)).getText().trim(),"2");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[2][6].getComponent(0)).getText().trim(),"5");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[3][6].getComponent(0)).getText().trim(),"3");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[4][6].getComponent(0)).getText().trim(),"7");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][6].getComponent(0)).getText().trim(),"9");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[6][6].getComponent(0)).getText().trim(),"1");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[7][6].getComponent(0)).getText().trim(),"6");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[8][6].getComponent(0)).getText().trim(),"8");
		
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[0][7].getComponent(0)).getText().trim(),"8");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[1][7].getComponent(0)).getText().trim(),"6");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[2][7].getComponent(0)).getText().trim(),"9");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[3][7].getComponent(0)).getText().trim(),"1");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[4][7].getComponent(0)).getText().trim(),"5");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][7].getComponent(0)).getText().trim(),"2");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[6][7].getComponent(0)).getText().trim(),"7");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[7][7].getComponent(0)).getText().trim(),"3");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[8][7].getComponent(0)).getText().trim(),"4");
		
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[0][8].getComponent(0)).getText().trim(),"3");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[1][8].getComponent(0)).getText().trim(),"1");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[2][8].getComponent(0)).getText().trim(),"7");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[3][8].getComponent(0)).getText().trim(),"6");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[4][8].getComponent(0)).getText().trim(),"4");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[5][8].getComponent(0)).getText().trim(),"8");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[6][8].getComponent(0)).getText().trim(),"5");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[7][8].getComponent(0)).getText().trim(),"9");
//		Assert.AreEqual(((JTextField)g.getSudokuBoard().fields[8][8].getComponent(0)).getText().trim(),"2");

//		g.closeProgram();

//    } 
    
//    /**
//     * Milestone 3: test the dificulty-rating
//     * The test works, if it can rate 15 of 20 sudoku's different
//     */
//    [TestMethod]
//    public void testMilestone3_rating() 
//    {
    	
//    	//keep track of different sudoku
//    	int solvedpieces=0;
//    	var ratings=new int[20];
//    	GUI g;
//    	//iterate through the 20 sudoku
//    	for(int it=0;it<20;it++){
//	    	Controller c=new Controller();
//			g=new GUI(c);
//	    	String file="Data/newspaper"+(it+1)+".sud";
//	    	//load a sudoku
//	    	c.LoadSudoku(file);
//	    	//rate the sudoku:
//	    		ratings[it]=c.getDifficultyRating();
//    			bool unik=true;
//	    		for(int l=0;l<it;l++){
//	    			if(ratings[l]==ratings[it]){
//		    			unik=false;
//		    		}
//	    		}
//	    		if(unik==true){
//	    			solvedpieces++;
//	    		}
//	    		g.closeProgram();
//	    	}
//	    	//assert equal, that the program has rated at least 15 different.
//	    	Assert.AreEqual(true, (solvedpieces>=15));
//    }
    
//    /**
//     * Milestone 4: solve a lot of sudoku's
//     * The test works, if it can solve 19 of 20 sudoku's
//     */
//    [TestMethod]
//    public void testMilestone4() 
//    {   	
//    	//keep track of solved sudoku
//    	int solvedpieces=0;
//    	GUI g;
//    	//iterate through the 20 sudoku
//    	for(int it=0;it<20;it++){
//	    	Controller c=new Controller();
//			g=new GUI(c);
//	    	String file="Data/newspaper"+(it+1)+".sud";
//	    	//load a sudoku
//	    	c.LoadSudoku(file);
//	    	//solve the sudoku:
//	    		g.solveGameBoardAction();
//	    		if(c.validateSudoku()){
//	    			solvedpieces++;
//	    		}
//	    		g.closeProgram();
//	    	}
//	    	//assert equal, that the program has solved at least 19 sudoku.
//	    	Assert.AreEqual(true, (solvedpieces>=19));
//    }
    

    
    
//} 
