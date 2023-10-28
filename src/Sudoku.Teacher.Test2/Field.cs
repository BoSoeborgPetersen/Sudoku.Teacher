//import static org.junit.Assert.*;

//import java.util.ArrayList;
//import java.util.List;

//import org.junit.After;
//import org.junit.Before;
//import org.junit.Test;

//import sudoku.model.Field;
//import sudoku.model.GameBoard;

///**
// * Test of the Field class.
// */
//public class TestField {
//	//Constant for holding the x position of the test field.
//	private final int xPosition = 3;//0-8.
	
//	//Constant for holding the y position of the test field.
//	private final int yPosition = 7;//0-8.
	
//	//Constant for holding a GameBoard, which is given to the field initializer, which is required.
//	private final GameBoard oneGameBoard = new GameBoard(true);
	
//	//Variable for holding the field to be tested.
//	private Field oneField;
	
//	//Variable for holding possible values (candidates), used by the tests.
//	private List<Integer> possibleValuesList;
	
//	//Constant for holding the first number, used by the tests.
//	private final int twoNumber = 4;//0-8.
	
//	//Constant for holding the second number, used by the tests.
//	private final int oneNumber = 2;//0-8.
	
//	/**
//	 * Creates the field with the x and y position.
//	 */
//	@Before
//	public void setUp(){
//		oneField = new Field(oneGameBoard, xPosition, yPosition);
//	}
	
//	/**
//	 * Sets the variables holding the test field and test possible values (candidates) to null, 
//	 * to make sure the same field and possible values (candidates) are not used in different tests.
//	 */
//	@After
//	public void tearDown(){
//		oneField = null;
//		possibleValuesList = null;
//	}
	
//	/**
//	 * It is tested that the field is initialized correctly.
//	 */
//	@Test
//	public void initialState(){
//		assertTrue(oneField.getXPosition() == xPosition);
//		assertTrue(oneField.x() == xPosition);
//		assertTrue(oneField.getPosition(true) == xPosition);
//		assertTrue(oneField.getYPosition() == yPosition);
//		assertTrue(oneField.y() == yPosition);
//		assertTrue(oneField.getPosition(false) == yPosition);
//		assertTrue(oneField.getJoinedPosition() == xPosition + (yPosition * 9));
//		assertTrue(oneField.getJP() == xPosition + (yPosition * 9));
//		assertTrue(oneField.getGameBoard() == oneGameBoard);
		
		
//		assertTrue(oneField.getFinalValue() == 0);
//		assertTrue(oneField.getPossibleValuesListLength() == 9);
//		assertTrue(oneField.getPVLL() == 9);
		
//		possibleValuesList = oneField.getPossibleValuesList();
//		for(int i = 0; i < possibleValuesList.size(); i++){
//			assertTrue(possibleValuesList.get(i) == i + 1);
//		}
		
//		possibleValuesList = oneField.getPVL();
//		for(int i = 0; i < possibleValuesList.size(); i++){
//			assertTrue(possibleValuesList.get(i) == i + 1);
//		}
		
//		assertTrue(oneField.isSolved() == false);
		
//		for(int i = 1; i <= 9; i++){
//			assertTrue(oneField.hasPossibleValue(i) == true);
//		}
//	}
	
//	/**
//	 * Tests that the method for setting the solved state of the field works correctly.
//	 */
//	@Test
//	public void solvedSetter(){
//		oneField.setSolved(true);
		
//		assertTrue(oneField.isSolved() == true);
		
//		oneField.setSolved(false);
		
//		assertTrue(oneField.isSolved() == false);
//	}
	
//	/**
//	 * Tests that the method for setting the final value of the field works correctly.
//	 */
//	@Test
//	public void setFinalValue(){
//		oneField.setFinalValue(oneNumber);
		
//		assertTrue(oneField.getFinalValue() == oneNumber);
		
//		oneField.setFinalValue(twoNumber);
		
//		assertTrue(oneField.getFinalValue() == twoNumber);
//	}
	
//	/**
//	 * Tests that the method for setting whether or not the field has the possible value (candidate) works correctly.
//	 */
//	@Test
//	public void setPossibleValue(){
//		oneField.setPossibleValue(oneNumber, true);
		
//		assertTrue(oneField.hasPossibleValue(oneNumber) == true);
		
//		oneField.setPossibleValue(twoNumber, false);
		
//		assertTrue(oneField.hasPossibleValue(twoNumber)== false);
//	}
	
//	/**
//	 * Tests that the method for solving the field with the given possible value (candidate) works correctly.
//	 */
//	@Test
//	public void setSolvedValue(){
//		oneField.setSolvedValue(oneNumber);
		
//		assertTrue(oneField.getFinalValue() == oneNumber);
		
