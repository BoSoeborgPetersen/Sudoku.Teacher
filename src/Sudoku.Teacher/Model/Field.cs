using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace Sudoku.Teacher.Model;

public class Field : ObservableObject // Change X, Y to derived with Position.
{
    //private bool[] candidates = { true, true, true, true, true, true, true, true, true };

    [XmlIgnore]
    [JsonIgnore]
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

    [XmlIgnore]
    [JsonIgnore]
    public List<Block> Blocks => GameBoard.Rows.Where(x => x.Position == Y).Cast<Block>().Concat(GameBoard.Columns.Where(x => x.Position == X).Cast<Block>().Concat(GameBoard.Boxes.Where(x => x.Position == (X + Y * 3))).Cast<Block>()).ToList();
    [XmlIgnore]
    [JsonIgnore]
    public int ArrayPosition => X + Y * 9;
    //public int CandidateCount { get { return candidates.Where(x => x).Count(); } }
    [XmlIgnore]
    [JsonIgnore]
    public int CandidateCount => Candidates.Where(x => x != 0).Count();
    [XmlIgnore]
    [JsonIgnore]
    public List<int> CandidatesList
    {
        get
        {
            return Candidates.Where(x => x != 0).ToList();
        }
    }
    [XmlIgnore]
    [JsonIgnore]
    public string NumberX => (X + 1).ToString();
    [XmlIgnore]
    [JsonIgnore]
    public char LetterY => Y == 0 ? 'A' : Y == 1 ? 'B' : Y == 2 ? 'C' : Y == 3 ? 'D' : Y == 4 ? 'E' : Y == 5 ? 'F' : Y == 6 ? 'G' : Y == 7 ? 'H' : Y == 8 ? 'I' : 'X';

    public int Position(bool isX) => isX ? X : Y;
    //public bool HasCandidate(int v) { if (1 <= v && v <= 9) return candidates[v - 1]; else throw new ArgumentException(); }
    public bool HasCandidate(int v) => Candidates.Contains(v);
    public bool HasCandidateCount(List<int> values, int c) => c == values.Where(v => HasCandidate(v)).Count();
    public bool HasAtLeastCandidateCount(List<int> values, int c) => c <= values.Where(v => HasCandidate(v)).Count();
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
    public void RemoveCandidate(int v) { if (1 <= v && v <= 9) { Candidates[v - 1] = 0; OnPropertyChanged(nameof(Candidates)); } else throw new ArgumentException(); }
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
        for (int v2 = 1; v2 <= 9; v2++)
        {
            //candidates[v2 - 1] = (v2 == v);
            Candidates[v2 - 1] = v2 == v ? v : 0;
        }
        Final = v;
        Solved = true;
    }
    public bool SameRow(Field f) => Y == f.Y;
    public bool SameColumn(Field f) => X == f.X;
    public bool SameLine(Field f) => SameRow(f) || SameColumn(f);
    public bool SameBox(Field f) => (X / 3) == (f.X / 3) && (Y / 3) == (f.Y / 3);
    public bool SameBlock(Field f) => SameLine(f) || SameBox(f);
    public bool HasWeakLink(Field f) => SameBlock(f);
    public void Overwrite(Field f) { if (f.X == X && f.Y == Y) { Solved = f.Solved; Final = f.Final; Color = f.Color; Candidates = new List<int>(f.Candidates); CandidateColors = new List<int>(f.CandidateColors); } else throw new ArgumentException(); }

    public Field() { }

    public Field(GameBoard gameBoard, int x, int y)
    {
        Candidates = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        CandidateColors = new List<int>() { 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        GameBoard = gameBoard;
        X = x;
        Y = y;
    }
}