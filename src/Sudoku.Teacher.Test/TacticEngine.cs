//import static org.junit.Assert.*;

//import java.util.ArrayList;
//import java.util.List;

//import sudoku.model.GameBoard;

//import org.junit.After;
//import org.junit.Before;
//import org.junit.Test;

//import sudoku.controller.Controller;
//import sudoku.controller.TacticEngine;
//import sudoku.controller.ValidateEngine;

///**
// * Test of the TacticEngine class.
// */
//public class TestTacticEngine extends TestMethods{
//	//Variable for holding the TacticEngine to be tested.
//	TacticEngine theTacticEngine = new TacticEngine(new ValidateEngine());
//	//Variable for holding the GameBoard to be used in the tests.
//	GameBoard oneGameBoard;

//	/**
//	 * Creates a new instance of the GameBoard class and sets the variable to it, 
//	 * before each test is run.
//	 */
//	@Before
//	public void setUp() {
//		oneGameBoard = new GameBoard(true);
//	}

//	/**
//	 * Sets the variable for holding the GameBoard to null, after each class, 
//	 * to make sure the same GameBoard is not used in two tests.
//	 */
//	@After
//	public void tearDown() {
//		oneGameBoard = null;
//	}
	
//	/**
//	 * Tests that the number of tactics returned by the TacticEngine is positive.
//	 */
//	@Test
//	public void getNumberOfTactics(){
//		assertTrue(theTacticEngine.getNumberOfTactics() > 0);
//	}

	
//	/**
//	 * Tests that the TacticEngines method, for counting the number of times, 
//	 * each tactic is used to solve a Sudoku, is correct by comparing it to a manual count.
//	 */
//	@Test
//	public void getTacticsCount(){
//		int[] compareCount = new int[]{36, 46, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0};
		
//		//Fill oneGameBoard.
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/Test18.2.before.sud");
//		while(theTacticEngine.applyTactic(oneGameBoard)){};
		
//		int[] testCount = theTacticEngine.getTacticsCount();
		
//		assertTrue(compareArrays(compareCount, testCount));
//	}
	
//	/**
//	 * Tests the method for telling whether or not their is still a applicable tactic, 
//	 * by using a ValidateEngine to keep track of when the GameBoard is solved.
//	 */
//	@Test
//	public void hasApplicableTactic(){
//		ValidateEngine oneValidateEngine = new ValidateEngine();
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/Test6.2.before.sud");
		
//		while(!oneValidateEngine.validateFinishedGameBoard(oneGameBoard)){
//			theTacticEngine.applyTactic(oneGameBoard);
//			assertTrue(theTacticEngine.hasApplicableTactic());
//		}
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertFalse(theTacticEngine.hasApplicableTactic());
//	}
	
//	/**
//	 * Tests the method for reseting the count of the number of times each tactic is used, 
//	 * by comparing the count to an empty count after a GameBoard is first solved, 
//	 * and the method is then executed.
//	 */
//	@Test
//	public void resetTacticsCount(){
//		int[] compareCount = new int[]{0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0};
		
//		//Fill oneGameBoard.
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/Test18.2.before.sud");
//		while(theTacticEngine.applyTactic(oneGameBoard)){};
		
//		theTacticEngine.resetTacticsCount();
		
//		int[] testCount = theTacticEngine.getTacticsCount();
		
//		assertTrue(compareArrays(compareCount, testCount));
//	}
	
//	/**
//	 * Tests the methods for returning the name and number of the current tactic, 
//	 * in each step of the solving of a Sudoku, by comparing the tactics used, 
//	 * to a manually written list.
//	 */
//	@Test
//	public void getTacticCount_getCurrentTacticName(){
//		List<Integer> compareTrace = new ArrayList<Integer>();
		
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(3);
//		compareTrace.add(3);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(3);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(3);
//		compareTrace.add(1);
//		compareTrace.add(3);
//		compareTrace.add(1);
//		compareTrace.add(3);
//		compareTrace.add(1);
//		compareTrace.add(3);
//		compareTrace.add(1);
//		compareTrace.add(3);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(1);
//		compareTrace.add(2);
//		compareTrace.add(2);
//		compareTrace.add(2);
//		compareTrace.add(2);
//		compareTrace.add(2);
//		compareTrace.add(2);
//		compareTrace.add(2);
//		compareTrace.add(20);
		
//		//Fill oneGameBoard.
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/Test1.1.before.sud");
//		int i = 0;
//		while(theTacticEngine.applyTactic(oneGameBoard)){
//			if(theTacticEngine.getTacticCount() != 0){
//				assertTrue(compareTrace.get(i) == theTacticEngine.getTacticCount());
//				assertTrue(theTacticEngine.getTacticName(compareTrace.get(i)) == theTacticEngine.getCurrentTacticName());
//				i++;
//			}
//		}
//	}
	
