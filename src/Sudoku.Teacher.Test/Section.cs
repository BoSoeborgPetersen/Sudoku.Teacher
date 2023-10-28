//import static org.junit.Assert.*;

//import java.util.ArrayList;
//import java.util.List;

//import sudoku.model.Column;
//import sudoku.model.Field;
//import sudoku.model.GameBoard;
//import sudoku.model.HSection;
//import sudoku.model.Line;
//import sudoku.model.Row;
//import sudoku.model.VSection;

//import org.junit.After;
//import org.junit.Before;
//import org.junit.Test;

///**
// * Test of the classes that extends the abstract Section class.
// */
//public class TestSection {
//	//Variable for holding the horizontal section to be tested.
//	private HSection oneHSection;
	
//	//Variable for holding the vertical section to be tested.
//	private VSection oneVSection;
	
//	//Constant for holding a GameBoard, which is given to the section initializers, which is required.
//	private final GameBoard oneGameBoard = new GameBoard(true);
	
//	//Constant for holding the x position of the test horizontal section.
//	private final int hXPosition = 2;//0-2.
	
//	//Constant for holding the y position of the test horizontal section.
//	private final int hYPosition = 6;//0-8.
	
//	//Constant for holding the x position of the test vertical section.
//	private final int vXPosition = 8;//0-8.
	
//	//Constant for holding the y position of the test vertical section.
//	private final int vYPosition = 0;//0-2.
	
//	//Variable for holding the fields used to test the horizontal section.
//	private List<Field> oneList = new ArrayList<Field>();
	
//	//Constant for holding the first field used to test the horizontal section.
//	private final Field oneXField = new Field(oneGameBoard, hXPosition * 3 + 0, hYPosition);//hXPosition * 3 + 0, hYPosition.
	
//	//Constant for holding the second field used to test the horizontal section.
//	private final Field twoXField = new Field(oneGameBoard, hXPosition * 3 + 1, hYPosition);//hXPosition * 3 + 1, hYPosition.
	
//	//Constant for holding the third field used to test the horizontal section.
//	private final Field threeXField = new Field(oneGameBoard, hXPosition * 3 + 2, hYPosition);//hXPosition * 3 + 2, hYPosition.
	
//	//Variable for holding the fields used to test the vertical section.
//	private List<Field> twoList = new ArrayList<Field>();
	
//	//Constant for holding the first field used to test the vertical section.
//	private final Field oneYField = new Field(oneGameBoard, vXPosition, vYPosition * 3 + 0);//vXPosition, vYPosition * 3 + 0.
	
//	//Constant for holding the second field used to test the vertical section.
//	private final Field twoYField = new Field(oneGameBoard, vXPosition, vYPosition * 3 + 1);//vXPosition, vYPosition * 3 + 1.
	
//	//Constant for holding the third field used to test the vertical section.
//	private final Field threeYField = new Field(oneGameBoard, vXPosition, vYPosition * 3 + 2);//vXPosition, vYPosition * 3 + 2.
	
//	//Variable for holding fields, used by the tests.
//	private List<Field> threeList = new ArrayList<Field>();

//	/**
//	 * Creates the horizontal and vertical sections with the correct fields.
//	 */
//	@Before
//	public void setUp(){
//		oneList.add(oneXField);
//		oneList.add(twoXField);
//		oneList.add(threeXField);
//		oneHSection = new HSection(oneGameBoard, hXPosition, hYPosition, oneList);
//		twoList.add(oneYField);
//		twoList.add(twoYField);
//		twoList.add(threeYField);
//		oneVSection = new VSection(oneGameBoard, vXPosition, vYPosition, twoList);
//	}

//	/**
//	 * Clears the list of fields used in the tests.
//	 */
//	@After
//	public void tearDown(){
//		threeList.clear();
//	}
	
//	/**
//	 * It is tested that the horizontal section is initialized correctly.
//	 */
//	@Test
//	public void initializationH(){
//		assertTrue(oneHSection.getGameBoard() == oneGameBoard);
		
