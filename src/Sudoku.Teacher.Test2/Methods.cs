//import static org.junit.Assert.*;

//import java.io.File;
//import java.util.ArrayList;
//import java.util.List;

//import sudoku.model.*;

//import org.junit.Test;

//import com.fasterxml.jackson.annotation.JsonAutoDetect.Visibility;
//import com.fasterxml.jackson.annotation.PropertyAccessor;
//import com.fasterxml.jackson.databind.DeserializationFeature;
//import com.fasterxml.jackson.databind.ObjectMapper;

//import sudoku.controller.TacticEngine;
//import sudoku.controller.ValidateEngine;

///**
// * This class contains the test methods and the tests of the test methods.
// */
//public class TestMethods {

//	/**
//	 * Test for loading GameBoard from file, by unserializing the GameBoard class.
//	 * @param path, the path to the file to load.
//	 * @return GameBoard, Returns the GameBoard, gotten from the file.
//	 */
//	protected GameBoard loadSudoku(String path){
//		GameBoard tempGameBoard = null;
//		   try {
//				ObjectMapper mapper = new ObjectMapper();
//				mapper.configure(DeserializationFeature.FAIL_ON_UNKNOWN_PROPERTIES, false);
//				mapper.setVisibility(PropertyAccessor.FIELD, Visibility.ANY);
//				mapper.setVisibility(PropertyAccessor.GETTER, Visibility.NONE);
//				mapper.setVisibility(PropertyAccessor.SETTER, Visibility.NONE);
//				mapper.registerSubtypes(Box.class, Line.class, Column.class, Row.class, HSection.class, VSection.class);
//				tempGameBoard = mapper.readValue(new File(path), GameBoard.class);
//		    }
//		   catch (Exception e) { e.printStackTrace(); }
//		return tempGameBoard;
//	}
	
//	/**
//	 * Counts the number of times each tactic is used to solve the GameBoard.
//	 * @param countGameBoard, the GameBoard for which the number of times the tactics are used is returned.
//	 * @return int[], list with the number of times each tactic is used to solve the GameBoard.
//	 */
//	protected int[] countSolution(GameBoard countGameBoard){
//		ValidateEngine oneValidateEngine = new ValidateEngine();
//		TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);
//		boolean done = false;
//		boolean result;
//		int[] count = {0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0};
//		GameBoard copyGameBoard = countGameBoard.copy();
//		while(!done){
//			result = false;
//			if(!result && oneTacticEngine.tactic1(copyGameBoard)){ count[0]++; result = true; }
//			if(!result && oneTacticEngine.tactic2(copyGameBoard, false)){ count[1]++; result = true; }
//			if(!result && oneTacticEngine.tactic3(copyGameBoard, false)){ count[2]++; result = true; }
//			if(!result && oneTacticEngine.tactic4(copyGameBoard, false)){ count[3]++; result = true; }
//			if(!result && oneTacticEngine.tactic5(copyGameBoard, false)){ count[4]++; result = true; }
//			if(!result && oneTacticEngine.tactic6(copyGameBoard, false)){ count[5]++; result = true; }
//			if(!result && oneTacticEngine.tactic7(copyGameBoard, false)){ count[6]++; result = true; }
//			if(!result && oneTacticEngine.tactic8(copyGameBoard, false)){ count[7]++; result = true; }
//			if(!result && oneTacticEngine.tactic9(copyGameBoard, false)){ count[8]++; result = true; }
//			if(!result && oneTacticEngine.tactic10(copyGameBoard, false)){ count[9]++; result = true; }
//			if(!result && oneTacticEngine.tactic11(copyGameBoard, false)){ count[10]++; result = true; }
//			if(!result && oneTacticEngine.tactic12(copyGameBoard, false)){ count[11]++; result = true; }
//			if(!result && oneTacticEngine.tactic13(copyGameBoard, false)){ count[12]++; result = true; }
//			if(!result && oneTacticEngine.tactic14(copyGameBoard, false)){ count[13]++; result = true; }
//			if(!result && oneTacticEngine.tactic15(copyGameBoard, false)){ count[14]++; result = true; }
//			if(!result && oneTacticEngine.tactic16(copyGameBoard, false)){ count[15]++; result = true; }
//			if(!result && oneTacticEngine.tactic17(copyGameBoard, false)){ count[16]++; result = true; }
//			if(!result && oneTacticEngine.tactic18(copyGameBoard, false)){ count[17]++; result = true; }
//			if(!result && oneTacticEngine.tactic19(copyGameBoard, false)){ count[18]++; result = true; }
//			if(!result) { done = true; }
//		}
//		copyGameBoard.overwrite(copyGameBoard);
//		return count;
//	}
	
