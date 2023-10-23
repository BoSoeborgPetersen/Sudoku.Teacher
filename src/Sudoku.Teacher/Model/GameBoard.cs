using Sudoku.Teacher.Enums.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

/// <summary>
/// This class is the top class of the Sudoku board model, the initializer creates all the subclasses, 
/// so with the creation of this object, a hole Sudoku board with everything is created.
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.Model
{
    public class GameBoard
    {
        #region Attributes

        // ┌───────────────────────┐
        // |  BOX  |   Z   |       |   Block   = [ Row, Column, Box ]
        // |  BOX  |   Z   |   C   |   Line    = [ Row, Column ]
        // |  BOX  |   Z   |   O   |   X       = Field
        // |───────────────────────|   Y       = HSection
        // | 1 2 3 |       |   L   |   Z       = VSection
        // | 4 5 6 |   X   |   U   |   Section = [ HSection, VSection ]
        // | 7 8 9 |       |   M   |
        // |───────────────────────|
        // | Y Y Y |       |   N   |
        // |       |       |       |
        // |  ROW  |  ROW  |  ROW  |
        // └───────────────────────┘
        public List<Row> Rows { get; private set; }
        public List<Column> Columns { get; private set; }
        public List<Box> Boxes { get; private set; }
        public List<SectionH> SectionsH { get; private set; }
        public List<SectionV> SectionsV { get; private set; }
        public List<Field> Fields { get; private set; }

        #endregion

        #region DerivedAttributes

        public List<Block> Blocks { get { return Rows.Cast<Block>().Union(Columns.Cast<Block>()).Union(Boxes).ToList(); } }
        public List<Line> Lines { get { return Rows.Cast<Line>().Union(Columns.Cast<Line>()).ToList(); } }
        public List<Section> Sections { get { return SectionsH.Cast<Section>().Union(SectionsV.Cast<Section>()).ToList(); } }
        public bool Solved { get { return Fields.All(x => x.Solved); } }
        public GameBoard Copy { get { return (new GameBoard()).Overwrite(this); } }

        #endregion

        #region Methods

        public Block Block(BlockEnum e, int x) { if(e == BlockEnum.Row) return Row(x); else if(e == BlockEnum.Column) return Column(x); else if(e == BlockEnum.Box) return Box(x); else throw new ArgumentException(); }
        public Line Line(bool isRow, int x) { return isRow ? (Line)Row(x) : (Line)Column(x); }
        public Row Row (int x) { if (0 <= x && x < 9) return Rows.ElementAt(x); else throw new ArgumentException(); }
        public Column Column(int x) { if (0 <= x && x < 9) return Columns.ElementAt(x); else throw new ArgumentException(); }
        public Box Box(int x) { if (0 <= x && x < 9) return Boxes.ElementAt(x); else throw new ArgumentException(); }
        public Box Box(int x, int y) { if (0 <= x && x < 3 && 0 <= y && y < 3) return Boxes.ElementAt(x + y * 3); else throw new ArgumentException(); }
        public Section Section(bool isHorizontal, int x, int y) { return isHorizontal ? (Section)SectionH(x, y) : (Section)SectionV(x, y); }
        public SectionH SectionH(int x, int y) { if (0 <= x && x < 3 && 0 <= y && y < 9) return SectionsH.ElementAt(x + y * 3); else throw new ArgumentException(); }
        public SectionV SectionV(int x, int y) { if (0 <= x && x < 9 && 0 <= y && y < 3) return SectionsV.ElementAt(x + y * 9); else throw new ArgumentException(); }
        public Field Field(int x, int y) { if (0 <= x && x < 9 && 0 <= y && y < 9) return Fields.ElementAt(x + y * 9); else throw new ArgumentException(); }

        public GameBoard Overwrite(GameBoard gameBoard) { foreach (Field f in gameBoard.Fields) Field(f.X, f.Y).Overwrite(f); return this; }

        #endregion

        #region Constructor

        public GameBoard(){            
            //Blocks = new List<Block>();
            //Lines = new List<Line>();
	        Rows = new List<Row>();
	        Columns = new List<Column>();
	        Boxes = new List<Box>();
            //Sections = new List<Section>();
	        SectionsH = new List<SectionH>();
	        SectionsV = new List<SectionV>();
	        Fields = new List<Field>();

		    //Create fields, fill field list with them.
		    for(int i = 0; i < (9 * 9); i++) Fields.Add(new Field(this, i % 9, i / 9));
		
		    //Create horizontal sections, fill horizontal section list with them.
		    for(int i = 0; i < (3 * 9); i++){
			    List<Field> fields = new List<Field>();
			    for(int j = 0; j < 3; j++) fields.Add(Fields.ElementAt((i % 3) * 3 + (i / 3) * 9 + (j % 3) * 1));
			    SectionsH.Add(new SectionH(this, i % 3, i / 3, fields));
		    }
		
		    //Set the neighbor references of the horizontal sections, to the two other sections in the same box.
		    for(int i = 0; i < (3 * 9); i++){
                //SectionsH.ElementAt(i).SectionBefore = SectionsH.ElementAt((int)((1 * (i % 3)) + (3 * (((i / 9) * 3) + ((((i / 9) % 3) + 2) % 3)))));
                SectionsH.ElementAt(i).SectionBefore = SectionsH.ElementAt(1 * (i % 3) + 9 * (i / 9) + (3 * ((2 + ((i % 9) / 3)) % 3)));
                //SectionsH.ElementAt(i).SectionAfter = SectionsH.ElementAt((int)((1 * (i % 3)) + (3 * (((i / 9) * 3) + ((((i / 9) % 3) + 1) % 3)))));
                SectionsH.ElementAt(i).SectionAfter = SectionsH.ElementAt(1 * (i % 3) + 9 * (i / 9) + (3 * ((1 + ((i % 9) / 3)) % 3)));
		    }
		
		    //Create vertical sections, fill vertical section list with them.
		    for(int i = 0; i < (3 * 9); i++){
			    List<Field> oneList = new List<Field>();
			    for(int j = 0; j < 3; j++) oneList.Add(Fields.ElementAt((i % 9) * 1 + (i / 9) * 27 + (j % 3) * 9));
			    SectionsV.Add(new SectionV(this, i % 9, (i / 9), oneList));
		    }
		
		    //Set the neighbor references of the vertical sections, to the two other sections in the same box.
		    for(int i = 0; i < (3 * 9); i++){
			    SectionsV.ElementAt(i).SectionBefore = SectionsV.ElementAt((((i % 3) + 2) % 3) + ((i / 3) * 3));
			    SectionsV.ElementAt(i).SectionAfter = SectionsV.ElementAt((((i % 3) + 1) % 3) + ((i / 3) * 3));
		    }
		
            ////Fill section list, with horizontal and vertical sections.
            //Sections.addAll(SectionsH);
            //Sections.addAll(SectionsV);
		
		    //Create rows, fill row list with them.
		    for(int i = 0; i < 9; i++){
			    List<Field> oneList = new List<Field>();
			    for(int j = 0; j < 9; j++) oneList.Add(Fields.ElementAt(j + (i * 9)));
			    List<SectionH> twoList = new List<SectionH>();
			    for(int j = 0; j < 3; j++) twoList.Add(SectionsH.ElementAt(j + (i * 3)));
			    Rows.Add(new Row(this, i, oneList, twoList));
		    }
		
		    //Set the neighbor references of the rows, to the two other rows spanning over the same three boxes.
		    for(int i = 0; i < 9; i++){
			    Rows.ElementAt(i).BlockBefore = Rows.ElementAt((i / 3) * 3 + (i + 2) % 3);
			    Rows.ElementAt(i).BlockAfter = Rows.ElementAt((i / 3) * 3 + (i + 1) % 3);
		    }
		
		    //Create columns, fill column list with them.
		    for(int i = 0; i < 9; i++){
			    List<Field> oneList = new List<Field>();
			    for(int j = 0; j < 9; j++) oneList.Add(Fields.ElementAt(i + (j * 9)));
			    List<SectionV> threeList = new List<SectionV>();
			    for(int j = 0; j < 3; j++) threeList.Add(SectionsV.ElementAt(i + (j * 9)));
			    Columns.Add(new Column(this, i, oneList, threeList));
		    }
		
		    //Set the neighbor references of the columns, to the two other columns spanning over the same three boxes.
		    for(int i = 0; i < 9; i++){
			    Columns.ElementAt(i).BlockBefore = Columns.ElementAt((i / 3) * 3 + (i + 2) % 3);
			    Columns.ElementAt(i).BlockAfter = Columns.ElementAt((i / 3) * 3 + (i + 1) % 3);
		    }
		
            ////Fill line list, with rows and columns.
            //Lines.addAll(Rows);
            //Lines.addAll(Columns);
		
		    //Create boxes, fill box list with them.
		    for(int i = 0; i < 9; i++){
			    List<Field> oneList = new List<Field>();
			    for(int j = 0; j < 9; j++) oneList.Add(Fields.ElementAt((i % 3) * 3 + (i / 3) * 27 + (j % 3) * 1 + (j / 3) * 9));
			    List<SectionH> twoList = new List<SectionH>();
			    for(int j = 0; j < 3; j++) twoList.Add(SectionsH.ElementAt((i % 3) + (i / 3) * 9 + j * 3));
			    List<SectionV> threeList = new List<SectionV>();
			    for(int j = 0; j < 3; j++) threeList.Add(SectionsV.ElementAt((i % 3) * 3 + (i / 3) * 9 + j));
			    Boxes.Add(new Box(this, i % 3, (i / 3), oneList, twoList, threeList));
		    }
		
		    //Set the neighbor references of the boxes, to the box before and after, where the order runs from the upper left corner, 
		    //from left to right, from top to bottom in a circle, so one of the neighbors of the upper left box is the lower right box.
		    for(int i = 0; i < 9; i++){
			    Boxes.ElementAt(i).BlockBefore = Boxes.ElementAt((i + 8) % 9);
			    Boxes.ElementAt(i).BlockAfter = Boxes.ElementAt((i + 1) % 9);
		    }
		
            ////Fill block list, with rows, columns and boxes.
            //Blocks.addAll(Rows);
            //Blocks.addAll(Columns);
            //Blocks.addAll(Boxes);
        }

        #endregion
    }
}