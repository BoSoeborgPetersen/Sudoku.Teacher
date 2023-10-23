using Sudoku.Teacher.Engine;
using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// This class extends the block class with the methods specific for the boxes.
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.Model
{
    public class Box : Block
    {
        #region Attributes

        public List<SectionH> SectionsH { get; private set; }
        public List<SectionV> SectionsV { get; private set; }

        #endregion

        #region DerivedAttributes.

        public int X { get { return Position % 3; } }
        public int Y { get { return Position / 3; } }

        #endregion

        #region Methods

        public SectionH SectionH(int x) { if (0 <= x && x < 3) return SectionsH.ElementAt(x); else throw new ArgumentException(); }
        public SectionV SectionV(int y) { if (0 <= y && y < 3) return SectionsV.ElementAt(y); else throw new ArgumentException(); }
        public Field Field(int x, int y) { if (0 <= x && x < 3 && 0 <= y && y < 3) return Fields[x + y * 3]; else throw new ArgumentException(); }

        #endregion

        #region Constructor

        public Box(GameBoard gameBoard, int x, int y, List<Field> fields, List<SectionH> sectionsH, List<SectionV> sectionsV){
		    GameBoard = gameBoard;
		    Position = x + (y * 3);
		    Fields = fields;
		    SectionsH = sectionsH;
		    SectionsV = sectionsV;
        }

        #endregion
    }
}