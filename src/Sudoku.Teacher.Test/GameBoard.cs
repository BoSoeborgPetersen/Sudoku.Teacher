//import static org.junit.Assert.*;

//import java.util.ArrayList;
//import java.util.List;

//import sudoku.model.Block;
//import sudoku.model.Box;
//import sudoku.model.Column;
//import sudoku.model.Field;
//import sudoku.model.GameBoard;
//import sudoku.model.HSection;
//import sudoku.model.Line;
//import sudoku.model.Row;
//import sudoku.model.Section;
//import sudoku.model.VSection;

//import org.junit.Test;

///**
// * Test of the GameBoard class.
// */
//public class TestGameBoard  extends TestMethods{
//	//Variable for holding the GameBoard to be tested.
//	private final GameBoard oneGameBoard = new GameBoard(true);

//	/**
//	 * It is tested that the GameBoard is initialized correctly.
//	 */
//	@Test
//	public void initialization(){
//		//Test solved getter.
//		assertFalse(oneGameBoard.isSolved());
		
//		//Test of box.
//		for(int i = 0; i < 9; i++){
//			Box oneBox = oneGameBoard.getBox(i % 3, (int)Math.floor(i / 3));
//			assertTrue(oneBox.getXPosition() == (i % 3) && oneBox.getYPosition() == ((int)Math.floor(i / 3)));
//			assertTrue(checkBox(oneBox));
//			//Test neighbor before.
//			assertTrue(((Box)oneBox.getBlockBefore()).getXPosition() == (((i % 3) + 2) % 3));
//			assertTrue(((Box)oneBox.getBlockBefore()).getYPosition() == Math.floor(((i + 8) % 9) / 3));
//			//Test neighbor after.
//			assertTrue(((Box)oneBox.getBlockAfter()).getXPosition() == (((i % 3) + 1) % 3));
//			assertTrue(((Box)oneBox.getBlockAfter()).getYPosition() == Math.floor(((i + 1) % 9) / 3));
//		}
//		//Test of the fields of the box.
//		for(Box oneBox: oneGameBoard.getBoxes()){
//			assertTrue(checkBox(oneBox));
//		}
//		//Test of relations between boxes.
//		assertTrue(checkBoxes(oneGameBoard.getBoxes()));
		
//		//Test of row.
//		for(int i = 0; i < 9; i++){
//			Row oneRow = oneGameBoard.getRow(i);
//			assertTrue(oneRow.getYPosition() == i);
//			assertTrue(checkRow(oneRow));
//			//Test neighbor before.
//			assertTrue(((Row)oneRow.getBlockBefore()).getYPosition() == ((Math.floor(i / 3) * 3) + (((i % 3) + 2) % 3)));
//			//Test neighbor after.
//			assertTrue(((Row)oneRow.getBlockAfter()).getYPosition() == ((Math.floor(i / 3) * 3) + (((i % 3) + 1) % 3)));
//		}
//		//Test of the fields of the row.
//		for(Row oneRow: oneGameBoard.getRows()){
//			assertTrue(checkRow(oneRow));
//		}
//		//Test of relations between rows.
//		assertTrue(checkRows(oneGameBoard.getRows()));

//		//Test of column.
//		for(int i = 0; i < 9; i++){
//			Column oneColumn = oneGameBoard.getColumn(i);
//			assertTrue(oneColumn.getXPosition() == i);
//			assertTrue(checkColumn(oneColumn));
//			//Test neighbor before.
//			assertTrue(((Column)oneColumn.getBlockBefore()).getXPosition() == ((Math.floor(i / 3) * 3) + (((i % 3) + 2) % 3)));
//			//Test neighbor after.
//			assertTrue(((Column)oneColumn.getBlockAfter()).getXPosition() == ((Math.floor(i / 3) * 3) + (((i % 3) + 1) % 3)));
//		}
//		//Test of the fields of the column.
//		for(Column oneColumn: oneGameBoard.getColumns()){
//			assertTrue(checkColumn(oneColumn));
//		}
//		//Test of relations between columns.
//		assertTrue(checkColumns(oneGameBoard.getColumns()));
		
