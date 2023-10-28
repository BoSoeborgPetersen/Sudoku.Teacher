//import static org.junit.Assert.*;

//import sudoku.model.Field;
//import sudoku.model.GameBoard;

//import org.junit.After;
//import org.junit.Before;
//import org.junit.Test;

//import sudoku.controller.Controller;
//import sudoku.controller.RateDifficultyEngine;
//import sudoku.controller.TacticEngine;
//import sudoku.controller.ValidateEngine;

///**
// * Test of the Controller class.
// */
//public class TestController extends TestMethods{
//	//Variable for holding the RateDifficultyEngine to be tested.
//	private Controller theController;

//	/**
//	 * Creates a new instance of the Controller class and sets the variable to it, before each test is run.
//	 */
//	@Before
//	public void setUp(){
//		theController = new Controller();
//	}

//	/**
//	 * Sets the variable for holding the Controller to null, after each class, to make sure the same Controller is not used in two tests.
//	 */
//	@After
//	public void tearDown(){
//		theController = null;
//	}

//	/**
//	 * Tests that the controllers load method works by creating a GameBoard, filling it, and then having the load method load the same GameBoard from file and comparing them.
//	 */
//	@Test
//	public void load(){
//		//Fill twoGameBoard.
//		GameBoard oneGameBoard = new GameBoard(true);
		
//		oneGameBoard.getRow(0).getField(1).setSolvedValue(4);
//		oneGameBoard.getRow(0).getField(2).setSolvedValue(8);
//		oneGameBoard.getRow(0).getField(5).setSolvedValue(7);
//		oneGameBoard.getRow(0).getField(6).setSolvedValue(3);
//		oneGameBoard.getRow(0).getField(7).setSolvedValue(2);
		
//		oneGameBoard.getRow(1).getField(0).setSolvedValue(7);
//		oneGameBoard.getRow(1).getField(1).setSolvedValue(3);
//		oneGameBoard.getRow(1).getField(4).setSolvedValue(2);
//		oneGameBoard.getRow(1).getField(6).setSolvedValue(6);
//		oneGameBoard.getRow(1).getField(8).setSolvedValue(8);
		
//		oneGameBoard.getRow(2).getField(2).setSolvedValue(2);
//		oneGameBoard.getRow(2).getField(4).setSolvedValue(3);
//		oneGameBoard.getRow(2).getField(6).setSolvedValue(7);
		
		
//		oneGameBoard.getRow(3).getField(3).setSolvedValue(5);
//		oneGameBoard.getRow(3).getField(4).setSolvedValue(4);
		
//		oneGameBoard.getRow(4).getField(3).setSolvedValue(2);
//		oneGameBoard.getRow(4).getField(5).setSolvedValue(3);
		
//		oneGameBoard.getRow(5).getField(4).setSolvedValue(1);
//		oneGameBoard.getRow(5).getField(5).setSolvedValue(6);
		
		
//		oneGameBoard.getRow(6).getField(2).setSolvedValue(3);
//		oneGameBoard.getRow(6).getField(6).setSolvedValue(9);
//		oneGameBoard.getRow(6).getField(7).setSolvedValue(8);
		
//		oneGameBoard.getRow(7).getField(0).setSolvedValue(8);
//		oneGameBoard.getRow(7).getField(1).setSolvedValue(9);
//		oneGameBoard.getRow(7).getField(2).setSolvedValue(4);
//		oneGameBoard.getRow(7).getField(3).setSolvedValue(3);
//		oneGameBoard.getRow(7).getField(4).setSolvedValue(6);
//		oneGameBoard.getRow(7).getField(5).setSolvedValue(2);
//		oneGameBoard.getRow(7).getField(6).setSolvedValue(5);
//		oneGameBoard.getRow(7).getField(7).setSolvedValue(7);
//		oneGameBoard.getRow(7).getField(8).setSolvedValue(1);
		
//		oneGameBoard.getRow(8).getField(1).setSolvedValue(5);
//		oneGameBoard.getRow(8).getField(2).setSolvedValue(7);
//		oneGameBoard.getRow(8).getField(3).setSolvedValue(9);
//		oneGameBoard.getRow(8).getField(4).setSolvedValue(8);
//		oneGameBoard.getRow(8).getField(6).setSolvedValue(2);
//		oneGameBoard.getRow(8).getField(7).setSolvedValue(3);
		
//		theController.loadSudoku("src/test/resources/LoadTest1.sud");
		
//		for(int i = 0; i < 81; i++){
//			assertTrue(compareFields(theController.getField(i % 9, (int)Math.floor(i / 9)), oneGameBoard.getField(i % 9, (int)Math.floor(i / 9))));
//		}
//	}
	