//	/**
//	 * Creates a list with the number for each tactic used to solve the GameBoard, in the order they are used.
//	 * @param countGameBoard, GameBoard from which the list is created
//	 * @return List<Integer>, the list created is returned.
//	 */
//	protected List<Integer> traceSolution(GameBoard countGameBoard){
//		ValidateEngine oneValidateEngine = new ValidateEngine();
//		TacticEngine oneTacticEngine = new TacticEngine(oneValidateEngine);
//		boolean done = false;
//		boolean result;
//		List<Integer> theList = new ArrayList<Integer>();
//		GameBoard copyGameBoard = countGameBoard.copy();
//		while(!done){
//			result = false;
//			if(!result && oneTacticEngine.tactic1(copyGameBoard)){ theList.add(1); result = true; }
//			if(!result && oneTacticEngine.tactic2(copyGameBoard, false)){ theList.add(2); result = true; }
//			if(!result && oneTacticEngine.tactic3(copyGameBoard, false)){ theList.add(3); result = true; }
//			if(!result && oneTacticEngine.tactic4(copyGameBoard, false)){ theList.add(4); result = true; }
//			if(!result && oneTacticEngine.tactic5(copyGameBoard, false)){ theList.add(5); result = true; }
//			if(!result && oneTacticEngine.tactic6(copyGameBoard, false)){ theList.add(6); result = true; }
//			if(!result && oneTacticEngine.tactic7(copyGameBoard, false)){ theList.add(7); result = true; }
//			if(!result && oneTacticEngine.tactic8(copyGameBoard, false)){ theList.add(8); result = true; }
//			if(!result && oneTacticEngine.tactic9(copyGameBoard, false)){ theList.add(9); result = true; }
//			if(!result && oneTacticEngine.tactic10(copyGameBoard, false)){ theList.add(10); result = true; }
//			if(!result && oneTacticEngine.tactic11(copyGameBoard, false)){ theList.add(11); result = true; }
//			if(!result && oneTacticEngine.tactic12(copyGameBoard, false)){ theList.add(12); result = true; }
//			if(!result && oneTacticEngine.tactic13(copyGameBoard, false)){ theList.add(13); result = true; }
//			if(!result && oneTacticEngine.tactic14(copyGameBoard, false)){ theList.add(14); result = true; }
//			if(!result && oneTacticEngine.tactic15(copyGameBoard, false)){ theList.add(15); result = true; }
//			if(!result && oneTacticEngine.tactic16(copyGameBoard, false)){ theList.add(16); result = true; }
//			if(!result && oneTacticEngine.tactic17(copyGameBoard, false)){ theList.add(17); result = true; }
//			if(!result && oneTacticEngine.tactic18(copyGameBoard, false)){ theList.add(18); result = true; }
//			if(!result && oneTacticEngine.tactic19(copyGameBoard, false)){ theList.add(19); result = true; }
//			if(!result) { theList.add(20); done = true; }
//		}
//		copyGameBoard.overwrite(copyGameBoard);
//		return theList;
//	}
	
//	/**
//	 * Tests if two arrays contain the same values.
//	 * @param array1, first array.
//	 * @param array2, second array.
//	 * @return Boolean, true if the arrays passes the test.
//	 */
//	protected boolean compareArrays(int[] array1, int[] array2){
//		boolean isSame = true;
		
//		if(array1.length != array2.length){
//			return false;
//		}
		
//		for(int i = 0; i < array1.length; i++){
//			if(array1[i] != array2[i]){
//				isSame = false;
//			}
//		}
		
//		return isSame;
//	}
	
//	/**
//	 * Tests if two fields have the same data, not including x and y positions.
//	 * @param oneField, first field.
//	 * @param twoField, second field.
//	 * @return Boolean, true if the test is passed.
//	 */
//	protected boolean compareFields(Field oneField, Field twoField){
//		if(oneField.isSolved()){
//			if(!twoField.isSolved()){
//				return false;
//			}
//			if(oneField.getFinalValue() != twoField.getFinalValue()){
//				return false;
//			}
//		}else{
//			if(twoField.isSolved()){
//				return false;
//			}
//			if(!compareLists(oneField.getPossibleValuesList(), twoField.getPossibleValuesList())){
//				return false;
//			}
//		}
//		if(oneField.getColor() != twoField.getColor()){
//			return false;
//		}
//		if(!compareArrays(oneField.getPossibleValueColors(), twoField.getPossibleValueColors())){
//			return false;
//		}
//		return true;
//	}
	
//	/**
//	 * Tests if two lists have the same values.
//	 * @param oneList, first list.
//	 * @param twoList, second list.
//	 * @return Boolean, true if the test is passed.
//	 */
//	protected boolean compareLists(List<?> oneList, List<?> twoList){
		
//		if(oneList.size() != twoList.size()){
//			return false;
//		}
		
//		for(int i = 0; i < oneList.size(); i++){
//			if(oneList.get(i) != twoList.get(i)){
//				return false;
//			}
//		}
		
//		return true;
//	}
	
//	/**
//	 * Tests if the two GameBoars have fields with the same values.
//	 * @param testGameBoard, first GameBoard.
//	 * @param correctGameBoard, second GameBoard.
//	 * @return Boolean, true if the test is passed.
//	 */
//	protected boolean compareGameBoards(GameBoard testGameBoard, GameBoard correctGameBoard) {
//		for(Field testField : testGameBoard.getFields()){
//			Field correctField = correctGameBoard.getField(testField.getXPosition(), testField.getYPosition());
			
//			if(!compareFields(testField,correctField)){
//				return false;
//			}
//		}
//		return true;
//	}
	
//	/**
//	 * Tests the method for returning the number of times each tactic is used to solve a GameBoard, 
//	 * by comparing the results of the method to number of times gotten manually, by hand.
//	 */
//	@Test
//	public void selftest_countSolution(){		
//		int[] compareCount = new int[]{36, 46, 8, 0, 0, 0, 1, 0, 0, 4, 0, 0, 0, 0, 0, 1, 1, 2, 0};
		
//		//Fill oneGameBoard.
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/Test18.2.before.sud");
		
