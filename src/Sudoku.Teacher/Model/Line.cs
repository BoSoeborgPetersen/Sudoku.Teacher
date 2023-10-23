using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// This abstract extends the block class by being the umbrella that holds the common traits of the rows and columns.
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.Model
{
    public abstract class Line : Block
    {
        #region Attributes

        public List<Section> Sections { get; protected set; }

        #endregion

        #region Methods

        public Section Section(int i) { if (0 <= i && i < 3) return Sections.ElementAt(i); else throw new ArgumentException(); }
        public Field Field(int i) { if (0 <= i && i < 9) return Fields.ElementAt(i); else throw new ArgumentException(); }

        #endregion
    }
}