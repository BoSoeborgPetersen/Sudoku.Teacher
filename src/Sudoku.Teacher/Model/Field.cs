using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

/// <summary>
/// This class is the bottom class of the Sudoku board model, this is the building block that at the core of the model, 
/// all the other classes are used to keep track of the field objects.
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.Model
{
    public class Field : BaseClass // Change X, Y to derived with Position.
    {
        //#region Fields

        //private bool[] candidates = { true, true, true, true, true, true, true, true, true };

        //#endregion

        #region Attributes

        [XmlIgnore]
        public GameBoard GameBoard { get; private set; }

        public int X { get; set; }
        public int Y { get; set; }

        // For solved.
        public bool Solved { get; set; }

        // Solved.
        public int Final { get; set; }
        public int Color { get; set; }
	
        // Unsolved.
        public List<int> Candidates { get; set; }
        public List<int> CandidateColors { get; set; }

        #endregion

        #region DerivedProperties

        [XmlIgnore]
        public List<Block> Blocks { get { return GameBoard.Rows.Where(x => x.Position == Y).Cast<Block>().Union(GameBoard.Columns.Where(x => x.Position == X).Cast<Block>().Union(GameBoard.Boxes.Where(x => x.Position == (X + Y * 3))).Cast<Block>()).ToList(); } }
        [XmlIgnore]
        public int ArrayPosition { get { return X + Y * 9; } }
        //public int CandidateCount { get { return candidates.Where(x => x).Count(); } }
        [XmlIgnore]        
        public int CandidateCount { get { return Candidates.Where(x => x != 0).Count(); } }
        [XmlIgnore]
        public List<int> CandidatesList
        {
            get
            {
                return Candidates.Where(x => x != 0).ToList();
            }
        }
        [XmlIgnore]
        public string NumberX { get { return (X + 1).ToString(); } }
        [XmlIgnore]
        public char LetterY { get { return Y == 0 ? 'A' : Y == 1 ? 'B' : Y == 2 ? 'C' : Y == 3 ? 'D' : Y == 4 ? 'E' : Y == 5 ? 'F' : Y == 6 ? 'G' : Y == 7 ? 'H' : Y == 8 ? 'I' : 'X'; } }

        #endregion

        #region Methods

        public int Position(bool isX) { return isX ? X : Y; }
        //public bool HasCandidate(int v) { if (1 <= v && v <= 9) return candidates[v - 1]; else throw new ArgumentException(); }
        public bool HasCandidate(int v) { if (1 <= v && v <= 9) return Candidates.Contains(v); else throw new ArgumentException(); }
        public bool HasCandidateCount(List<int> values, int c) { return c == values.Where(v => HasCandidate(v)).Count(); }
        public bool HasAtLeastCandidateCount(List<int> values, int c) { return c <= values.Where(v => HasCandidate(v)).Count(); }
        public bool HasAtLeastReversedCandidateCount(List<int> values, int c)
        {
            return Enumerable.Range(1, 9).Where(x => !values.Contains(x) && HasCandidate(x)).Count() >= c;

            //int amount = 0;
            //for (int v = 1; v <= 9; v++) {
            //    if (!values.Contains(v) && HasCandidate(v)) {
            //        amount++;
            //    }
            //}
            //return amount >= c;
        }
        //public void AddCandidate(int v) { if (1 <= v && v <= 9) candidates[v - 1] = true; else throw new ArgumentException(); }
        public void AddCandidate(int v) { if (1 <= v && v <= 9) Candidates[v - 1] = v; else throw new ArgumentException(); }
        //public void RemoveCandidate(int v) { if (1 <= v && v <= 9) candidates[v - 1] = false; else throw new ArgumentException(); }
        public void RemoveCandidate(int v) { if (1 <= v && v <= 9) { Candidates[v - 1] = 0; NPC("Candidates"); } else throw new ArgumentException(); }
        public void RemoveCandidates(List<int> values) { foreach (int v in values) { RemoveCandidate(v); } }
        public void RemoveReversedCandidates(List<int> values) { for (int v = 1; v <= 9; v++) if (!values.Contains(v)) RemoveCandidate(v); }
        //public void SetCandidateValue(int v, bool isTrue) { if (1 <= v && v <= 9) candidates[v - 1] = isTrue; else throw new ArgumentException(); }
        public void SetCandidateValue(int v, bool isTrue) { if (1 <= v && v <= 9) Candidates[v - 1] = isTrue ? v : 0; else throw new ArgumentException(); }
        //public void SetCandidateValues(int v, bool isTrue) { if (1 <= v && v <= 9) candidates[v - 1] = isTrue; else throw new ArgumentException(); }
        public int CandidateColor(int v) { if (1 <= v && v <= 9) return CandidateColors[v - 1]; else throw new ArgumentException(); }
        public void SetCandidateColor(int v, int c) { if (HasCandidate(v) || c == 0) CandidateColors[v - 1] = c; }
        public void SetCandidatesColor(List<int> values, int c) { foreach (int v in values) { SetCandidateColor(v, c); } }
        public void SetReversedCandidatesColor(List<int> values, int c) { for (int v = 1; v <= 9; v++) if (!values.Contains(v)) SetCandidateColor(v, c); }
        public void SetSolved(int v)
        {
            if (!(1 <= v && v <= 9)) throw new ArgumentException();
            for (int v2 = 1; v2 <= 9; v2++)
            {
                //candidates[v2 - 1] = (v2 == v);
                Candidates[v2 - 1] = v2 == v ? v : 0;
            }
            this.Final = v;
            Solved = true;
        }
        public bool SameRow(Field f) { return Y == f.Y; }
        public bool SameColumn(Field f) { return X == f.X; }
        public bool SameLine(Field f) { return SameRow(f) || SameColumn(f); }
        public bool SameBox(Field f) { return (X / 3) == (f.X / 3) && (Y / 3) == (f.Y / 3); }
        public bool SameBlock(Field f) { return SameLine(f) || SameBox(f); }
        public bool HasWeakLink(Field f) { return SameBlock(f); }
        public void Overwrite(Field f) { if (f.X == X && f.Y == Y) { Solved = f.Solved; Final = f.Final; Color = f.Color; Candidates = new List<int>(f.Candidates); CandidateColors = new List<int>(f.CandidateColors); } else throw new ArgumentException(); }

        #endregion

        #region Constructor

        public Field(){ }

        public Field(GameBoard gameBoard, int x, int y){
            Candidates = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            CandidateColors = new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
		    GameBoard = gameBoard;
		    X = x;
		    Y = y;
	    }

        #endregion
    }
}