//		int[] testCount = countSolution(oneGameBoard);
		
//		assertTrue(compareArrays(compareCount, testCount));
//	}
	
	
//	/**
//	 * Tests the method for returning a list with the number for each tactic used to solve the GameBoard, in the order they are used, 
//	 * by comparing the results of the method with the number of each tactic used in the order they are used, calculated manually.
//	 */
//	@Test
//	public void selftest_traceSolution(){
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
		
//		List<Integer> testTrace = traceSolution(oneGameBoard);
		
//		assertTrue(compareLists(compareTrace, testTrace));
//	}
	
//	/**
//	 * Tests the method for loading a GameBoard from file, by comparing it to the GameBoard, entered manually.
//	 */
//	@Test
//	public void selftest_Load1(){
//		//Load oneGameBoard.
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/LoadTest1.sud");
		
//		//Fill twoGameBoard.
//		GameBoard twoGameBoard = new GameBoard(true);
		
//		twoGameBoard.getRow(0).getField(1).setSolvedValue(4);
//		twoGameBoard.getRow(0).getField(2).setSolvedValue(8);
//		twoGameBoard.getRow(0).getField(5).setSolvedValue(7);
//		twoGameBoard.getRow(0).getField(6).setSolvedValue(3);
//		twoGameBoard.getRow(0).getField(7).setSolvedValue(2);
		
//		twoGameBoard.getRow(1).getField(0).setSolvedValue(7);
//		twoGameBoard.getRow(1).getField(1).setSolvedValue(3);
//		twoGameBoard.getRow(1).getField(4).setSolvedValue(2);
//		twoGameBoard.getRow(1).getField(6).setSolvedValue(6);
//		twoGameBoard.getRow(1).getField(8).setSolvedValue(8);
		
//		twoGameBoard.getRow(2).getField(2).setSolvedValue(2);
//		twoGameBoard.getRow(2).getField(4).setSolvedValue(3);
//		twoGameBoard.getRow(2).getField(6).setSolvedValue(7);
		
		
//		twoGameBoard.getRow(3).getField(3).setSolvedValue(5);
//		twoGameBoard.getRow(3).getField(4).setSolvedValue(4);
		
//		twoGameBoard.getRow(4).getField(3).setSolvedValue(2);
//		twoGameBoard.getRow(4).getField(5).setSolvedValue(3);
		
//		twoGameBoard.getRow(5).getField(4).setSolvedValue(1);
//		twoGameBoard.getRow(5).getField(5).setSolvedValue(6);
		
		
//		twoGameBoard.getRow(6).getField(2).setSolvedValue(3);
//		twoGameBoard.getRow(6).getField(6).setSolvedValue(9);
//		twoGameBoard.getRow(6).getField(7).setSolvedValue(8);
		
//		twoGameBoard.getRow(7).getField(0).setSolvedValue(8);
//		twoGameBoard.getRow(7).getField(1).setSolvedValue(9);
//		twoGameBoard.getRow(7).getField(2).setSolvedValue(4);
//		twoGameBoard.getRow(7).getField(3).setSolvedValue(3);
//		twoGameBoard.getRow(7).getField(4).setSolvedValue(6);
//		twoGameBoard.getRow(7).getField(5).setSolvedValue(2);
//		twoGameBoard.getRow(7).getField(6).setSolvedValue(5);
//		twoGameBoard.getRow(7).getField(7).setSolvedValue(7);
//		twoGameBoard.getRow(7).getField(8).setSolvedValue(1);
		
//		twoGameBoard.getRow(8).getField(1).setSolvedValue(5);
//		twoGameBoard.getRow(8).getField(2).setSolvedValue(7);
//		twoGameBoard.getRow(8).getField(3).setSolvedValue(9);
//		twoGameBoard.getRow(8).getField(4).setSolvedValue(8);
//		twoGameBoard.getRow(8).getField(6).setSolvedValue(2);
//		twoGameBoard.getRow(8).getField(7).setSolvedValue(3);
		
//		//Test Load Method.
//		assertTrue(compareGameBoards(oneGameBoard, twoGameBoard));
//	}
	
//	/**
//	 * Tests the method for loading a GameBoard from file, by comparing it to the GameBoard, entered manually.
//	 */
//	@Test
//	public void selftest_Load2(){
//		//Load oneGameBoard.
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/LoadTest2.sud");
		
//		//Test Load Method.
//		assertTrue(oneGameBoard.getRow(0).getField(0).getFinalValue() == 1);
//		assertTrue(oneGameBoard.getRow(0).getField(1).getFinalValue() == 4);
//		assertTrue(oneGameBoard.getRow(0).getField(2).getFinalValue() == 8);
//		assertTrue(oneGameBoard.getRow(0).getField(3).getFinalValue() == 6);
//		assertTrue(oneGameBoard.getRow(0).getField(4).getFinalValue() == 5);
//		assertTrue(oneGameBoard.getRow(0).getField(5).getFinalValue() == 7);
//		assertTrue(oneGameBoard.getRow(0).getField(6).getFinalValue() == 3);
//		assertTrue(oneGameBoard.getRow(0).getField(7).getFinalValue() == 2);
//		assertTrue(oneGameBoard.getRow(0).getField(8).getFinalValue() == 9);
		