//	/**
//	 * Tests that the controllers save method works by creating a GameBoard, filling it, sending it to the controller, having the controller save to file, 
//	 * then creating a new instance of the controller class, having it load the file, and comparing the GameBoard in the file to the original GameBoard.
//	 */
//	@Test
//	public void save(){
//		//Fill twoGameBoard.
//		GameBoard oneGameBoard = new GameBoard(true);
		
//		oneGameBoard.getRow(0).getField(1).setSolvedValue(4);
//		oneGameBoard.getRow(0).getField(2).setSolvedValue(8);
//		oneGameBoard.getRow(0).getField(5).setSolvedValue(7);
//		oneGameBoard.getRow(0).getField(6).setSolvedValue(3);
//		oneGameBoard.getRow(0).getField(7).setSolvedValue(2);
		
//		oneGameBoard.getRow(1).getField(0).setSolvedValue(7);
//		oneGameBoard.getRow(1).getField(1).setSolvedValue(3);
//		oneGameBoard.getRow(1).getField(4).setSolvedValue(2);
//		oneGameBoard.getRow(1).getField(6).setSolvedValue(6);
//		oneGameBoard.getRow(1).getField(8).setSolvedValue(8);
		
//		oneGameBoard.getRow(2).getField(2).setSolvedValue(2);
//		oneGameBoard.getRow(2).getField(4).setSolvedValue(3);
//		oneGameBoard.getRow(2).getField(6).setSolvedValue(7);
		
		
//		oneGameBoard.getRow(3).getField(3).setSolvedValue(5);
//		oneGameBoard.getRow(3).getField(4).setSolvedValue(4);
		
//		oneGameBoard.getRow(4).getField(3).setSolvedValue(2);
//		oneGameBoard.getRow(4).getField(5).setSolvedValue(3);
		
//		oneGameBoard.getRow(5).getField(4).setSolvedValue(1);
//		oneGameBoard.getRow(5).getField(5).setSolvedValue(6);
		
		
//		oneGameBoard.getRow(6).getField(2).setSolvedValue(3);
//		oneGameBoard.getRow(6).getField(6).setSolvedValue(9);
//		oneGameBoard.getRow(6).getField(7).setSolvedValue(8);
		
//		oneGameBoard.getRow(7).getField(0).setSolvedValue(8);
//		oneGameBoard.getRow(7).getField(1).setSolvedValue(9);
//		oneGameBoard.getRow(7).getField(2).setSolvedValue(4);
//		oneGameBoard.getRow(7).getField(3).setSolvedValue(3);
//		oneGameBoard.getRow(7).getField(4).setSolvedValue(6);
//		oneGameBoard.getRow(7).getField(5).setSolvedValue(2);
//		oneGameBoard.getRow(7).getField(6).setSolvedValue(5);
//		oneGameBoard.getRow(7).getField(7).setSolvedValue(7);
//		oneGameBoard.getRow(7).getField(8).setSolvedValue(1);
		
//		oneGameBoard.getRow(8).getField(1).setSolvedValue(5);
//		oneGameBoard.getRow(8).getField(2).setSolvedValue(7);
//		oneGameBoard.getRow(8).getField(3).setSolvedValue(9);
//		oneGameBoard.getRow(8).getField(4).setSolvedValue(8);
//		oneGameBoard.getRow(8).getField(6).setSolvedValue(2);
//		oneGameBoard.getRow(8).getField(7).setSolvedValue(3);
		
//		for(Field oneField : oneGameBoard.getFields()){
//			theController.requestChange(oneField);
//		}
		
//		theController.saveSudoku("src/test/resources/temp.sud");
		
		
//		Controller oneController = new Controller();
		
//		oneController.loadSudoku("src/test/resources/temp.sud");
		
//		for(int i = 0; i < 81; i++){
//			assertTrue(compareFields(oneController.getField(i % 9, (int)Math.floor(i / 9)), oneGameBoard.getField(i % 9, (int)Math.floor(i / 9))));
//		}
//	}
	
//	/**
//	 * Tests that the controllers method for checking if a GameBoard complies with the Sudoku rules, will approve the unsolved GameBoard which is valid, 
//	 * if it will deny the unsolved GameBoard that is not Valid, if it will approve the solved GameBoard that is valid and if it will deny, 
//	 * the solved GameBoard that is not valid.
//	 */
//	@Test
//	public void validateSudoku(){
//		//Fill oneGameBoard.
//		Controller oneController = new Controller();
		
//		oneController.loadSudoku("src/test/resources/ValidateFinishedTest1.sud");
			
