namespace Sudoku.Teacher.ViewModel;

public partial class FieldVM(MainVM mainVM, Field field) : ObservableObject
{
    public MainVM MainVM { get; set; } = mainVM;
    public int X => Field.X;
    public int Y => Field.Y;
    private double width;
    //public double Width(double d) => width = d;
    //public double Width { set { width = value; } }
    //public double Width { get; set; }
    private double height;
    //public double Height(double h) => height = h;
    //public double Height { set { height = value; } }
    //public double Height { get; set; }
    public void SizeChanged(object _, SizeChangedEventArgs args) { width = args.NewSize.Width; height = args.NewSize.Height; }
    public Field Field { get; set; } = field;
    //public List<Field> Fields => Box.Fields;
    public SolidColorBrush Color => new(Field.Color == 0 ? Colors.White : Field.Color == 1 ? Colors.DarkOrange : Field.Color == 2 ? Colors.DarkGreen : Field.Color == 3 ? Colors.DarkBlue : Field.Color == 4 ? Colors.Beige : Colors.Black);
    //public string Final => Field.Final == 0 ? "" : Field.Final.ToString();
    public string Final { get { return Field.Final == 0 ? "" : Field.Final.ToString(); } set { Field.Final = int.TryParse(value, out var variable) ? variable : 0; } }
    public bool Unsolved => !Field.Solved;
    //public List<int> Candidates => Field.Candidates;
    //public List<int> Candidates => Enumerable.Range(1, 9).Select(i => Field.HasCandidate(i) ? i : 0).ToList();
    public List<bool> HasCandidates => Enumerable.Range(1, 9).Select(i => Field.HasCandidate(i)).ToList();
    //public List<CandidateVM> Candidates => Enumerable.Range(1, 9).Select(i => new CandidateVM(Field.HasCandidate(i) ? i.ToString() : "")).ToList();
    public List<CandidateVM> Candidates => Enumerable.Range(1, 9).Select(i => Field.HasCandidate(i) ? i.ToString() : "").Zip(CandidateColors, (n, c) => new CandidateVM(n, c)).ToList();
    public List<int> CandidateColors => Field.CandidateColors;
    //public void RemoveCandidate(int v) { if (1 <= v && v <= 9) { Candidates[v - 1] = 0; OnPropertyChanged(nameof(Candidates)); } else throw new ArgumentException(); }
    public void SetSolved(int v) => Field.SetSolved(v);
    //public void Selected() => MainVM.FieldSelected(this, 0, 0, 0, 0);
    public void Selected() => WeakReferenceMessenger.Default.Send(new FieldSelected(this, (int)width, (int)height));

    public void NPC() => OnPropertyChanged(nameof(Final));
}