//	/**
//	 * Tests the method for returning the last state of the GameBoard, changing the state of the current tactic, 
//	 * and count of the number of times each tactic have been used, to the last state. 
//	 * This is done by counting the tactics used to solve a GameBoard, then going trough half of these steps, 
//	 * using a tactic each time, and saving the last state of GameBoard, current tactic and count, 
//	 * then calling the method and checking it against the last states of the GameBoard, current tactic and count. 
//	 * Then reverting the state of the GameBoard, current tactic and count, as much as possible, 
//	 * and comparing them to the beginning states of the GameBoard, current tactic and count.
//	 */
//	@Test
//	public void getLastGameBoard(){
		
//		Controller oneController = new Controller();
//		oneController.loadSudoku("src/test/resources/Test13.2.before.sud");
//		int tacticsUsed = 0;
//		for(int i : oneController.getSolvedTacticsCount()){
//			tacticsUsed += i;
//		}
		
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/Test13.2.before.sud");
//		GameBoard lastGameBoard = null;
//		int lastTacticCount = 0;
//		int[] lastTacticsCount = null;
//		for(int i = 0; i <= Math.floor(tacticsUsed / 2); i++){
//			if(i == Math.floor(tacticsUsed / 2)){ lastGameBoard = oneGameBoard.copy(); }
//			if(i == Math.floor(tacticsUsed / 2)){ lastTacticCount = theTacticEngine.getTacticCount(); }
//			if(i == Math.floor(tacticsUsed / 2)){ lastTacticsCount = theTacticEngine.getTacticsCount(); }
//			theTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		assertTrue(compareGameBoards(theTacticEngine.getLastGameBoard(), lastGameBoard));
//		assertTrue(theTacticEngine.getTacticCount() == lastTacticCount);
//		assertTrue(compareArrays(theTacticEngine.getTacticsCount(), lastTacticsCount));
		
//		GameBoard tempGameBoard = theTacticEngine.getLastGameBoard();
//		while(tempGameBoard != null){
//			tempGameBoard = theTacticEngine.getLastGameBoard();
//			if(tempGameBoard != null){
//				oneGameBoard = tempGameBoard;
//			}
//		}
		
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test13.2.before.sud");		
//		assertTrue(compareGameBoards(oneGameBoard, twoGameBoard));
//		assertTrue(theTacticEngine.getTacticCount() == 0);
//		assertTrue(compareArrays(theTacticEngine.getTacticsCount(), new int[]{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0}));
//	}
	
//	/**
//	 * Tests that the name returned for each tactic number, is a nonempty string.
//	 */
//	@Test
//	public void getTacticName(){
//		for(int i = 1; i <= theTacticEngine.getNumberOfTactics(); i++){
//			assertTrue(theTacticEngine.getTacticName(i) != "");
//		}
//	}