//		assertTrue(oneController.validateSudoku());

//		//Fill oneGameBoard.
//		Controller twoController = new Controller();
		
//		twoController.loadSudoku("src/test/resources/ValidateFinishedTest2.sud");
			
//		assertFalse(twoController.validateSudoku());
			
//		//Fill oneGameBoard.
//		Controller threeController = new Controller();
		
//		threeController.loadSudoku("src/test/resources/ValidateFinishedTest3.sud");
			
//		assertTrue(threeController.validateSudoku());
			
//		//Fill oneGameBoard.
//		Controller fourController = new Controller();
		
//		fourController.loadSudoku("src/test/resources/ValidateFinishedTest4.sud");
			
//		assertFalse(fourController.validateSudoku());
//	}
	
//	/**
//	 * Tests that the controllers methods for receiving and giving fields works by creating a GameBoard, filling it, sending it to the controller, 
//	 * getting it from the controller and comparing it to the original GameBoard.
//	 */
//	@Test
//	public void getField_requestChange(){
//		//Fill twoGameBoard.
//		GameBoard oneGameBoard = new GameBoard(true);
		
//		oneGameBoard.getRow(0).getField(1).setSolvedValue(4);
//		oneGameBoard.getRow(0).getField(2).setSolvedValue(8);
//		oneGameBoard.getRow(0).getField(5).setSolvedValue(7);
//		oneGameBoard.getRow(0).getField(6).setSolvedValue(3);
//		oneGameBoard.getRow(0).getField(7).setSolvedValue(2);
		
//		oneGameBoard.getRow(1).getField(0).setSolvedValue(7);
//		oneGameBoard.getRow(1).getField(1).setSolvedValue(3);
//		oneGameBoard.getRow(1).getField(4).setSolvedValue(2);
//		oneGameBoard.getRow(1).getField(6).setSolvedValue(6);
//		oneGameBoard.getRow(1).getField(8).setSolvedValue(8);
		
//		oneGameBoard.getRow(2).getField(2).setSolvedValue(2);
//		oneGameBoard.getRow(2).getField(4).setSolvedValue(3);
//		oneGameBoard.getRow(2).getField(6).setSolvedValue(7);
		
		
//		oneGameBoard.getRow(3).getField(3).setSolvedValue(5);
//		oneGameBoard.getRow(3).getField(4).setSolvedValue(4);
		
//		oneGameBoard.getRow(4).getField(3).setSolvedValue(2);
//		oneGameBoard.getRow(4).getField(5).setSolvedValue(3);
		
//		oneGameBoard.getRow(5).getField(4).setSolvedValue(1);
//		oneGameBoard.getRow(5).getField(5).setSolvedValue(6);
		
		
//		oneGameBoard.getRow(6).getField(2).setSolvedValue(3);
//		oneGameBoard.getRow(6).getField(6).setSolvedValue(9);
//		oneGameBoard.getRow(6).getField(7).setSolvedValue(8);
		
//		oneGameBoard.getRow(7).getField(0).setSolvedValue(8);
//		oneGameBoard.getRow(7).getField(1).setSolvedValue(9);
//		oneGameBoard.getRow(7).getField(2).setSolvedValue(4);
//		oneGameBoard.getRow(7).getField(3).setSolvedValue(3);
//		oneGameBoard.getRow(7).getField(4).setSolvedValue(6);
//		oneGameBoard.getRow(7).getField(5).setSolvedValue(2);
//		oneGameBoard.getRow(7).getField(6).setSolvedValue(5);
//		oneGameBoard.getRow(7).getField(7).setSolvedValue(7);
//		oneGameBoard.getRow(7).getField(8).setSolvedValue(1);
		
//		oneGameBoard.getRow(8).getField(1).setSolvedValue(5);
//		oneGameBoard.getRow(8).getField(2).setSolvedValue(7);
//		oneGameBoard.getRow(8).getField(3).setSolvedValue(9);
//		oneGameBoard.getRow(8).getField(4).setSolvedValue(8);
//		oneGameBoard.getRow(8).getField(6).setSolvedValue(2);
//		oneGameBoard.getRow(8).getField(7).setSolvedValue(3);
		
//		Controller oneController = new Controller();
		
//		for(Field oneField : oneGameBoard.getFields()){
//			assertTrue(oneController.requestChange(oneField));
//		}
		
//		for(int i = 0; i < 81; i++){
//			assertTrue(compareFields(oneController.getField(i % 9, (int)Math.floor(i / 9)), oneGameBoard.getField(i % 9, (int)Math.floor(i / 9))));
//		}
//	}
	