//		assertTrue(oneGameBoard.getRow(1).getField(0).getFinalValue() == 7);
//		assertTrue(oneGameBoard.getRow(1).getField(1).getFinalValue() == 3);
//		assertTrue(oneGameBoard.getRow(1).getField(2).getFinalValue() == 5);
//		assertTrue(oneGameBoard.getRow(1).getField(3).getFinalValue() == 1);
//		assertTrue(oneGameBoard.getRow(1).getField(4).getFinalValue() == 2);
//		assertTrue(oneGameBoard.getRow(1).getField(5).getFinalValue() == 9);
//		assertTrue(oneGameBoard.getRow(1).getField(6).getFinalValue() == 6);
//		assertTrue(oneGameBoard.getRow(1).getField(7).getFinalValue() == 4);
//		assertTrue(oneGameBoard.getRow(1).getField(8).getFinalValue() == 8);
		
//		assertTrue(oneGameBoard.getRow(2).getField(0).getFinalValue() == 9);
//		assertTrue(oneGameBoard.getRow(2).getField(1).getFinalValue() == 6);
//		assertTrue(oneGameBoard.getRow(2).getField(2).getFinalValue() == 2);
//		assertTrue(oneGameBoard.getRow(2).getField(3).getFinalValue() == 8);
//		assertTrue(oneGameBoard.getRow(2).getField(4).getFinalValue() == 3);
//		assertTrue(oneGameBoard.getRow(2).getField(5).getFinalValue() == 4);
//		assertTrue(oneGameBoard.getRow(2).getField(6).getFinalValue() == 7);
//		assertTrue(oneGameBoard.getRow(2).getField(7).getFinalValue() == 1);
//		assertTrue(oneGameBoard.getRow(2).getField(8).getFinalValue() == 5);
		
//		assertTrue(oneGameBoard.getRow(3).getField(0).getFinalValue() == 3);
//		assertTrue(oneGameBoard.getRow(3).getField(1).getFinalValue() == 7);
//		assertTrue(oneGameBoard.getRow(3).getField(2).getFinalValue() == 6);
//		assertTrue(oneGameBoard.getRow(3).getField(3).getFinalValue() == 5);
//		assertTrue(oneGameBoard.getRow(3).getField(4).getFinalValue() == 4);
//		assertTrue(oneGameBoard.getRow(3).getField(5).getFinalValue() == 8);
//		assertTrue(oneGameBoard.getRow(3).getField(6).getFinalValue() == 1);
//		assertTrue(oneGameBoard.getRow(3).getField(7).getFinalValue() == 9);
//		assertTrue(oneGameBoard.getRow(3).getField(8).getFinalValue() == 2);
		
//		assertTrue(oneGameBoard.getRow(4).getField(0).getFinalValue() == 5);
//		assertTrue(oneGameBoard.getRow(4).getField(1).getFinalValue() == 8);
//		assertTrue(oneGameBoard.getRow(4).getField(2).getFinalValue() == 1);
//		assertTrue(oneGameBoard.getRow(4).getField(3).getFinalValue() == 2);
//		assertTrue(oneGameBoard.getRow(4).getField(4).getFinalValue() == 9);
//		assertTrue(oneGameBoard.getRow(4).getField(5).getFinalValue() == 3);
//		assertTrue(oneGameBoard.getRow(4).getField(6).getFinalValue() == 4);
//		assertTrue(oneGameBoard.getRow(4).getField(7).getFinalValue() == 6);
//		assertTrue(oneGameBoard.getRow(4).getField(8).getFinalValue() == 7);
		
//		assertTrue(oneGameBoard.getRow(5).getField(0).getFinalValue() == 4);
//		assertTrue(oneGameBoard.getRow(5).getField(1).getFinalValue() == 2);
//		assertTrue(oneGameBoard.getRow(5).getField(2).getFinalValue() == 9);
//		assertTrue(oneGameBoard.getRow(5).getField(3).getFinalValue() == 7);
//		assertTrue(oneGameBoard.getRow(5).getField(4).getFinalValue() == 1);
//		assertTrue(oneGameBoard.getRow(5).getField(5).getFinalValue() == 6);
//		assertTrue(oneGameBoard.getRow(5).getField(6).getFinalValue() == 8);
//		assertTrue(oneGameBoard.getRow(5).getField(7).getFinalValue() == 5);
//		assertTrue(oneGameBoard.getRow(5).getField(8).getFinalValue() == 3);
		
//		assertTrue(oneGameBoard.getRow(6).getField(0).getFinalValue() == 2);
//		assertTrue(oneGameBoard.getRow(6).getField(1).getFinalValue() == 1);
//		assertTrue(oneGameBoard.getRow(6).getField(2).getFinalValue() == 3);
//		assertTrue(oneGameBoard.getRow(6).getField(3).getFinalValue() == 4);
//		assertTrue(oneGameBoard.getRow(6).getField(4).getFinalValue() == 7);
//		assertTrue(oneGameBoard.getRow(6).getField(5).getFinalValue() == 5);
//		assertTrue(oneGameBoard.getRow(6).getField(6).getFinalValue() == 9);
//		assertTrue(oneGameBoard.getRow(6).getField(7).getFinalValue() == 8);
//		assertTrue(oneGameBoard.getRow(6).getField(8).getFinalValue() == 6);
		