//		//Test of the fields of the block.
//		for(Block oneBlock: oneGameBoard.getBlocks()){
//			assertTrue(checkBlock(oneBlock));
//		}
//		//Test of relations between blocks.
//		assertTrue(checkBlocks(oneGameBoard.getBlocks()));
		
//		//Test of line.
//		for(int i = 0; i < 9; i++){
//			Line oneRow = oneGameBoard.getLine(true, i);
//			assertTrue(oneRow.getPosition() == i);
//			assertTrue(checkRow((Row)oneRow));
//			Line oneColumn = oneGameBoard.getLine(false, i);
//			assertTrue(oneColumn.getPosition() == i);
//			assertTrue(checkColumn((Column)oneColumn));
//		}
//		//Test of the fields of the line.
//		for(Line oneLine: oneGameBoard.getLines()){
//			assertTrue(checkLine(oneLine));
//		}
//		//Test of relations between lines.
//		assertTrue(checkLines(oneGameBoard.getLines()));
		
//		//Test of horizontal section.
//		for(int i = 0; i < 27; i++){
//			HSection oneHSection = oneGameBoard.getHSection(i % 3, (int)Math.floor(i / 3));
//			assertTrue(oneHSection.getXPosition() == (i % 3) && oneHSection.getYPosition() == ((int)Math.floor(i / 3)));
//			assertTrue(checkHSection(oneHSection));
//			//Test neighbor before.
//			assertTrue(((HSection)oneHSection.getSectionBefore()).getXPosition() == (i % 3));
//			assertTrue(((HSection)oneHSection.getSectionBefore()).getYPosition() == ((Math.floor(i / 9) * 3) + (((Math.floor(i / 3) % 3) + 2) % 3)));
//			//Test neighbor after.
//			assertTrue(((HSection)oneHSection.getSectionAfter()).getXPosition() == (i % 3));
//			assertTrue(((HSection)oneHSection.getSectionAfter()).getYPosition() == ((Math.floor(i / 9) * 3) + (((Math.floor(i / 3) % 3) + 1) % 3)));
//		}
//		//Test of the fields of the horizontal section.
//		for(HSection oneHSection: oneGameBoard.getHSections()){
//			assertTrue(checkHSection(oneHSection));
//		}
//		//Test of relations between horizontal sections.
//		assertTrue(checkHSections(oneGameBoard.getHSections()));
		
//		//Test of vertical section.
//		for(int i = 0; i < 27; i++){
//			VSection oneVSection = oneGameBoard.getVSection(i % 9, (int)Math.floor(i / 9));
//			assertTrue(oneVSection.getXPosition() == (i % 9) && oneVSection.getYPosition() == ((int)Math.floor(i / 9)));
//			assertTrue(checkVSection(oneVSection));
//			//Check neighbor before.
//			assertTrue(((VSection)oneVSection.getSectionBefore()).getXPosition() == ((Math.floor((i % 9) / 3) * 3) + (((Math.floor(i % 9) % 3) + 2) % 3)));
//			assertTrue(((VSection)oneVSection.getSectionBefore()).getYPosition() == (i / 9));
//			//Check neighbor after.
//			assertTrue(((VSection)oneVSection.getSectionAfter()).getXPosition() == ((Math.floor((i % 9) / 3) * 3) + (((Math.floor(i % 3) % 3) + 1) % 3)));
//			assertTrue(((VSection)oneVSection.getSectionAfter()).getYPosition() == (i / 9));
//		}
//		//Test of the fields of the vertical section.
//		for(VSection oneVSection: oneGameBoard.getVSections()){
//			assertTrue(checkVSection(oneVSection));
//		}
//		//Test of relations between vertical sections.
//		assertTrue(checkVSections(oneGameBoard.getVSections()));
		
//		//Test of the fields of the section.
//		for(Section oneSection: oneGameBoard.getSections()){
//			assertTrue(checkSection(oneSection));
//		}
//		//Test of relations between sections.
//		assertTrue(checkSections(oneGameBoard.getSections()));
		