//	/**
//	 * Tests the controllers method for applying the lowest available tactic to the GameBoard, by comparing its result on the same GameBoard, 
//	 * to that of the method it uses in the TacticEngine.
//	 */
//	@Test
//	public void applyOneTactic(){
//		theController.loadSudoku("src/test/resources/Test14.2.before.sud");
		
//		ValidateEngine oneValidateEngine = new ValidateEngine();
//		TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/Test14.2.before.sud");
		
//		while(theController.applyOneTactic()){
//			oneTacticEngine.applyTactic(oneGameBoard);
//			for(int i = 0; i < 81; i++){
//				assertTrue(compareFields(theController.getField(i % 9, (int)Math.floor(i / 9)), oneGameBoard.getField(i % 9, (int)Math.floor(i / 9))));
//			}
//		}
//	}
	
//	/**
//	 * Tests the controllers method for going back to the last state of the GameBoard, by comparing its result on the same GameBoard, 
//	 * to that of the method it uses in the TacticEngine.
//	 */
//	@Test
//	public void revertOneTactic(){
//		theController.loadSudoku("src/test/resources/Test14.2.before.sud");
		
//		ValidateEngine oneValidateEngine = new ValidateEngine();
//		TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/Test14.2.before.sud");
		
//		while(!theController.isGameBoardFinished()){
//			theController.applyOneTactic();
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
		
//		while(theController.revertOneTactic()){
//			oneGameBoard = oneTacticEngine.getLastGameBoard();
//			for(int i = 0; i < 81; i++){
//				assertTrue(compareFields(theController.getField(i % 9, (int)Math.floor(i / 9)), oneGameBoard.getField(i % 9, (int)Math.floor(i / 9))));
//			}
//		}
//	}
	
//	/**
//	 * Tests that the method for checking if a GameBoard is solved, will approve the solved GameBoards and deny the unsolved ones.
//	 */
//	@Test
//	public void isGameBoardFinished(){
//		Controller oneController = new Controller();
	
//		//Fill oneGameBoard.
//		oneController.loadSudoku("src/test/resources/IsFinishedTest1.sud");
			
//		assertTrue(oneController.isGameBoardFinished());

//		//Fill oneGameBoard.
//		oneController.loadSudoku("src/test/resources/IsFinishedTest2.sud");
			
//		assertFalse(oneController.isGameBoardFinished());
			
//		//Fill oneGameBoard.
//		oneController.loadSudoku("src/test/resources/IsFinishedTest3.sud");
			
//		assertTrue(oneController.isGameBoardFinished());
			
//		//Fill oneGameBoard.
//		oneController.loadSudoku("src/test/resources/IsFinishedTest4.sud");
			
//		assertFalse(oneController.isGameBoardFinished());
		
//		//Fill oneGameBoard.
//		oneController.loadSudoku("src/test/resources/IsFinishedTest5.sud");
			
//		assertFalse(oneController.isGameBoardFinished());
		
//		//Fill oneGameBoard.
//		oneController.loadSudoku("src/test/resources/IsFinishedTest6.sud");
			
//		assertFalse(oneController.isGameBoardFinished());

//	}
	
//	/**
//	 * Tests that the method for using the tactics on a GameBoard until it is finished, works.
//	 */
//	@Test
//	public void solveGameBoard(){
//		theController.loadSudoku("src/test/resources/Test11.2.before.sud");
//		assertTrue(theController.solveGameBoard());
		
//		assertTrue(theController.isGameBoardFinished());
//	}
	
//	/**
//	 * Tests the controllers method for return the name of the tactic with the given number, works, 
//	 * by comparing its result to that of the method it uses in the TacticEngine.
//	 */
//	@Test
//	public void getTacticName(){
//		ValidateEngine oneValidateEngine = new ValidateEngine();
//		TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);
		
//		for(int i = 0; i < oneTacticEngine.getNumberOfTactics(); i++){
//			assertTrue(oneTacticEngine.getTacticName(i) == theController.getTacticName(i));
//		}
//	}
	
//	/**
//	 * Tests the controllers methods for getting the name and number of the current tactic, by having a TacticEngine and the Controller, solve a GameBoard simultaneously,
//	 * and with each step comparing the name and number of the current GameBoard.
//	 */
//	@Test
//	public void getTacticCount_getCurrentTacticName(){
//		theController.loadSudoku("src/test/resources/Test7.2.before.sud");
		
//		ValidateEngine oneValidateEngine = new ValidateEngine();
//		TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/Test7.2.before.sud");
		