//		assertTrue(oneGameBoard.getRow(7).getField(0).getFinalValue() == 8);
//		assertTrue(oneGameBoard.getRow(7).getField(1).getFinalValue() == 9);
//		assertTrue(oneGameBoard.getRow(7).getField(2).getFinalValue() == 4);
//		assertTrue(oneGameBoard.getRow(7).getField(3).getFinalValue() == 3);
//		assertTrue(oneGameBoard.getRow(7).getField(4).getFinalValue() == 6);
//		assertTrue(oneGameBoard.getRow(7).getField(5).getFinalValue() == 2);
//		assertTrue(oneGameBoard.getRow(7).getField(6).getFinalValue() == 5);
//		assertTrue(oneGameBoard.getRow(7).getField(7).getFinalValue() == 7);
//		assertTrue(oneGameBoard.getRow(7).getField(8).getFinalValue() == 1);
	
//		assertTrue(oneGameBoard.getRow(8).getField(0).getFinalValue() == 6);
//		assertTrue(oneGameBoard.getRow(8).getField(1).getFinalValue() == 5);
//		assertTrue(oneGameBoard.getRow(8).getField(2).getFinalValue() == 7);
//		assertTrue(oneGameBoard.getRow(8).getField(3).getFinalValue() == 9);
//		assertTrue(oneGameBoard.getRow(8).getField(4).getFinalValue() == 8);
//		assertTrue(oneGameBoard.getRow(8).getField(5).getFinalValue() == 1);
//		assertTrue(oneGameBoard.getRow(8).getField(6).getFinalValue() == 2);
//		assertTrue(oneGameBoard.getRow(8).getField(7).getFinalValue() == 3);
//		assertTrue(oneGameBoard.getRow(8).getField(8).getFinalValue() == 4);
//	}
	
//	/**
//	 * Tests the method for comparing arrays, by comparing twelve arrays and checking the results.
//	 */
//	@Test
//	public void selftest_CompareIntegerArrays(){		
//		int[] oneIntArray = new int[]{3, 3, 3, 3, 3, 3, 3, 3, 3};
//		int[] twoIntArray = new int[]{3, 3, 3, 3, 3, 3, 3, 3, 3};
	
//		int[] threeIntArray = new int[]{7, 7, 7, 7, 7, 7, 7, 7, 7};
//		int[] fourIntArray = new int[]{7, 7, 7, 7, 7, 7, 7, 7, 7};
		
//		int[] fiveIntArray = new int[]{7, 3, 5, 9, 3, 5, 6, 1, 9};
//		int[] sixIntArray = new int[]{7, 3, 5, 9, 3, 5, 6, 1, 9};
		
//		int[] sevenIntArray = new int[]{2, 5, 8, 7, 6, 1, 2, 3, 4};
//		int[] eightIntArray = new int[]{2, 5, 8, 7, 6, 1, 2, 3, 4};
		
//		int[] nineIntArray = new int[]{7, 3, 5, 9, 3, 5, 6, 1};
//		int[] tenIntArray = new int[]{7, 3, 5, 9, 3, 5, 6, 1, 9};
		
//		int[] elevenIntArray = new int[]{2, 5, 8, 7, 6, 1, 2, 3, 4, 2, 3, 4};
//		int[] twelveIntArray = new int[]{2, 5, 8, 7, 6, 1, 2, 3, 4, 2, 3, 8};
		
//		assertTrue(compareArrays(oneIntArray, twoIntArray));
		
//		assertTrue(compareArrays(threeIntArray, fourIntArray));
		
//		assertTrue(compareArrays(fiveIntArray, sixIntArray));
		
//		assertTrue(compareArrays(sevenIntArray, eightIntArray));
		
//		assertFalse(compareArrays(oneIntArray, threeIntArray));
//		assertFalse(compareArrays(oneIntArray, fiveIntArray));
//		assertFalse(compareArrays(oneIntArray, sevenIntArray));
		
//		assertFalse(compareArrays(threeIntArray, fiveIntArray));
//		assertFalse(compareArrays(threeIntArray, sevenIntArray));
		
//		assertFalse(compareArrays(fiveIntArray, sevenIntArray));
		
//		assertFalse(compareArrays(nineIntArray, tenIntArray));
		
//		assertFalse(compareArrays(elevenIntArray, twelveIntArray));
//	}
	
//	/**
//	 * Tests the method for comparing fields, by comparing the fields of two GameBoards, that are different and checking the results.
//	 */
//	@Test
//	public void selftest_CompareFields(){
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/CompareFieldsTest1.sud");
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/CompareFieldsTest2.sud");
		
//		assertTrue(compareFields(oneGameBoard.getField(0,0), twoGameBoard.getField(0,0)));
//		assertTrue(compareFields(oneGameBoard.getField(1,0), twoGameBoard.getField(1,0)));
//		assertTrue(compareFields(oneGameBoard.getField(2,0), twoGameBoard.getField(2,0)));
//		assertTrue(compareFields(oneGameBoard.getField(3,0), twoGameBoard.getField(3,0)));
//		assertTrue(compareFields(oneGameBoard.getField(4,0), twoGameBoard.getField(4,0)));
//		assertFalse(compareFields(oneGameBoard.getField(5,0), twoGameBoard.getField(5,0)));
//		assertTrue(compareFields(oneGameBoard.getField(6,0), twoGameBoard.getField(6,0)));
//		assertTrue(compareFields(oneGameBoard.getField(7,0), twoGameBoard.getField(7,0)));
//		assertFalse(compareFields(oneGameBoard.getField(8,0), twoGameBoard.getField(8,0)));
		
