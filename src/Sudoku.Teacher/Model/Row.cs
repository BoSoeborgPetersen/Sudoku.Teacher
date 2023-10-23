using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

/// <summary>
/// This class extends the line class with the methods specific for the rows.
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.Model
{
    public class Row : Line
    {
        #region Constructor

        public Row() { }

	    public Row(GameBoard gameBoard, int y, List<Field> fields, List<SectionH> sectionsH){
		    GameBoard = gameBoard;
		    Position = y;
		    Fields = fields;
            Sections = sectionsH.Cast<Section>().ToList();
        }

        #endregion
    }
}