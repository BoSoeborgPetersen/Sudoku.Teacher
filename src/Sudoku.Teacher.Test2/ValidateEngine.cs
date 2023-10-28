//import static org.junit.Assert.assertFalse;
//import static org.junit.Assert.assertTrue;

//import sudoku.model.GameBoard;

//import org.junit.After;
//import org.junit.Before;
//import org.junit.Test;

//import sudoku.controller.ValidateEngine;

///**
// * Test of the ValidateEngine class.
// */
//public class TestValidateEngine extends TestMethods{
//	//Variable for holding the ValidateEngine to be tested.
//	private ValidateEngine theValidateEngine;

//	/**
//	 * Creates a new instance of the ValidateEngine class and sets the variable to it, before each test is run.
//	 */
//	@Before
//	public void setUp(){
//		theValidateEngine = new ValidateEngine();
//	}

//	/**
//	 * Sets the variable for holding the ValidateEngine to null, after each class, to make sure the same ValidateEngine is not used in two tests.
//	 */
//	@After
//	public void tearDown(){
//		theValidateEngine = null;
//	}
	
//	/**
//	 * Tests that the method for checking if a GameBoard complies with the Sudoku rules, will approve the unsolved GameBoard which is valid, 
//	 * if it will deny the unsolved GameBoard that is not Valid, if it will approve the solved GameBoard that is valid and if it will deny, 
//	 * the solved GameBoard that is not valid.
//	 */
//	@Test
//	public void validateGameBoard(){
//		//Fill oneGameBoard.
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/ValidateFinishedTest1.sud");
		
//		assertTrue(theValidateEngine.validateGameBoard(oneGameBoard));

//		//Fill oneGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/ValidateFinishedTest2.sud");
		
//		assertFalse(theValidateEngine.validateGameBoard(twoGameBoard));
		
//		//Fill oneGameBoard.
//		GameBoard threeGameBoard = loadSudoku("src/test/resources/ValidateFinishedTest3.sud");
		
//		assertTrue(theValidateEngine.validateGameBoard(threeGameBoard));
		
//		//Fill oneGameBoard.
//		GameBoard fourGameBoard = loadSudoku("src/test/resources/ValidateFinishedTest4.sud");
		
//		assertFalse(theValidateEngine.validateGameBoard(fourGameBoard));
//	}
	
//	/**
//	 * Tests that the method for checking if a GameBoard is solved and complies with the Sudoku rules, will deny the unsolved GameBoard which is valid, 
//	 * if it will deny the unsolved GameBoard that is not Valid, if it will approve the solved GameBoard that is valid and if it will deny, 
//	 * the solved GameBoard that is not valid.
//	 */
//	@Test
//	public void validateFinishedGameBoard(){		
//		//Fill oneGameBoard.
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/ValidateFinishedTest1.sud");
		
//		assertFalse(theValidateEngine.validateFinishedGameBoard(oneGameBoard));

//		//Fill oneGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/ValidateFinishedTest2.sud");
		
//		assertFalse(theValidateEngine.validateFinishedGameBoard(twoGameBoard));
		
//		//Fill oneGameBoard.
//		GameBoard threeGameBoard = loadSudoku("src/test/resources/ValidateFinishedTest3.sud");
		
//		assertTrue(theValidateEngine.validateFinishedGameBoard(threeGameBoard));
		
//		//Fill oneGameBoard.
//		GameBoard fourGameBoard = loadSudoku("src/test/resources/ValidateFinishedTest4.sud");
		
//		assertFalse(theValidateEngine.validateFinishedGameBoard(fourGameBoard));
//	}
	
//	/**
//	 * Tests that the method for checking if a GameBoard complies with the Sudoku rules, and has at least one solution, 
//	 * will approve the unsolved GameBoard which is valid and has at least one solution, and if it will deny, 
//	 * the unsolved GameBoard that is valid but does not have any solutions.
//	 */
//	@Test
//	public void validateGameBoardWithChange(){
//		//Fill oneGameBoard.
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/ValidateFinishedTest5.sud");
		
//		assertTrue(theValidateEngine.validateGameBoardWithChange(oneGameBoard));

//		//Fill oneGameBoard.
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/ValidateFinishedTest6.sud");
		
//		assertFalse(theValidateEngine.validateGameBoardWithChange(twoGameBoard));
//	}
//}