//		assertTrue(compareFields(oneGameBoard.getField(0,1), twoGameBoard.getField(0,1)));
//		assertFalse(compareFields(oneGameBoard.getField(1,1), twoGameBoard.getField(1,1)));
//		assertFalse(compareFields(oneGameBoard.getField(2,1), twoGameBoard.getField(2,1)));
//		assertTrue(compareFields(oneGameBoard.getField(3,1), twoGameBoard.getField(3,1)));
//		assertTrue(compareFields(oneGameBoard.getField(4,1), twoGameBoard.getField(4,1)));
//		assertTrue(compareFields(oneGameBoard.getField(5,1), twoGameBoard.getField(5,1)));
//		assertFalse(compareFields(oneGameBoard.getField(6,1), twoGameBoard.getField(6,1)));
//		assertFalse(compareFields(oneGameBoard.getField(7,1), twoGameBoard.getField(7,1)));
//		assertFalse(compareFields(oneGameBoard.getField(8,1), twoGameBoard.getField(8,1)));
		
//		assertTrue(compareFields(oneGameBoard.getField(0,2), twoGameBoard.getField(0,2)));
//		assertFalse(compareFields(oneGameBoard.getField(1,2), twoGameBoard.getField(1,2)));
//		assertFalse(compareFields(oneGameBoard.getField(2,2), twoGameBoard.getField(2,2)));
//		assertFalse(compareFields(oneGameBoard.getField(3,2), twoGameBoard.getField(3,2)));
//		assertFalse(compareFields(oneGameBoard.getField(4,2), twoGameBoard.getField(4,2)));
//		assertTrue(compareFields(oneGameBoard.getField(5,2), twoGameBoard.getField(5,2)));
//		assertFalse(compareFields(oneGameBoard.getField(6,2), twoGameBoard.getField(6,2)));
//		assertTrue(compareFields(oneGameBoard.getField(7,2), twoGameBoard.getField(7,2)));
//		assertTrue(compareFields(oneGameBoard.getField(8,2), twoGameBoard.getField(8,2)));
		
//		assertTrue(compareFields(oneGameBoard.getField(0,3), twoGameBoard.getField(0,3)));
//		assertTrue(compareFields(oneGameBoard.getField(1,3), twoGameBoard.getField(1,3)));
//		assertTrue(compareFields(oneGameBoard.getField(2,3), twoGameBoard.getField(2,3)));
//		assertTrue(compareFields(oneGameBoard.getField(3,3), twoGameBoard.getField(3,3)));
//		assertFalse(compareFields(oneGameBoard.getField(4,3), twoGameBoard.getField(4,3)));
//		assertTrue(compareFields(oneGameBoard.getField(5,3), twoGameBoard.getField(5,3)));
//		assertTrue(compareFields(oneGameBoard.getField(6,3), twoGameBoard.getField(6,3)));
//		assertTrue(compareFields(oneGameBoard.getField(7,3), twoGameBoard.getField(7,3)));
//		assertFalse(compareFields(oneGameBoard.getField(8,3), twoGameBoard.getField(8,3)));
		
//		assertTrue(compareFields(oneGameBoard.getField(0,4), twoGameBoard.getField(0,4)));
//		assertTrue(compareFields(oneGameBoard.getField(1,4), twoGameBoard.getField(1,4)));
//		assertTrue(compareFields(oneGameBoard.getField(2,4), twoGameBoard.getField(2,4)));
//		assertTrue(compareFields(oneGameBoard.getField(3,4), twoGameBoard.getField(3,4)));
//		assertTrue(compareFields(oneGameBoard.getField(4,4), twoGameBoard.getField(4,4)));
//		assertTrue(compareFields(oneGameBoard.getField(5,4), twoGameBoard.getField(5,4)));
//		assertFalse(compareFields(oneGameBoard.getField(6,4), twoGameBoard.getField(6,4)));
//		assertFalse(compareFields(oneGameBoard.getField(7,4), twoGameBoard.getField(7,4)));
//		assertFalse(compareFields(oneGameBoard.getField(8,4), twoGameBoard.getField(8,4)));
		
//		assertTrue(compareFields(oneGameBoard.getField(0,5), twoGameBoard.getField(0,5)));
//		assertTrue(compareFields(oneGameBoard.getField(1,5), twoGameBoard.getField(1,5)));
//		assertTrue(compareFields(oneGameBoard.getField(2,5), twoGameBoard.getField(2,5)));
//		assertTrue(compareFields(oneGameBoard.getField(3,5), twoGameBoard.getField(3,5)));
//		assertTrue(compareFields(oneGameBoard.getField(4,5), twoGameBoard.getField(4,5)));
//		assertTrue(compareFields(oneGameBoard.getField(5,5), twoGameBoard.getField(5,5)));
//		assertTrue(compareFields(oneGameBoard.getField(6,5), twoGameBoard.getField(6,5)));
//		assertFalse(compareFields(oneGameBoard.getField(7,5), twoGameBoard.getField(7,5)));
//		assertTrue(compareFields(oneGameBoard.getField(8,5), twoGameBoard.getField(8,5)));
		