//		assertTrue(oneHSection.getXPosition() == hXPosition);
		
//		assertTrue(oneHSection.getYPosition() == hYPosition);
		
//		assertTrue(oneHSection.getField(0) == oneXField);
//		assertTrue(oneHSection.getField(1) == twoXField);
//		assertTrue(oneHSection.getField(2) == threeXField);
		
//		threeList = oneHSection.getFields();
//		assertTrue(threeList.get(0) == oneXField);
//		assertTrue(threeList.get(1) == twoXField);
//		assertTrue(threeList.get(2) == threeXField);
		
//		assertFalse(oneHSection.isSolved());
//	}
	
//	/**
//	 * It is tested that the vertical section is initialized correctly.
//	 */
//	@Test
//	public void initializationV(){
//		assertTrue(oneVSection.getGameBoard() == oneGameBoard);
		
//		assertTrue(oneVSection.getXPosition() == vXPosition);
		
//		assertTrue(oneVSection.getYPosition() == vYPosition);
		
//		assertTrue(oneVSection.getField(0) == oneYField);
//		assertTrue(oneVSection.getField(1) == twoYField);
//		assertTrue(oneVSection.getField(2) == threeYField);
		
//		threeList = oneVSection.getFields();
//		assertTrue(threeList.get(0) == oneYField);
//		assertTrue(threeList.get(1) == twoYField);
//		assertTrue(threeList.get(2) == threeYField);
		
//		assertFalse(oneVSection.isSolved());
//	}
	
//	/**
//	 * Tests that the method for checking if the horizontal section is solved works correctly.
//	 */
//	@Test
//	public void isSolvedH(){

//		assertFalse(oneHSection.isSolved());
		
//		for(int i = 0; i < (1 * 3); i++){
//			oneHSection.getField(i).setSolved(true);
//		}
		
//		assertTrue(oneHSection.isSolved());
		
//		oneHSection.getField(0).setSolved(false);
		
//		assertFalse(oneHSection.isSolved());
//	}
	
//	/**
//	 * Tests that the method for checking if the vertical section is solved works correctly.
//	 */
//	@Test
//	public void isSolvedV(){
		
//		assertFalse(oneVSection.isSolved());
		
//		for(int i = 0; i < (3 * 1); i++){
//			oneVSection.getField(i).setSolved(true);
//		}		
		
//		assertTrue(oneVSection.isSolved());
		
//		oneVSection.getField(2).setSolved(false);
		
//		assertFalse(oneVSection.isSolved());
//	}
	
//	/**
//	 * Tests that the method for checking if the horizontal section has the possible value (candidate), 
//	 * as a possibility in one of its fields.
//	 */
//	@Test
//	public void hasPossibleValueH(){
//		oneHSection.getField(1).removePossibleValue(3);
//		oneHSection.getField(2).removePossibleValue(3);
		
//		assertTrue(oneHSection.hasPossibleValue(3));
		
//		oneHSection.getField(0).removePossibleValue(3);
		
//		assertFalse(oneHSection.hasPossibleValue(3));
//	}
	
//	/**
//	 * Tests that the method for checking if the vertical section has the possible value (candidate), 
//	 * as a possibility in one of its fields.
//	 */
//	@Test
//	public void hasPossibleValueV(){
//		oneVSection.getField(1).removePossibleValue(3);
//		oneVSection.getField(2).removePossibleValue(3);
		
//		assertTrue(oneVSection.hasPossibleValue(3));
		
//		oneVSection.getField(0).removePossibleValue(3);
		
//		assertFalse(oneVSection.hasPossibleValue(3));
//	}
	
//	/**
//	 * Tests that the method for removing a possible value (candidate) from the fields of the horizontal section works.
//	 */
//	@Test
//	public void removePossibleValueH(){
//		assertTrue(oneHSection.hasPossibleValue(5));
		
//		oneHSection.removePossibleValue(5);
		
//		assertFalse(oneHSection.hasPossibleValue(5));
//	}
	