//		//Test of the field.
//		for(int i = 0; i < 81; i++){
//			Field oneField = oneGameBoard.getField(i % 9, (int)Math.floor(i / 9));
//			assertTrue(oneField.getXPosition() == (i % 9) && oneField.getYPosition() == ((int)Math.floor(i / 9)));
//		}
//		//Test of relations between fields.
//		assertTrue(checkFields(oneGameBoard.getFields()));
//	}
	
//	/**
//	 * Tests that the method for checking if the GameBoard is solved works correctly.
//	 */
//	@Test
//	public void setSolved(){
		
//		assertFalse(oneGameBoard.isSolved());
		
//		for(int i = 0; i < (9 * 9); i++){
//			oneGameBoard.getField((int)Math.floor(i / 9), (i % 9)).setSolved(true);
//		}
		
//		assertTrue(oneGameBoard.isSolved());
		
//		oneGameBoard.getField(5, 7).setSolved(false);
		
//		assertFalse(oneGameBoard.isSolved());
//	}
	
//	/**
//	 * Test copy method.
//	 */
//	@Test
//	public void copy(){
//		GameBoard copyGameBoard = oneGameBoard.copy();
		
//		copyGameBoard.getField(4, 7).setSolvedValue(2);
		
//		assertFalse(compareGameBoards(oneGameBoard, copyGameBoard));
//	}
	
//	/**
//	 * Test overwrite method.
//	 */
//	@Test
//	public void overwrite(){
//		GameBoard oneGameBoard = loadSudoku("src/test/resources/Test3.3.after.sud");
		
//		GameBoard twoGameBoard = loadSudoku("src/test/resources/Test2.1.before.sud");
		
//		GameBoard threeGameBoard = loadSudoku("src/test/resources/Test3.3.after.sud");
		
//		twoGameBoard.overwrite(threeGameBoard);
		
//		assertTrue(compareGameBoards(oneGameBoard, twoGameBoard));
//	}
	
//	/**
//	 * Checks that the fields of the box have the correct x and y coordinates.
//	 * @param oneBox, the box for which the fields are checked.
//	 * @return Boolean, returns true if the box passes the check.
//	 */
//	private boolean checkBox(Box oneBox){
//		int[] countListX = {0,0,0,0,0,0,0,0,0};
//		int[] countListY = {0,0,0,0,0,0,0,0,0};
//		boolean returnValue = true;
		
//		for(Field oneField: oneBox.getFields()){
//			countListX[oneField.getXPosition()] += 1;
//			countListY[oneField.getYPosition()] += 1;
//		}
		
//		for(int i = 0; i < 9; i++){
//			if(oneBox.getXPosition() == (int)Math.floor(i / 3)){
//				if(countListX[i] != 3){
//					returnValue = false;
//				}
//			}else{
//				if(countListX[i] != 0){
//					returnValue = false;
//				}
//			}
//			if(oneBox.getYPosition() == (int)Math.floor(i / 3)){
//				if(countListY[i] != 3){
//					returnValue = false;
//				}
//			}else{
//				if(countListY[i] != 0){
//					returnValue = false;
//				}
//			}
//		}
		
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the boxes have the correct x and y coordinates.
//	 * @param theBoxes, the boxes which are checked.
//	 * @return Boolean, returns true if the boxes passes the check.
//	 */
//	private boolean checkBoxes(List<Box> theBoxes){
//		int[] countListX = {0,0,0};
//		int[] countListY = {0,0,0};
//		boolean returnValue = true;
		
//		for(Box oneBox: theBoxes){
//			countListX[oneBox.getXPosition()] += 1;
//			countListY[oneBox.getYPosition()] += 1;
//		}
		
//		for(int i = 0; i < 3; i++){
//			if(countListX[i] != 3){
//				returnValue = false;
//			}
//			if(countListY[i] != 3){
//				returnValue = false;
//			}
//		}
		
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the fields of the row have the correct x and y coordinates.
//	 * @param oneRow, the row for which the fields are checked.
//	 * @return Boolean, returns true if the row passes the check.
//	 */
//	private boolean checkRow(Row oneRow){
//		int[] countList = {0,0,0,0,0,0,0,0,0};
//		int yPosition;
//		boolean returnValue = true;
		