//		assertTrue(compareFields(oneGameBoard.getField(0,6), twoGameBoard.getField(0,6)));
//		assertTrue(compareFields(oneGameBoard.getField(1,6), twoGameBoard.getField(1,6)));
//		assertFalse(compareFields(oneGameBoard.getField(2,6), twoGameBoard.getField(2,6)));
//		assertTrue(compareFields(oneGameBoard.getField(3,6), twoGameBoard.getField(3,6)));
//		assertFalse(compareFields(oneGameBoard.getField(4,6), twoGameBoard.getField(4,6)));
//		assertFalse(compareFields(oneGameBoard.getField(5,6), twoGameBoard.getField(5,6)));
//		assertFalse(compareFields(oneGameBoard.getField(6,6), twoGameBoard.getField(6,6)));
//		assertFalse(compareFields(oneGameBoard.getField(7,6), twoGameBoard.getField(7,6)));
//		assertFalse(compareFields(oneGameBoard.getField(8,6), twoGameBoard.getField(8,6)));
		
//		assertFalse(compareFields(oneGameBoard.getField(0,7), twoGameBoard.getField(0,7)));
//		assertTrue(compareFields(oneGameBoard.getField(1,7), twoGameBoard.getField(1,7)));
//		assertTrue(compareFields(oneGameBoard.getField(2,7), twoGameBoard.getField(2,7)));
//		assertFalse(compareFields(oneGameBoard.getField(3,7), twoGameBoard.getField(3,7)));
//		assertTrue(compareFields(oneGameBoard.getField(4,7), twoGameBoard.getField(4,7)));
//		assertFalse(compareFields(oneGameBoard.getField(5,7), twoGameBoard.getField(5,7)));
//		assertFalse(compareFields(oneGameBoard.getField(6,7), twoGameBoard.getField(6,7)));
//		assertFalse(compareFields(oneGameBoard.getField(7,7), twoGameBoard.getField(7,7)));
//		assertTrue(compareFields(oneGameBoard.getField(8,7), twoGameBoard.getField(8,7)));
		
//		assertTrue(compareFields(oneGameBoard.getField(0,8), twoGameBoard.getField(0,8)));
//		assertTrue(compareFields(oneGameBoard.getField(1,8), twoGameBoard.getField(1,8)));
//		assertTrue(compareFields(oneGameBoard.getField(2,8), twoGameBoard.getField(2,8)));
//		assertTrue(compareFields(oneGameBoard.getField(3,8), twoGameBoard.getField(3,8)));
//		assertTrue(compareFields(oneGameBoard.getField(4,8), twoGameBoard.getField(4,8)));
//		assertFalse(compareFields(oneGameBoard.getField(5,8), twoGameBoard.getField(5,8)));
//		assertTrue(compareFields(oneGameBoard.getField(6,8), twoGameBoard.getField(6,8)));
//		assertTrue(compareFields(oneGameBoard.getField(7,8), twoGameBoard.getField(7,8)));
//		assertFalse(compareFields(oneGameBoard.getField(8,8), twoGameBoard.getField(8,8)));
//	}
	
//	/**
//	 * Tests the method for comparing lists, by comparing fourteen lists.
//	 */
//	@Test
//	public void selftest_CompareLists(){		
//		List<Integer> oneIntArray = new ArrayList<Integer>();
//		oneIntArray.add(3);
//		oneIntArray.add(3);
//		oneIntArray.add(3);
//		oneIntArray.add(3);
//		oneIntArray.add(3);
//		oneIntArray.add(3);
//		oneIntArray.add(3);
//		oneIntArray.add(3);
//		oneIntArray.add(3);
//		List<Integer> twoIntArray = new ArrayList<Integer>();
//		twoIntArray.add(3);
//		twoIntArray.add(3);
//		twoIntArray.add(3);
//		twoIntArray.add(3);
//		twoIntArray.add(3);
//		twoIntArray.add(3);
//		twoIntArray.add(3);
//		twoIntArray.add(3);
//		twoIntArray.add(3);
	
//		List<Integer> threeIntArray = new ArrayList<Integer>();
//		threeIntArray.add(7);
//		threeIntArray.add(7);
//		threeIntArray.add(7);
//		threeIntArray.add(7);
//		threeIntArray.add(7);
//		threeIntArray.add(7);
//		threeIntArray.add(7);
//		threeIntArray.add(7);
//		threeIntArray.add(7);
//		List<Integer> fourIntArray = new ArrayList<Integer>();
//		fourIntArray.add(7);
//		fourIntArray.add(7);
//		fourIntArray.add(7);
//		fourIntArray.add(7);
//		fourIntArray.add(7);
//		fourIntArray.add(7);
//		fourIntArray.add(7);
//		fourIntArray.add(7);
//		fourIntArray.add(7);
		
//		List<Integer> fiveIntArray = new ArrayList<Integer>();
//		fiveIntArray.add(7);
//		fiveIntArray.add(3);
//		fiveIntArray.add(5);
//		fiveIntArray.add(9);
//		fiveIntArray.add(3);
//		fiveIntArray.add(5);
//		fiveIntArray.add(6);
//		fiveIntArray.add(1);
//		fiveIntArray.add(9);
//		List<Integer> sixIntArray = new ArrayList<Integer>();
//		sixIntArray.add(7);
//		sixIntArray.add(3);
//		sixIntArray.add(5);
//		sixIntArray.add(9);
//		sixIntArray.add(3);
//		sixIntArray.add(5);
//		sixIntArray.add(6);
//		sixIntArray.add(1);
//		sixIntArray.add(9);
		