//	/**
//	 * Tests that the method for removing a possible value (candidate) from the fields of the vertical section works.
//	 */
//	@Test
//	public void removePossibleValueV(){
//		assertTrue(oneVSection.hasPossibleValue(5));
		
//		oneVSection.removePossibleValue(5);
		
//		assertFalse(oneVSection.hasPossibleValue(5));
//	}
	
//	/**
//	 * Tests that the method for coloring the fields of the horizontal section works.
//	 */
//	@Test
//	public void setColorH(){
//		for(int i = 0; i < 3; i++){
//			assertFalse(oneHSection.getField(i).getColor() == 2);
//		}
		
//		oneHSection.setColor(2);
		
//		for(int i = 0; i < 3; i++){
//			assertTrue(oneHSection.getField(i).getColor() == 2);
//		}
//	}
	
//	/**
//	 * Tests that the method for coloring the fields of the vertical section works.
//	 */
//	@Test
//	public void setColorV(){
//		for(int i = 0; i < 3; i++){
//			assertFalse(oneVSection.getField(i).getColor() == 2);
//		}
		
//		oneVSection.setColor(2);
		
//		for(int i = 0; i < 3; i++){
//			assertTrue(oneVSection.getField(i).getColor() == 2);
//		}
//	}

//	/**
//	 * Tests that the method for coloring a possible value (candidate) in the fields of the horizontal section works.
//	 */
//	@Test
//	public void setPossibleValueColorH(){
//		for(int i = 0; i < 3; i++){
//			assertFalse(oneHSection.getField(i).getPossibleValueColor(3) == 1);
//		}
		
//		oneHSection.setPossibleValueColor(3, 1);
		
//		for(int i = 0; i < 3; i++){
//			assertTrue(oneHSection.getField(i).getPossibleValueColor(3) == 1);
//		}
		
//		oneHSection.setPossibleValueColor(3, 0);
		
//		oneHSection.getField(1).setSolvedValue(4);
		
//		oneHSection.setPossibleValueColor(3, 1);
		
//		for(int i = 0; i < 3; i++){
//			if(i == 1){	assertFalse(oneHSection.getField(i).getPossibleValueColor(3) == 1);	}
//			if(i != 1){	assertTrue(oneHSection.getField(i).getPossibleValueColor(3) == 1);	}
//		}
//	}
	
//	/**
//	 * Tests that the method for coloring a possible value (candidate) in the fields of the vertical section works.
//	 */
//	@Test
//	public void setPossibleValueColorV(){
//		for(int i = 0; i < 3; i++){
//			assertFalse(oneVSection.getField(i).getPossibleValueColor(3) == 1);
//		}
		
//		oneVSection.setPossibleValueColor(3, 1);
		
//		for(int i = 0; i < 3; i++){
//			assertTrue(oneVSection.getField(i).getPossibleValueColor(3) == 1);
//		}
		
//		oneVSection.setPossibleValueColor(3, 0);
		
//		oneVSection.getField(1).setSolvedValue(4);
		
//		oneVSection.setPossibleValueColor(3, 1);
		
//		for(int i = 0; i < 3; i++){
//			if(i == 1){	assertFalse(oneVSection.getField(i).getPossibleValueColor(3) == 1);	}
//			if(i != 1){	assertTrue(oneVSection.getField(i).getPossibleValueColor(3) == 1);	}
//		}
//	}
	
//	/**
//	 * Tests that the method for getting the line of the horizontal section works.
//	 */
//	@Test
//	public void getLineH(){
//		Line oneLine = oneHSection.getLine();
		
//		assertTrue(oneLine.getClass() == Row.class);
		
//		assertTrue(oneLine.getPosition() == hYPosition);
//	}
	
//	/**
//	 * Tests that the method for getting the line of the vertical section works.
//	 */
//	@Test
//	public void getLineV(){
//		Line oneLine = oneVSection.getLine();
		
//		assertTrue(oneLine.getClass() == Column.class);
		
//		assertTrue(oneLine.getPosition() == vXPosition);
//	}
//}