//		for(Field oneField: oneRow.getFields()){
//			countList[oneField.getXPosition()] += 1;
//		}
		
//		for(int i = 0; i < 9; i++){
//			if(countList[i] != 1){
//				returnValue = false;
//			}
//		}
		
//		yPosition = oneRow.getField(0).getYPosition();
		
//		for(Field oneField: oneRow.getFields()){
//			if(yPosition != oneField.getYPosition()){
//				returnValue = false;
//			}
//		}
		
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the rows have the correct x and y coordinates.
//	 * @param theRows, the rows which are checked.
//	 * @return Boolean, returns true if the rows passes the check.
//	 */
//	private boolean checkRows(List<Row> theRows){
//		int[] countListY = {0,0,0,0,0,0,0,0,0};
//		boolean returnValue = true;
		
//		for(Row oneRow: theRows){
//			countListY[oneRow.getYPosition()] += 1;
//		}
		
//		for(int i = 0; i < 9; i++){
//			if(countListY[i] != 1){
//				returnValue = false;
//			}
//		}
		
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the fields of the column have the correct x and y coordinates.
//	 * @param oneColumn, the column for which the fields are checked.
//	 * @return Boolean, returns true if the column passes the check.
//	 */
//	private boolean checkColumn(Column oneColumn){
//		int[] countList = {0,0,0,0,0,0,0,0,0};
//		int xPosition;
//		boolean returnValue = true;
		
//		for(Field oneField: oneColumn.getFields()){
//			countList[oneField.getYPosition()] += 1;
//		}
		
//		for(int i = 0; i < 9; i++){
//			if(countList[i] != 1){
//				returnValue = false;
//			}
//		}
		
//		xPosition = oneColumn.getField(0).getXPosition();
		
//		for(Field oneField: oneColumn.getFields()){
//			if(xPosition != oneField.getXPosition()){
//				returnValue = false;
//			}
//		}
		
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the columns have the correct x and y coordinates.
//	 * @param theColumn, the columns which are checked.
//	 * @return Boolean, returns true if the columns passes the check.
//	 */
//	private boolean checkColumns(List<Column> theColumn){
//		int[] countListX = {0,0,0,0,0,0,0,0,0};
//		boolean returnValue = true;
		
//		for(Column oneColumn: theColumn){
//			countListX[oneColumn.getXPosition()] += 1;
//		}
		
//		for(int i = 0; i < 9; i++){
//			if(countListX[i] != 1){
//				returnValue = false;
//			}
//		}
		
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the fields of the block have the correct x and y coordinates.
//	 * @param oneBlock, the block for which the fields are checked.
//	 * @return Boolean, returns true if the block passes the check.
//	 */
//	private boolean checkBlock(Block oneBlock){
//		boolean returnValue = true;
		
//		if(oneBlock.getClass() == Box.class){
//			if(checkBox((Box)oneBlock) == false){
//				returnValue = false;
//			}
//		}
//		if(oneBlock.getClass() == Row.class){
//			if(checkRow((Row)oneBlock) == false){
//				returnValue = false;
//			}
//		}
//		if(oneBlock.getClass() == Column.class){
//			if(checkColumn((Column)oneBlock) == false){
//				returnValue = false;
//			}
//		}
		
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the blocks have the correct x and y coordinates.
//	 * @param theBlocks, the blocks which are checked.
//	 * @return Boolean, returns true if the blocks passes the check.
//	 */
//	private boolean checkBlocks(List<Block> theBlocks){
//		boolean returnValue = true;
//		List<Box> theBoxes = new ArrayList<Box>();
//		List<Row> theRows = new ArrayList<Row>();
//		List<Column> theColumns = new ArrayList<Column>();
		
