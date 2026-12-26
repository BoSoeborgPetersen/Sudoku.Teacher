using System.Diagnostics;

namespace Sudoku.Teacher.Model;

[DebuggerDisplay("X: {X}, Y: {Y}")]
public class Field
{
    [JsonIgnore]
    public GameBoard GameBoard { get; } = null!; // Not set for a field that is not on a GameBoard, e.g. when it is read from a file.

    public int X { get; set; }
    public int Y { get; set; }
    public int Final { get; set; } // 0 if it is not solved.
    public int Color { get; set; }
    public List<int> Candidates { get; set; } = [];
    public List<int> CandidateColors { get; set; } = [];

    [JsonIgnore]
    public bool Solved => Final != 0;
    [JsonIgnore]
    public int CandidateCount => Candidates.Count;
    [JsonIgnore]
    public int ArrayPosition => X + Y * 9;
    [JsonIgnore]
    public List<Block> Blocks => field ??= [GameBoard.Rows[Y], GameBoard.Columns[X], GameBoard.Box(X / 3, Y / 3)];

    // The position as it is shown to the user, e.g. '3B'.
    [JsonIgnore]
    public string NumberX => $"{X + 1}";
    [JsonIgnore]
    public char LetterY => (char)('A' + Y);

    public Field() { }

    public Field(GameBoard? gameBoard, int x, int y)
    {
        GameBoard = gameBoard!;
        (X, Y) = (x, y);
        Candidates = [.. Enumerable.Range(1, 9)];
        CandidateColors = [.. new int[9]];
    }

    public int Position(bool isX) => isX ? X : Y;

    public bool HasCandidate(int c) => Candidates.Contains(c);
    public bool HasCandidateCount(IEnumerable<int> candidates, int count) => candidates.Count(HasCandidate) == count;
    public bool CanBe(int c) => !Solved && HasCandidate(c);
    public void RemoveCandidate(int c) => Candidates.Remove(c);
    public void RemoveCandidates(IEnumerable<int> candidates) => Candidates.RemoveAll(candidates.Contains);
    public void KeepCandidates(IEnumerable<int> candidates) => Candidates.RemoveAll(c => !candidates.Contains(c));

    public int CandidateColor(int c) => CandidateColors[c - 1];
    public void SetCandidateColor(int c, int color) { if (color == 0 || HasCandidate(c)) CandidateColors[c - 1] = color; }
    public void SetCandidatesColor(IEnumerable<int> candidates, int color) { foreach (int c in candidates) SetCandidateColor(c, color); }

    public void SetSolved(int number)
    {
        KeepCandidates([number]);
        Final = number;
    }

    public bool SameBlock(Field f) => X == f.X || Y == f.Y || (X / 3 == f.X / 3 && Y / 3 == f.Y / 3);

    public void Overwrite(Field f)
    {
        if ((f.X, f.Y) != (X, Y)) throw new ArgumentException("The fields do not have the same position.", nameof(f));

        (Final, Color) = (f.Final, f.Color);
        Candidates = [.. f.Candidates.Where(c => c != 0)];
        CandidateColors = [.. f.CandidateColors];
    }
}
