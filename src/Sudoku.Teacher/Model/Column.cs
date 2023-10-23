using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// This class extends the line class with the methods specific for the columns.
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.Model
{
    public class Column : Line
    {
        #region Constructor

        public Column() { }

        public Column(GameBoard gameBoard, int x, List<Field> fields, List<SectionV> sectionsV){
		    GameBoard = gameBoard;
		    Position = x;
		    Fields = fields;
            Sections = sectionsV.Cast<Section>().ToList();
        }

        #endregion
    }
}