//		for(int i = 0; i < 27; i++){
//			if(theBlocks.get(i).getClass() == Box.class){
//				theBoxes.add((Box)theBlocks.get(i));
//			}
//			if(theBlocks.get(i).getClass() == Row.class){
//				theRows.add((Row)theBlocks.get(i));
//			}
//			if(theBlocks.get(i).getClass() == Column.class){
//				theColumns.add((Column)theBlocks.get(i));
//			}
//		}
//		if(checkBoxes(theBoxes) == false){
//			returnValue = false;
//		}
//		if(checkRows(theRows) == false){
//			returnValue = false;
//		}
//		if(checkColumns(theColumns) == false){
//			returnValue = false;
//		}
		
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the fields of the Line have the correct x and y coordinates.
//	 * @param oneLine, the Line for which the fields are checked.
//	 * @return Boolean, returns true if the Line passes the check.
//	 */
//	private boolean checkLine(Line oneLine){
//		boolean returnValue = true;
		
//		if(oneLine.getClass() == Row.class){
//			if(checkRow((Row)oneLine) == false){
//				returnValue = false;
//			}
//		}
//		if(oneLine.getClass() == Column.class){
//			if(checkColumn((Column)oneLine) == false){
//				returnValue = false;
//			}
//		}
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the lines have the correct x and y coordinates.
//	 * @param theLines, the lines which are checked.
//	 * @return Boolean, returns true if the lines passes the check.
//	 */
//	private boolean checkLines(List<Line> theLines){
//		boolean returnValue = true;
//		List<Row> theRows = new ArrayList<Row>();
//		List<Column> theColumns = new ArrayList<Column>();
		
//		for(int i = 0; i < 18; i++){
//			if(theLines.get(i).getClass() == Row.class){
//				theRows.add((Row)theLines.get(i));
//			}
//			if(theLines.get(i).getClass() == Column.class){
//				theColumns.add((Column)theLines.get(i));
//			}
//		}
//		if(checkRows(theRows) == false){
//			returnValue = false;
//		}
//		if(checkColumns(theColumns) == false){
//			returnValue = false;
//		}
		
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the fields of the horizontal section have the correct x and y coordinates.
//	 * @param oneHSection, the horizontal section for which the fields are checked.
//	 * @return Boolean, returns true if the horizontal section passes the check.
//	 */
//	private boolean checkHSection(HSection oneHSection){
//		int[] countList = {0,0,0,0,0,0,0,0,0};
//		int yPosition;
//		boolean returnValue = true;
		
//		for(Field oneField: oneHSection.getFields()){
//			countList[oneField.getXPosition()] += 1;
//		}
		
//		for(int i = 0; i < 9; i++){
//			if(oneHSection.getXPosition() == (int)Math.floor(i / 3)){
//				if(countList[i] != 1){
//					returnValue = false;
//				}
//			}else{
//				if(countList[i] != 0){
//					returnValue = false;
//				}
//			}
//		}
		
//		yPosition = oneHSection.getField(0).getYPosition();
		
//		for(Field oneField: oneHSection.getFields()){
//			if(yPosition != oneField.getYPosition()){
//				returnValue = false;
//			}
//		}
		
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the horizontal sections have the correct x and y coordinates.
//	 * @param theHSections, the horizontal sections which are checked.
//	 * @return Boolean, returns true if the horizontal sections passes the check.
//	 */
//	private boolean checkHSections(List<HSection> theHSections){
//		int[] countListX = {0,0,0};
//		int[] countListY = {0,0,0,0,0,0,0,0,0};
//		boolean returnValue = true;
		
//		for(HSection oneHSection: theHSections){
//			countListX[oneHSection.getXPosition()] += 1;
//			countListY[oneHSection.getYPosition()] += 1;
//		}
		
//		for(int i = 0; i < 3; i++){
//			if(countListX[i] != 9){
//				returnValue = false;
//			}
//		}
		
//		for(int i = 0; i < 9; i++){
//			if(countListY[i] != 3){
//				returnValue = false;
//			}
//		}
		
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the fields of the vertical section have the correct x and y coordinates.
//	 * @param oneVSection, the vertical section for which the fields are checked.
//	 * @return Boolean, returns true if the vertical section passes the check.
//	 */
//	private boolean checkVSection(VSection oneVSection){
//		int[] countList = {0,0,0,0,0,0,0,0,0};
//		int xPosition;
//		boolean returnValue = true;
		