//		while(!theController.isGameBoardFinished()){
//			assertTrue(theController.getTacticCount() == oneTacticEngine.getTacticCount());
//			assertTrue(theController.getCurrentTacticName() == oneTacticEngine.getTacticName(oneTacticEngine.getTacticCount()));
//			theController.applyOneTactic();
//			oneTacticEngine.applyTactic(oneGameBoard);
//		}
//	}
	
//	/**
//	 * Tests the controllers method for telling how many tactics have to be applied to solve a GameBoard, by getting the number, then solving the GameBoard, 
//	 * and getting the number of tactics used and comparing it to the number of tactics predicted to be used.
//	 */
//	@Test
//	public void getSolvedTacticsCount(){
//		theController.loadSudoku("src/test/resources/Test4.2.before.sud");
		
//		int[] testCount = theController.getSolvedTacticsCount();
		
//		while(theController.applyOneTactic()){}
		
//		int[] compareCount = theController.getTacticsCount();
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the controllers method for return the number of times all the tactics have been used by having a TacticEngine and the controller both solve the same GameBoard, 
//	 * and then comparing the number of times all the tactics were used by the two.
//	 */
//	@Test
//	public void getTacticsCount(){
//		theController.loadSudoku("src/test/resources/Test6.2.before.sud");
		
//		while(theController.applyOneTactic()){}
		
//		int[] testCount = theController.getTacticsCount();
		
		
//		ValidateEngine oneValidateEngine = new ValidateEngine();
//		TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/Test6.2.before.sud");
		
//		while(oneTacticEngine.applyTactic(oneGameBoard)){};
		
//		int[] compareCount = oneTacticEngine.getTacticsCount();
		
		
//		assertTrue(compareArrays(testCount, compareCount));
//	}
	
//	/**
//	 * Tests the controllers method for return the difficulty of the tactics by comparing it to the method in the RateDifficultyEngine, it uses.
//	 */
//	@Test
//	public void getTacticsDifficulty(){
//		RateDifficultyEngine oneRateDifficultyEngine = new RateDifficultyEngine();
		
//		assertTrue(compareArrays(oneRateDifficultyEngine.getTacticsDifficulty(), theController.getTacticsDifficulty()));
//	}
	
//	/**
//	 * Tests the controllers method for return the difficulty rating for a GameBoard, by comparing it to the method in the RateDifficultyEngine, it uses.
//	 */
//	@Test
//	public void getDifficultyRating(){
//		theController.loadSudoku("src/test/resources/Test13.2.before.sud");
		
//		int[] tacticsCount = theController.getSolvedTacticsCount();
		
//		int[] tacticsRating = theController.getTacticsDifficulty();
		
//		int rating = 0;
//		for(int i = 0; i < tacticsCount.length; i++){
//			rating += tacticsCount[i] * tacticsRating[i];
//		}
		
//		assertTrue(theController.getDifficultyRating() == rating);
//	}
	
//	/**
//	 * Tests the controllers method for rebooting, meaning that it should go back to its original state. The test is done by having the controller solve a Sudoku, 
//	 * rebooting it and checking that it is back in the original state.
//	 */
//	@Test
//	public void reboot(){
//		GameBoard oneGameBoard = new GameBoard(true);
//		int[] emptyArray = new int[]{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0};
		
//		for(int i = 0; i < 81; i++){
//			assertTrue(compareFields(theController.getField(i % 9, (int)Math.floor(i / 9)), oneGameBoard.getField(i % 9, (int)Math.floor(i / 9))));
//		}
//		assertTrue(compareArrays(theController.getTacticsCount(), emptyArray));
//		assertTrue(theController.getTacticCount() == 0);
//		assertFalse(theController.revertOneTactic());
		
//		theController.loadSudoku("src/test/resources/Test5.2.before.sud");
//		assertTrue(theController.solveGameBoard());
		
//		for(int i = 0; i < 81; i++){
//			assertFalse(compareFields(theController.getField(i % 9, (int)Math.floor(i / 9)), oneGameBoard.getField(i % 9, (int)Math.floor(i / 9))));
//		}
//		assertFalse(compareArrays(theController.getTacticsCount(), emptyArray));
//		assertFalse(theController.getTacticCount() == 0);
//		assertTrue(theController.revertOneTactic());
		
//		theController.reboot();
		
//		for(int i = 0; i < 81; i++){
//			assertTrue(compareFields(theController.getField(i % 9, (int)Math.floor(i / 9)), oneGameBoard.getField(i % 9, (int)Math.floor(i / 9))));
//		}
//		assertTrue(compareArrays(theController.getTacticsCount(), emptyArray));
//		assertTrue(theController.getTacticCount() == 0);
//		assertFalse(theController.revertOneTactic());
//	}
//}