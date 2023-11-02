namespace Sudoku.Teacher.Model;

public class Field : ObservableObject // Change X, Y to derived with Position.
{
    [JsonIgnore]
    public GameBoard GameBoard { get; private set; }

    public int X { get; set; }
    public int Y { get; set; }

    // For solved.
    [JsonIgnore]
    public bool Solved => Final != 0;

    // Solved.
    public int Final { get; set; }
    public int Color { get; set; }

    // Unsolved.
    public List<int> Candidates { get; set; }
    public List<int> CandidateColors { get; set; }

    [JsonIgnore]
    public List<Block> Blocks => GameBoard.Rows.Where(x => x.Position == Y).Cast<Block>().Concat(GameBoard.Columns.Where(x => x.Position == X).Cast<Block>().Concat(GameBoard.Boxes.Where(x => x.Position == (X + Y * 3))).Cast<Block>()).ToList();
    [JsonIgnore]
    public int ArrayPosition => X + Y * 9;
    [JsonIgnore]
    public int CandidateCount => Candidates.Count(x => x != 0);
    [JsonIgnore]
    public List<int> CandidatesList => Candidates.Where(x => x != 0).ToList();
    [JsonIgnore]
    public string NumberX => (X + 1).ToString();
    [JsonIgnore]
    public char LetterY => (char)(Y + 65); 

    public int Position(bool isX) => isX ? X : Y;
    public bool HasCandidate(int v) => Candidates.Contains(v);
    public bool HasCandidateCount(List<int> values, int c) => c == values.Where(v => HasCandidate(v)).Count();
    public bool HasAtLeastCandidateCount(List<int> values, int c) => c <= values.Where(v => HasCandidate(v)).Count();
    public bool HasAtLeastReversedCandidateCount(List<int> values, int c) =>
        Enumerable.Range(1, 9).Where(x => !values.Contains(x) && HasCandidate(x)).Count() >= c;
    public void AddCandidate(int v) => Candidates[v - 1] = v;
    public void RemoveCandidate(int v) { if (1 <= v && v <= 9) { Candidates[v - 1] = 0; OnPropertyChanged(nameof(Candidates)); } else throw new ArgumentException(); }
    public void RemoveCandidates(List<int> values) { foreach (int v in values) { RemoveCandidate(v); } }
    public void KeepCandidates(List<int> values) { for (int v = 1; v <= 9; v++) if (!values.Contains(v)) RemoveCandidate(v); }
    public void SetCandidateValue(int v, bool isTrue) { if (1 <= v && v <= 9) Candidates[v - 1] = isTrue ? v : 0; else throw new ArgumentException(); }
    public int CandidateColor(int v) => CandidateColors[v - 1];
    public void SetCandidateColor(int v, int c) => CandidateColors[v - 1] = HasCandidate(v) || c == 0 ? c : CandidateColors[v - 1];
    public void SetCandidatesColor(List<int> values, int c) => values.ForEach(v => SetCandidateColor(v, c));
    public void SetReversedCandidatesColor(List<int> values, int c) { for (int v = 1; v <= 9; v++) if (!values.Contains(v)) SetCandidateColor(v, c); }
    public void SetSolved(int v)
    {
        for (int v2 = 1; v2 <= 9; v2++)
        {
            Candidates[v2 - 1] = v2 == v ? v : 0;
        }
        Final = v;
    }
    public bool SameRow(Field f) => Y == f.Y;
    public bool SameColumn(Field f) => X == f.X;
    public bool SameLine(Field f) => SameRow(f) || SameColumn(f);
    public bool SameBox(Field f) => (X / 3) == (f.X / 3) && (Y / 3) == (f.Y / 3);
    public bool SameBlock(Field f) => SameLine(f) || SameBox(f);
    public void Overwrite(Field f) { if (f.X == X && f.Y == Y) { Final = f.Final; Color = f.Color; Candidates = new List<int>(f.Candidates); CandidateColors = new List<int>(f.CandidateColors); } else throw new ArgumentException(); }

    public Field() { }

    public Field(GameBoard gameBoard, int x, int y)
    {
        Candidates = Enumerable.Range(1, 9).ToList();
        CandidateColors = Enumerable.Repeat(0, 9).ToList();
        GameBoard = gameBoard;
        X = x;
        Y = y;
    }
}