//		assertTrue(oneField.isSolved() == true);
		
//		for(int i = 1; i <= 9; i++){
//			if(i == oneNumber){
//				assertTrue(oneField.hasPossibleValue(i));
//			}else{
//				assertFalse(oneField.hasPossibleValue(i));
//			}		
//		}
//	}
	
//	/**
//	 * Tests that the method for removing the given possible value (candidate) from the field works correctly.
//	 */
//	@Test
//	public void removePossibleValue(){
//		oneField.removePossibleValue(oneNumber);
		
//		for(int i = 1; i <= 9; i++){
//			if(i == oneNumber){
//				assertFalse(oneField.hasPossibleValue(i));
//			}else{
//				assertTrue(oneField.hasPossibleValue(i));
//			}		
//		}
//	}
	
//	/**
//	 * Tests that the method for removing the given possible values (candidates) from the field works correctly.
//	 */
//	@Test
//	public void removePossibleValues(){
//		List<Integer> oneList = new ArrayList<Integer>();
//		oneList.add(1);
//		oneList.add(2);
//		oneList.add(4);
//		oneList.add(5);
//		oneList.add(7);
//		oneList.add(8);
		
//		oneField.removePossibleValues(oneList);
		
//		for(int i = 1; i <= 9; i++){
//			if(oneList.contains(i)){
//				assertFalse(oneField.hasPossibleValue(i));
//			}else{
//				assertTrue(oneField.hasPossibleValue(i));
//			}		
//		}
//	}
	
//	/**
//	 * Tests that the method for removing all the possible values (candidates) not given works correctly.
//	 */
//	@Test
//	public void removeOtherPossibleValues(){
//		List<Integer> oneList = new ArrayList<Integer>();
//		oneList.add(3);
//		oneList.add(6);
//		oneList.add(9);
		
//		oneField.removeOtherPossibleValues(oneList);
		
//		for(int i = 1; i <= 9; i++){
//			if(oneList.contains(i)){
//				assertTrue(oneField.hasPossibleValue(i));
//			}else{
//				assertFalse(oneField.hasPossibleValue(i));
//			}
//		}
//	}

//	/**
//	 * Tests that the methods for getting and setting the color of the possible value (candidate) works correctly.
//	 */
//	@Test
//	public void getANDsetPossibleValueColor(){
//		for(int i = 1; i <= 9; i++){
//			assertTrue(oneField.getPossibleValueColor(i) == 0);
//		}
		
//		oneField.setPossibleValueColor(5, 3);
		
//		for(int i = 1; i <= 9; i++){
//			if(i == 5){
//				assertTrue(oneField.getPossibleValueColor(i) == 3);
//			}else{
//				assertTrue(oneField.getPossibleValueColor(i) == 0);
//			}
//		}
//	}
	
//	/**
//	 * Tests that the methods for setting the color of the possible values (candidates) works correctly.
//	 */
//	@Test
//	public void setPossibleValuesColorsList(){
//		for(int i = 1; i <= 9; i++){
//			assertTrue(oneField.getPossibleValueColor(i) == 0);
//		}
		
//		List<Integer> oneList = new ArrayList<Integer>();
//		oneList.add(1);
//		oneList.add(3);
//		oneList.add(5);
//		oneList.add(7);
//		oneList.add(9);
		
//		oneField.setPossibleValuesColorsList(oneList, 4);
		
//		for(int i = 1; i <= 9; i++){
//			if(oneList.contains(i)){
//				assertTrue(oneField.getPossibleValueColor(i) == 4);
//			}else{
//				assertTrue(oneField.getPossibleValueColor(i) == 0);
//			}
//		}
//	}
	
//	/**
//	 * Tests that the methods for setting the color of the possible values (candidates) not given, works correctly.
//	 */
//	@Test
//	public void setOtherPossibleValuesColorsList(){
//		for(int i = 1; i <= 9; i++){
//			assertTrue(oneField.getPossibleValueColor(i) == 0);
//		}
		
//		List<Integer> oneList = new ArrayList<Integer>();
//		oneList.add(5);
//		oneList.add(6);
//		oneList.add(7);
		
//		oneField.setOtherPossibleValuesColorsList(oneList, 2);
		
//		for(int i = 1; i <= 9; i++){
//			if(oneList.contains(i)){
//				assertTrue(oneField.getPossibleValueColor(i) == 0);
//			}else{
//				assertTrue(oneField.getPossibleValueColor(i) == 2);
//			}
//		}
//	}
	
//	/**
//	 * Tests that the methods for getting and setting the color of the field works correctly.
//	 */
//	@Test
//	public void getANDsetColor(){
//		assertTrue(oneField.getColor() == 0);
		
//		oneField.setColor(3);
		
