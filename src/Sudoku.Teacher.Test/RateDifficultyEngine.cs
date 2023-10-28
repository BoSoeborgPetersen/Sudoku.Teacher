//import static org.junit.Assert.*;

//import org.junit.After;
//import org.junit.Before;
//import org.junit.Test;

//import sudoku.controller.RateDifficultyEngine;
//import sudoku.controller.TacticEngine;
//import sudoku.controller.ValidateEngine;

///**
// * Test of the RateDifficultyEngine class.
// */
//public class TestRateDifficultyEngine {
//	//Variable for holding the RateDifficultyEngine to be tested.
//	private RateDifficultyEngine theRateDifficultyEngine;

//	/**
//	 * Creates a new instance of the RateDifficultyEngine class and sets the variable to it, before each test is run.
//	 */
//	@Before
//	public void setUp(){
//		theRateDifficultyEngine = new RateDifficultyEngine();
//	}

//	/**
//	 * Sets the variable for holding the RateDifficultyEngine to null, after each class, to make sure the same RateDifficultyEngine is not used in two tests.
//	 */
//	@After
//	public void tearDown(){
//		theRateDifficultyEngine = null;
//	}

//	/**
//	 * Tests that the method for giving the difficulties of the tactics returns a list with the correct number of difficulties, 
//	 * and each difficulty is set to a positive number.
//	 */
//	@Test
//	public void getTacticsDifficulty(){
//		int[] theTacticsDifficulty = theRateDifficultyEngine.getTacticsDifficulty();
		
//		ValidateEngine oneValidateEngine = new ValidateEngine();
//		TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);
		
//		int tacticCount = oneTacticEngine.getNumberOfTactics();
		
//		assertTrue(theTacticsDifficulty.length == tacticCount);
		
//		for(int difficulty : theTacticsDifficulty){
//			assertTrue(difficulty != 0);
//		}
//	}
	
//	/**
//	 * Tests that the method for calculating the difficulty rating, works correctly for the given list of times the tactics have been used.
//	 */
//	@Test
//	public void getDifficultyRating(){
//		int[] tacticsCount = new int[]{8,3,5,0,5,0,6,7,5,4,8,9,4,5,3,6,8,0,4};
		
//		int[] theTacticsDifficulty = theRateDifficultyEngine.getTacticsDifficulty();
		
//		int difficultyRating = 0;
//		for(int i = 0; i < tacticsCount.length - 1; i++){
//			difficultyRating += (tacticsCount[i] * theTacticsDifficulty[i]);
//		}
		
//		assertTrue(theRateDifficultyEngine.getDifficultyRating(tacticsCount) == difficultyRating);
//	}
//}