//	/**
//	 * Tests the method for applying the lowest tactic, which will give result, by checking that the correct tactics are used, 
//	 * in the correct order, by comparing the method to a manual runing count of the number of times each tactic is used.
//	 */
//	@Test
//	public void applyTactic(){
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/Test18.2.before.sud");
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{2, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{2, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{3, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{3, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{4, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{4, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{5, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{6, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{6, 5, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{6, 5, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{7, 5, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{7, 5, 3, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{7, 5, 4, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{7, 5, 5, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{7, 5, 6, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{7, 5, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{8, 5, 7, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{8, 5, 8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{9, 5, 8, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{9, 5, 8, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{9, 5, 8, 0, 0, 0, 1, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{9, 5, 8, 0, 0, 0, 1, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 0, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{9, 5, 8, 0, 0, 0, 1, 0, 0, 2, 0, 0, 0, 0, 0, 0, 0, 1, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{9, 5, 8, 0, 0, 0, 1, 0, 0, 3, 0, 0, 0, 0, 0, 0, 0, 1, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{9, 5, 8, 0, 0, 0, 1, 0, 0, 3, 0, 0, 0, 0, 0, 0, 0, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{9, 5, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 0, 0, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{9, 5, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 0, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{9, 5, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{9, 6, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{10, 6, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{10, 7, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{11, 7, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{11, 8, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{12, 8, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{12, 9, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{13, 9, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{13, 10, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{14, 10, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{14, 11, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{15, 11, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{15, 12, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{15, 13, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{16, 13, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{16, 14, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{17, 14, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{17, 15, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{18, 15, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{18, 16, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{19, 16, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{19, 17, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{20, 17, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{20, 18, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{21, 18, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{21, 19, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{22, 19, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{22, 20, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{23, 20, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{23, 21, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{24, 21, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{24, 22, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{25, 22, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{25, 23, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{25, 24, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{26, 24, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{26, 25, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{27, 25, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{27, 26, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{28, 26, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{28, 27, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{28, 28, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{29, 28, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{29, 29, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{30, 29, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{30, 30, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{31, 30, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{31, 31, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{32, 31, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{32, 32, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{33, 32, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{33, 33, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{34, 33, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{34, 34, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{34, 35, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{34, 36, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{34, 37, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{34, 38, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{34, 39, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{35, 39, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{35, 40, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{36, 40, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{36, 41, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{36, 42, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{36, 43, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{36, 44, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{36, 45, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
		
//		theTacticEngine.applyTactic(oneGameBoard);
//		theTacticEngine.applyTactic(oneGameBoard);
//		assertTrue(compareArrays(new int[]{36, 46, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0}, theTacticEngine.getTacticsCount()));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic1(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test1.1.before.sud");
		
//		assertTrue(theTacticEngine.tactic1(oneGameBoard));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test1.1.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic1count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test1.1.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test1.1.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic1trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test1.1.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test1.1.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic2once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test2.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic2(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test2.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic2all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test2.2.before.sud");
		
//		do{
//			theTacticEngine.tactic1(oneGameBoard);
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test2.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic2color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test2.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic2(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test2.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic2count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test2.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test2.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic2trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test2.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test2.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic3once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test3.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic3(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test3.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic3all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test3.2.before.sud");
		
//		do{
//			do{
//				theTacticEngine.tactic1(oneGameBoard);
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic3(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test3.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic3color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test3.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic3(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test3.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic3count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test3.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test3.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic3trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test3.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test3.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic4once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test4.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic4(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test4.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic4all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test4.2.before.sud");
		
//		do{
//			do{
//				theTacticEngine.tactic1(oneGameBoard);
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic4(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test4.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic4color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test4.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic4(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test4.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic4count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test4.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test4.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic4trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test4.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test4.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic5once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test5.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic5(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test5.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic5all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test5.2.before.sud");
		
//		do{
//			do{
//				theTacticEngine.tactic1(oneGameBoard);
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic5(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test5.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic5color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test5.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic5(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test5.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic5count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test5.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test5.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic5trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test5.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test5.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic6once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test6.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic6(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test6.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic6all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test6.2.before.sud");
		
//		do{
//			do{
//				theTacticEngine.tactic1(oneGameBoard);
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic6(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test6.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic6color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test6.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic6(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test6.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic6count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test6.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test6.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic6trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test6.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test6.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic7once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test7.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic7(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test7.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic7all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test7.2.before.sud");
		
//		do{
//			do{
//				theTacticEngine.tactic1(oneGameBoard);
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic7(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test7.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic7color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test7.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic7(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test7.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic7count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test7.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test7.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic7trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test7.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test7.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic8once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test8.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic8(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test8.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic8all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test8.2.before.sud");
		
//		do{
//			do{
//				theTacticEngine.tactic1(oneGameBoard);
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic8(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test8.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic8color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test8.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic8(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test8.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic8count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test8.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test8.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic8trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test8.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test8.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic9once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test9.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic9(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test9.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic9all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test9.2.before.sud");
		
//		do{
//			do{
//				do{
//					do{
//						theTacticEngine.tactic1(oneGameBoard);
//					}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
					
//					theTacticEngine.tactic1(oneGameBoard);
					
//				}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic3(oneGameBoard, false));
				
//				theTacticEngine.tactic1(oneGameBoard);
				
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic4(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic9(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test9.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic9color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test9.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic9(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test9.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic9count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test9.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test9.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic9trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test9.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test9.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic10once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test10.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic10(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test10.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic10all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test10.2.before.sud");
		
//		do{
//			do{
				
//				theTacticEngine.tactic1(oneGameBoard);
				
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic10(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test10.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic10color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test10.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic10(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test10.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic10count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test10.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test10.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic10trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test10.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test10.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic11once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test11.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic11(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test11.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic11all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test11.2.before.sud");
		
//		do{
//			do{
//				theTacticEngine.tactic1(oneGameBoard);
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic11(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test11.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic11color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test11.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard));
		
//		assertTrue(theTacticEngine.tactic11(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test11.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic11count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test11.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test11.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic11trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test11.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test11.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic12once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test12.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic12(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test12.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic12all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test12.2.before.sud");
		
//		do{
//			do{
//				do{
//					theTacticEngine.tactic1(oneGameBoard);
//				}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
				
//				theTacticEngine.tactic1(oneGameBoard);
				
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic3(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic12(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test12.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic12color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test12.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic12(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test12.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic12count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test12.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test12.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic12trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test12.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test12.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic13once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test13.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic13(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test13.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic13all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test13.2.before.sud");
		
//		do{
//			do{
//				do{
//					do{
//						do{
//							do{
//								theTacticEngine.tactic1(oneGameBoard);
//							}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
							
//							theTacticEngine.tactic1(oneGameBoard);
							
//						}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic3(oneGameBoard, false));
						
//						theTacticEngine.tactic1(oneGameBoard);
						
//					}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic4(oneGameBoard, false));
					
//					theTacticEngine.tactic1(oneGameBoard);
					
//				}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic5(oneGameBoard, false));
				
//				theTacticEngine.tactic1(oneGameBoard);
				
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic10(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic13(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test13.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic13color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test13.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic13(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test13.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic13count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test13.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test13.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic13trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test13.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test13.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic14once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test14.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic14(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test14.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic14all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test14.2.before.sud");
		
//		do{
//			do{
//				do{
//					do{
//						do{
//							theTacticEngine.tactic1(oneGameBoard);
//						}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
						
//						theTacticEngine.tactic1(oneGameBoard);
						
//					}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic3(oneGameBoard, false));
					
//					theTacticEngine.tactic1(oneGameBoard);
					
//				}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic10(oneGameBoard, false));
				
//				theTacticEngine.tactic1(oneGameBoard);
				
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic11(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic14(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test14.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic14color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test14.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic14(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test14.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic14count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test14.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test14.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic14trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test14.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test14.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic15_1once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test15.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic15(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test15.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic15_1all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test15.2.before.sud");
		
//		do{
//			do{
//				do{
//					theTacticEngine.tactic1(oneGameBoard);
//				}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
				
//				theTacticEngine.tactic1(oneGameBoard);
				
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic10(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic15(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test15.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic15_1color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test15.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic15(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test15.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic15_1count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test15.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test15.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic15_1trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test15.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test15.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic15_2once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test15.4.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic15(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test15.4.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic15_2all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test15.5.before.sud");
		
//		do{
//			do{
//				do{
//					theTacticEngine.tactic1(oneGameBoard);
//				}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic4(oneGameBoard, false));
				
//				theTacticEngine.tactic1(oneGameBoard);
				
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic12(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic15(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test15.5.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic15_2color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test15.6.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic15(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test15.6.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic15_2count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test15.5.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test15.5.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic15_2trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test15.5.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test15.5.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic16_1once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test16.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic16(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test16.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic16_1all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test16.2.before.sud");
		
//		do{
//			do{
//				do{
//					do{
//						do{
//							do{
//								do{
//									theTacticEngine.tactic1(oneGameBoard);
//								}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
								
//								theTacticEngine.tactic1(oneGameBoard);
								
//							}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic3(oneGameBoard, false));
							
//							theTacticEngine.tactic1(oneGameBoard);
							
//						}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic5(oneGameBoard, false));
						
//						theTacticEngine.tactic1(oneGameBoard);
						
//					}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic10(oneGameBoard, false));
					
//					theTacticEngine.tactic1(oneGameBoard);
					
//				}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic11(oneGameBoard, false));
				
//				theTacticEngine.tactic1(oneGameBoard);
				
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic12(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic16(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test16.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic16_1color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test16.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic16(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test16.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic16_1count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test16.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test16.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic16_1trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test16.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test16.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic16_2once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test16.4.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic16(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test16.4.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic16_2all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test16.5.before.sud");
		
//		do{
//			do{
//				do{
//					do{
						
//						theTacticEngine.tactic1(oneGameBoard);
						
//					}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic4(oneGameBoard, false));
					
//					theTacticEngine.tactic1(oneGameBoard);
					
//				}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic5(oneGameBoard, false));
				
//				theTacticEngine.tactic1(oneGameBoard);
				
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic10(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic16(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test16.5.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic16_2color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test16.6.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic16(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test16.6.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic16_2count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test16.5.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test16.5.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic16_2trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test16.5.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test16.5.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic17once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test17.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic17(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test17.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic17all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test17.2.before.sud");
		
//		do{
//			do{
//				do{
//					do{
//						do{
//							do{
//								do{
//									theTacticEngine.tactic1(oneGameBoard);
//								}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
								
//								theTacticEngine.tactic1(oneGameBoard);
								
//							}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic3(oneGameBoard, false));
							
//							theTacticEngine.tactic1(oneGameBoard);
							
//						}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic5(oneGameBoard, false));
						
//						theTacticEngine.tactic1(oneGameBoard);
						
//					}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic10(oneGameBoard, false));
					
//					theTacticEngine.tactic1(oneGameBoard);
					
//				}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic11(oneGameBoard, false));
				
//				theTacticEngine.tactic1(oneGameBoard);
				
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic12(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic17(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test17.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic17color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test17.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic17(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test17.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic17count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test17.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test17.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic17trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test17.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test17.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic18once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test18.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic18(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test18.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic18all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test18.2.before.sud");
		
//		do{
//			do{
//				do{
//					do{
//						do{
//							do{
//								theTacticEngine.tactic1(oneGameBoard);
//							}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic2(oneGameBoard, false));
							
//							theTacticEngine.tactic1(oneGameBoard);
							
//						}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic3(oneGameBoard, false));
						
//						theTacticEngine.tactic1(oneGameBoard);
						
//					}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic7(oneGameBoard, false));
					
//					theTacticEngine.tactic1(oneGameBoard);
					
//				}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic10(oneGameBoard, false));
				
//				theTacticEngine.tactic1(oneGameBoard);
				
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic17(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic18(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test18.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic18color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test18.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic18(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test18.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic18count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test18.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test18.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic18trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test18.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test18.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic, and then comparing it to a matching GameBoard, 
//	 * where the tactic has been used manually, by hand. 
//	 */
//	@Test
//	public void tactic19once(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test19.1.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic19(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test19.1.after.sud")));
//	}
	
//	/**
//	 * The tactic is tested by loading a GameBoard, using the tactic and the necessary earlier tactics, 
//	 * as many times as possible value still getting results. Then comparing the GameBoard, to a matching one, 
//	 * where these tactics have been used manually, by hand, also as many times as possible while getting results.
//	 */
//	@Test
//	public void tactic19all(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test19.2.before.sud");
		
//		do{
//			do{
//				do{
//					do{
//						theTacticEngine.tactic1(oneGameBoard);
//					}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic4(oneGameBoard, false));
					
//					theTacticEngine.tactic1(oneGameBoard);
					
//				}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic5(oneGameBoard, false));
				
//				theTacticEngine.tactic1(oneGameBoard);
				
//			}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic10(oneGameBoard, false));
			
//			theTacticEngine.tactic1(oneGameBoard);
			
//		}while(oneGameBoard.isSolved() == false && theTacticEngine.tactic19(oneGameBoard, false));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test19.2.after.sud")));
//	}
	
//	/**
//	 * The coloring of the tactic is tested by loading a GameBoard, using the coloring, and comparing the GameBoard, 
//	 * to a matching one, which have had the coloring applied manually, by hand.
//	 */
//	@Test
//	public void tactic19color(){
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test19.3.before.sud");
		
//		assertFalse(theTacticEngine.tactic1(oneGameBoard)); //Notice assertFalse.
		
//		assertTrue(theTacticEngine.tactic19(oneGameBoard, true));
		
//		//Check oneGameBoard.
//		assertTrue(compareGameBoards(oneGameBoard, loadSudoku("src/test/resources/Test19.3.after.sud")));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving it, and then comparing the count of the number of times, 
//	 * each tactic have been used, to a count of the same, done by the test method for the same thing.
//	 */
//	@Test
//	public void tactic19count(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test19.2.before.sud");
		
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		int[] testCount = oneTacticEngine.getTacticsCount();
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test19.2.before.sud");
		
//		int[] compareCount = countSolution(twoGameBoard);
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the tactic, by loading a GameBoard, solving the GameBoard, and while doing so, 
//	 * saving the current tactic each time a tactic is used, and comparing the list of which tactic was used, 
//	 * and when to a list of the same, created by the test method for exactly that.
//	 */
//	@Test
//	public void tactic19trace(){
		
//		//Fill oneGameBoard.
//		oneGameBoard = loadSudoku("src/test/resources/Test19.2.before.sud");
		
//		List<Integer> testTrace = new ArrayList<Integer>();
//		TacticEngine oneTacticEngine = new TacticEngine(new ValidateEngine());
		
//		while(oneTacticEngine.hasApplicableTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			if(oneTacticEngine.getTacticCount() != 0){
//				testTrace.add(oneTacticEngine.getTacticCount());
//			}
//		}
		
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test19.2.before.sud");
		
//		List<Integer> compareTrace = traceSolution(twoGameBoard);
		
//		assertTrue(compareLists(testTrace, compareTrace));
//	}
//}