//		assertTrue(oneField.getColor() == 3);
//	}
	
//	/**
//	 * Tests that the methods for getting the color of the possible values (candidates), works correctly.
//	 */
//	@Test
//	public void getPossibleValueColors(){
//		int[] oneList = oneField.getPossibleValueColors();
		
//		for(int i = 1; i <= 9; i++){
//			assertTrue(oneList[i - 1] == 0);
//		}
		
//		oneField.setPossibleValueColor(3, 3);
		
//		for(int i = 1; i <= 9; i++){
//			if(i == 3){
//				assertTrue(oneList[i - 1] == 3);
//			}else{
//				assertTrue(oneList[i - 1] == 0);
//			}
//		}
//	}
	
//	/**
//	 * Tests that the methods for checking, that the field has the given amount of the possible values (candidates),
//	 * from the given list, works correctly.
//	 */
//	@Test
//	public void hasAmountPossibleValuesList(){
//		List<Integer> oneList = new ArrayList<Integer>();
//		oneList.add(2);
//		oneList.add(5);
//		oneList.add(6);
//		oneList.add(8);
		
//		assertTrue(oneField.hasAmountPossibleValuesList(oneList, 4));
		
//		oneField.removePossibleValue(1);
//		oneField.removePossibleValue(3);
//		oneField.removePossibleValue(4);
//		oneField.removePossibleValue(7);
//		oneField.removePossibleValue(9);
		
//		assertTrue(oneField.hasAmountPossibleValuesList(oneList, 4));
		
//		oneField.removePossibleValue(5);
		
//		assertFalse(oneField.hasAmountPossibleValuesList(oneList, 4));
//		assertTrue(oneField.hasAmountPossibleValuesList(oneList, 3));
//		assertFalse(oneField.hasAmountPossibleValuesList(oneList, 0));
		
//		oneField.removePossibleValue(2);
//		oneField.removePossibleValue(6);
//		oneField.removePossibleValue(8);
		
//		assertTrue(oneField.hasAmountPossibleValuesList(oneList, 0));
//	}
	
//	/**
//	 * Tests that the methods for checking, that the field at least has the given amount of the possible values (candidates),
//	 * from the given list, works correctly.
//	 */
//	@Test
//	public void hasSomePossibleValuesList(){
//		List<Integer> oneList = new ArrayList<Integer>();
//		oneList.add(2);
//		oneList.add(5);
//		oneList.add(6);
//		oneList.add(8);
		
//		assertTrue(oneField.hasSomePossibleValuesList(oneList, 4));
		
//		oneField.removePossibleValue(1);
//		oneField.removePossibleValue(3);
//		oneField.removePossibleValue(4);
//		oneField.removePossibleValue(7);
//		oneField.removePossibleValue(9);
		
//		assertTrue(oneField.hasSomePossibleValuesList(oneList, 4));
		
//		oneField.removePossibleValue(5);
		
//		assertFalse(oneField.hasSomePossibleValuesList(oneList, 4));
//		assertTrue(oneField.hasSomePossibleValuesList(oneList, 3));
//		assertTrue(oneField.hasSomePossibleValuesList(oneList, 0));
		
//		oneField.removePossibleValue(2);
//		oneField.removePossibleValue(6);
//		oneField.removePossibleValue(8);
		
//		assertTrue(oneField.hasSomePossibleValuesList(oneList, 0));
//	}
	
//	/**
//	 * Tests that the methods for checking, that the field at least has the given amount of the possible values (candidates),
//	 * not in the given list, works correctly.
//	 */
//	@Test
//	public void hasSomeOtherPossibleValuesList(){
//		List<Integer> oneList = new ArrayList<Integer>();
//		oneList.add(2);
//		oneList.add(5);
//		oneList.add(6);
//		oneList.add(8);
		
//		assertTrue(oneField.hasSomeOtherPossibleValuesList(oneList, 5));
		
//		oneField.removePossibleValue(2);
//		oneField.removePossibleValue(5);
//		oneField.removePossibleValue(6);
//		oneField.removePossibleValue(8);
		
//		assertTrue(oneField.hasSomeOtherPossibleValuesList(oneList, 5));
		
//		oneField.removePossibleValue(4);
		
//		assertFalse(oneField.hasSomeOtherPossibleValuesList(oneList, 5));
//		assertTrue(oneField.hasSomeOtherPossibleValuesList(oneList, 4));
//		assertTrue(oneField.hasSomeOtherPossibleValuesList(oneList, 0));
		
//		oneField.removePossibleValue(1);
//		oneField.removePossibleValue(3);
//		oneField.removePossibleValue(7);
//		oneField.removePossibleValue(9);
		
//		assertTrue(oneField.hasSomeOtherPossibleValuesList(oneList, 0));
//	}
//}