//		for(Field oneField: oneVSection.getFields()){
//			countList[oneField.getYPosition()] += 1;
//		}
		
//		for(int i = 0; i < 9; i++){
//			if(oneVSection.getYPosition() == (int)Math.floor(i / 3)){
//				if(countList[i] != 1){
//					returnValue = false;
//				}
//			}else{
//				if(countList[i] != 0){
//					returnValue = false;
//				}
//			}
//		}
		
//		xPosition = oneVSection.getField(0).getXPosition();
		
//		for(Field oneField: oneVSection.getFields()){
//			if(xPosition != oneField.getXPosition()){
//				returnValue = false;
//			}
//		}
		
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the vertical sections have the correct x and y coordinates.
//	 * @param theVSections, the vertical sections which are checked.
//	 * @return Boolean, returns true if the vertical sections passes the check.
//	 */
//	private boolean checkVSections(List<VSection> theVSections){
//		int[] countListX = {0,0,0,0,0,0,0,0,0};
//		int[] countListY = {0,0,0};
//		boolean returnValue = true;
		
//		for(VSection oneVSection: theVSections){
//			countListX[oneVSection.getXPosition()] += 1;
//			countListY[oneVSection.getYPosition()] += 1;
//		}
		
//		for(int i = 0; i < 9; i++){
//			if(countListX[i] != 3){
//				returnValue = false;
//			}
//		}
		
//		for(int i = 0; i < 3; i++){
//			if(countListY[i] != 9){
//				returnValue = false;
//			}
//		}
		
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the fields of the section have the correct x and y coordinates.
//	 * @param oneSection, the section for which the fields are checked.
//	 * @return Boolean, returns true if the section passes the check.
//	 */
//	private boolean checkSection(Section oneSection){
//		boolean returnValue = true;
//		if(oneSection.getClass() == HSection.class){
//			if(checkHSection((HSection)oneSection) == false){
//				returnValue = false;
//			}
//		}
//		if(oneSection.getClass() == VSection.class){
//			if(checkVSection((VSection)oneSection) == false){
//				returnValue = false;
//			}
//		}
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the sections have the correct x and y coordinates.
//	 * @param theSections, the sections which are checked.
//	 * @return Boolean, returns true if the sections passes the check.
//	 */
//	private boolean checkSections(List<Section> theSections){
//		boolean returnValue = true;
//		List<HSection> theHSections = new ArrayList<HSection>();
//		List<VSection> theVSections = new ArrayList<VSection>();
		
//		for(int i = 0; i < 54; i++){
//			if(theSections.get(i).getClass() == HSection.class){
//				theHSections.add((HSection)theSections.get(i));
//			}
//			if(theSections.get(i).getClass() == VSection.class){
//				theVSections.add((VSection)theSections.get(i));
//			}
//		}
//		if(checkHSections(theHSections) == false){
//			returnValue = false;
//		}
//		if(checkVSections(theVSections) == false){
//			returnValue = false;
//		}
		
//		return returnValue;
//	}
	
//	/**
//	 * Checks that the fields have the correct x and y coordinates.
//	 * @param theFields, the fields to be checked.
//	 * @return Boolean, returns true if the fields passes the check.
//	 */
//	private boolean checkFields(List<Field> theFields){
//		int[] countListX = {0,0,0,0,0,0,0,0,0};
//		int[] countListY = {0,0,0,0,0,0,0,0,0};
//		boolean returnValue = true;
		
//		for(Field oneField: theFields){
//			countListX[oneField.getXPosition()] += 1;
//			countListY[oneField.getYPosition()] += 1;
//		}
		
//		for(int i = 0; i < 9; i++){
//			if(countListX[i] != 9){
//				returnValue = false;
//			}
//		}
		
//		for(int i = 0; i < 9; i++){
//			if(countListY[i] != 9){
//				returnValue = false;
//			}
//		}
		
//		return returnValue;
//	}
//}