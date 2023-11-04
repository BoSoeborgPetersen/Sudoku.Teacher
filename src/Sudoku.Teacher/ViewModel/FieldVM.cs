namespace Sudoku.Teacher.ViewModel;

public class FieldVM : ObservableObject
{
    public MainVM MainVM { get; set; }
    public int X => Field.X;
    public int Y => Field.Y;
    public Field Field { get; set; }
    //public List<Field> Fields => Box.Fields;
    public int Color => Field.Color;
    public string Final => Field.Final == 0 ? "" : Field.Final.ToString();
    public bool Unsolved => !Field.Solved;
    //public List<int> Candidates => Field.Candidates;
    //public List<int> Candidates => Enumerable.Range(1, 9).Select(i => Field.HasCandidate(i) ? i : 0).ToList();
    public List<bool> HasCandidates => Enumerable.Range(1, 9).Select(i => Field.HasCandidate(i)).ToList();
    public List<int> CandidateColors => Field.CandidateColors;
    //public void RemoveCandidate(int v) { if (1 <= v && v <= 9) { Candidates[v - 1] = 0; OnPropertyChanged(nameof(Candidates)); } else throw new ArgumentException(); }
    public void SetSolved(int v) => Field.SetSolved(v);


    public FieldVM(MainVM mainVM, Field field)
    {
        MainVM = mainVM;
        Field = field;
    }
}
