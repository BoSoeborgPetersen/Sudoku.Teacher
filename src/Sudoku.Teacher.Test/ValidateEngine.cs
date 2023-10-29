//import static org.junit.Assert.Assert.IsFalse;
//import static org.junit.Assert.Assert.IsTrue;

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
//	[TestInitialize]
//	public void setUp(){
//		theValidateEngine = new ValidateEngine();
//	}

//	/**
//	 * Sets the variable for holding the ValidateEngine to null, after each class, to make sure the same ValidateEngine is not used in two tests.
//	 */
//	[TestCleanup]
//	public void tearDown(){
//		theValidateEngine = null;
//	}
	
//	/**
//	 * Tests that the method for checking if a GameBoard complies with the Sudoku rules, will approve the unsolved GameBoard which is valid, 
//	 * if it will deny the unsolved GameBoard that is not Valid, if it will approve the solved GameBoard that is valid and if it will deny, 
//	 * the solved GameBoard that is not valid.
//	 */
//	[TestMethod]
//	public void validateGameBoard(){
//		//Fill oneGameBoard.
//		GameBoard oneGameBoard = LoadSudoku("Data/ValidateFinishedTest1.sud");
		
//		Assert.IsTrue(theValidateEngine.validateGameBoard(oneGameBoard));

//		//Fill oneGameBoard.
//		GameBoard twoGameBoard = LoadSudoku("Data/ValidateFinishedTest2.sud");
		
//		Assert.IsFalse(theValidateEngine.validateGameBoard(twoGameBoard));
		
//		//Fill oneGameBoard.
//		GameBoard threeGameBoard = LoadSudoku("Data/ValidateFinishedTest3.sud");
		
//		Assert.IsTrue(theValidateEngine.validateGameBoard(threeGameBoard));
		
//		//Fill oneGameBoard.
//		GameBoard fourGameBoard = LoadSudoku("Data/ValidateFinishedTest4.sud");
		
//		Assert.IsFalse(theValidateEngine.validateGameBoard(fourGameBoard));
//	}
	
//	/**
//	 * Tests that the method for checking if a GameBoard is solved and complies with the Sudoku rules, will deny the unsolved GameBoard which is valid, 
//	 * if it will deny the unsolved GameBoard that is not Valid, if it will approve the solved GameBoard that is valid and if it will deny, 
//	 * the solved GameBoard that is not valid.
//	 */
//	[TestMethod]
//	public void validateFinishedGameBoard(){		
//		//Fill oneGameBoard.
//		GameBoard oneGameBoard = LoadSudoku("Data/ValidateFinishedTest1.sud");
		
//		Assert.IsFalse(theValidateEngine.ValidateFinishedGameBoard(oneGameBoard));

//		//Fill oneGameBoard.
//		GameBoard twoGameBoard = LoadSudoku("Data/ValidateFinishedTest2.sud");
		
//		Assert.IsFalse(theValidateEngine.ValidateFinishedGameBoard(twoGameBoard));
		
//		//Fill oneGameBoard.
//		GameBoard threeGameBoard = LoadSudoku("Data/ValidateFinishedTest3.sud");
		
//		Assert.IsTrue(theValidateEngine.ValidateFinishedGameBoard(threeGameBoard));
		
//		//Fill oneGameBoard.
//		GameBoard fourGameBoard = LoadSudoku("Data/ValidateFinishedTest4.sud");
		
//		Assert.IsFalse(theValidateEngine.ValidateFinishedGameBoard(fourGameBoard));
//	}
	
//	/**
//	 * Tests that the method for checking if a GameBoard complies with the Sudoku rules, and has at least one solution, 
//	 * will approve the unsolved GameBoard which is valid and has at least one solution, and if it will deny, 
//	 * the unsolved GameBoard that is valid but does not have any solutions.
//	 */
//	[TestMethod]
//	public void validateGameBoardWithChange(){
//		//Fill oneGameBoard.
//		GameBoard oneGameBoard = LoadSudoku("Data/ValidateFinishedTest5.sud");
		
//		Assert.IsTrue(theValidateEngine.validateGameBoardWithChange(oneGameBoard));

//		//Fill oneGameBoard.
//		GameBoard twoGameBoard = LoadSudoku("Data/ValidateFinishedTest6.sud");
		
//		Assert.IsFalse(theValidateEngine.validateGameBoardWithChange(twoGameBoard));
//	}
//}