//		List<Integer> sevenIntArray = new ArrayList<Integer>();
//		sevenIntArray.add(2);
//		sevenIntArray.add(5);
//		sevenIntArray.add(8);
//		sevenIntArray.add(7);
//		sevenIntArray.add(6);
//		sevenIntArray.add(1);
//		sevenIntArray.add(2);
//		sevenIntArray.add(3);
//		sevenIntArray.add(4);
//		List<Integer> eightIntArray = new ArrayList<Integer>();
//		eightIntArray.add(2);
//		eightIntArray.add(5);
//		eightIntArray.add(8);
//		eightIntArray.add(7);
//		eightIntArray.add(6);
//		eightIntArray.add(1);
//		eightIntArray.add(2);
//		eightIntArray.add(3);
//		eightIntArray.add(4);
		
//		List<Integer> nineIntArray = new ArrayList<Integer>();
//		nineIntArray.add(7);
//		nineIntArray.add(3);
//		nineIntArray.add(5);
//		nineIntArray.add(9);
//		nineIntArray.add(3);
//		nineIntArray.add(5);
//		nineIntArray.add(6);
//		nineIntArray.add(1);
//		List<Integer> tenIntArray = new ArrayList<Integer>();
//		tenIntArray.add(7);
//		tenIntArray.add(3);
//		tenIntArray.add(5);
//		tenIntArray.add(9);
//		tenIntArray.add(3);
//		tenIntArray.add(5);
//		tenIntArray.add(6);
//		tenIntArray.add(1);
//		tenIntArray.add(9);
		
//		List<Integer> elevenIntArray = new ArrayList<Integer>();
//		elevenIntArray.add(2);
//		elevenIntArray.add(5);
//		elevenIntArray.add(8);
//		elevenIntArray.add(7);
//		elevenIntArray.add(6);
//		elevenIntArray.add(1);
//		elevenIntArray.add(2);
//		elevenIntArray.add(3);
//		elevenIntArray.add(4);
//		elevenIntArray.add(2);
//		elevenIntArray.add(3);
//		elevenIntArray.add(4);
//		List<Integer> twelveIntArray = new ArrayList<Integer>();
//		twelveIntArray.add(2);
//		twelveIntArray.add(5);
//		twelveIntArray.add(8);
//		twelveIntArray.add(7);
//		twelveIntArray.add(6);
//		twelveIntArray.add(1);
//		twelveIntArray.add(2);
//		twelveIntArray.add(3);
//		twelveIntArray.add(4);
//		twelveIntArray.add(2);
//		twelveIntArray.add(3);
//		twelveIntArray.add(8);
		
//		List<Integer> thirteenIntArray = new ArrayList<Integer>();
//		elevenIntArray.add(2);
//		elevenIntArray.add(5);
//		elevenIntArray.add(8);
//		elevenIntArray.add(7);
//		elevenIntArray.add(6);
//		elevenIntArray.add(1);
//		elevenIntArray.add(2);
//		elevenIntArray.add(3);
//		elevenIntArray.add(4);
//		elevenIntArray.add(2);
//		elevenIntArray.add(3);
//		elevenIntArray.add(4);
//		List<Integer> fourteenIntArray = new ArrayList<Integer>();
//		twelveIntArray.add(2);
//		twelveIntArray.add(5);
//		twelveIntArray.add(8);
//		twelveIntArray.add(7);
//		twelveIntArray.add(6);
//		twelveIntArray.add(1);
//		twelveIntArray.add(2);
//		twelveIntArray.add(3);
//		twelveIntArray.add(4);
//		twelveIntArray.add(2);
//		twelveIntArray.add(3);
//		twelveIntArray.add(4);
		
//		assertTrue(compareLists(oneIntArray, twoIntArray));
		
//		assertTrue(compareLists(threeIntArray, fourIntArray));
		
//		assertTrue(compareLists(fiveIntArray, sixIntArray));
		
//		assertTrue(compareLists(sevenIntArray, eightIntArray));
		
//		assertFalse(compareLists(oneIntArray, threeIntArray));
//		assertFalse(compareLists(oneIntArray, fiveIntArray));
//		assertFalse(compareLists(oneIntArray, sevenIntArray));
		
//		assertFalse(compareLists(threeIntArray, fiveIntArray));
//		assertFalse(compareLists(threeIntArray, sevenIntArray));
		
//		assertFalse(compareLists(fiveIntArray, sevenIntArray));
		
//		assertFalse(compareLists(nineIntArray, tenIntArray));
		
//		assertFalse(compareLists(elevenIntArray, twelveIntArray));
		
//		assertTrue(compareLists(thirteenIntArray, fourteenIntArray));
//	}
	
//	/**
//	 * Tests the method for comparing the fields of two GameBoards, by comparing eighteen identical and eighteen different GameBoards.
//	 */
//	@Test
//	public void selftest_CompareGameBoards(){
//		GameBoard oneGameBoard;
//		GameBoard twoGameBoard;
		
//		for(int i = 2; i <= 19; i++){
//			oneGameBoard = loadSudoku("src/test/resources/Test" + i + ".1.before.sud");
//			twoGameBoard = loadSudoku("src/test/resources/Test" + i + ".3.before.sud");
			
//			assertTrue(compareGameBoards(oneGameBoard, twoGameBoard));
			
//			oneGameBoard = loadSudoku("src/test/resources/Test" + i + ".1.before.sud");
//			twoGameBoard = loadSudoku("src/test/resources/Test" + i + ".1.after.sud");
			
//			assertFalse(compareGameBoards(oneGameBoard, twoGameBoard));
//		}
//	}
//}