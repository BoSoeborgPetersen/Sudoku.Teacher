using Windows.Foundation;

namespace Sudoku.Teacher.ViewModel;

public partial class FieldVM(Field field) : ObservableObject
{
    public Field Field { get; } = field;
    public int X => Field.X;
    public int Y => Field.Y;
    public string Position => $"{Field.NumberX}{Field.LetterY}";
    public string Description => $"{Position}: {(Field.Solved ? Field.Final : string.Join(", ", Field.Candidates))}";
    /// <summary>The color from the tactic, or 5 if the tactic only uses some of the candidates.</summary>
    public int Color => Field.Color == 0 && Candidates.Exists(c => c.Role != 0) ? 5 : Field.Color;
    /// <summary>It was solved from the start, and not by a tactic or the user.</summary>
    public bool IsGiven { get; set; }
    /// <summary>It has the same number as another field in its row, column or box. Only updated while a new Sudoku is entered.</summary>
    [ObservableProperty]
    public partial bool IsConflict { get; set; }
    public string Final
    {
        get => Field.Solved ? Field.Final.ToString() : "";
        set
        {
            Field.Final = int.TryParse(value, out var number) && number is >= 1 and <= 9 ? number : 0;
            // Also removes text that is not a number between 1 and 9 from the view.
            OnPropertyChanged();
        }
    }
    public bool Unsolved => !Field.Solved;
    public List<CandidateVM> Candidates { get; } = [.. Enumerable.Range(1, 9).Select(n => new CandidateVM(field, n))];

    public void Select(Rect bounds)
    {
        if (Unsolved) WeakReferenceMessenger.Default.Send(new FieldSelected(this, bounds));
    }

    /// <summary>
    /// Solves the field with a number typed by the user.
    /// </summary>
    public void Enter(char character)
    {
        if (Unsolved && character is >= '1' and <= '9') WeakReferenceMessenger.Default.Send(new CandidateSelected(Field, character - '0'));
    }

    /// <summary>
    /// Has to be called when the Field has changed, because it does not notify about it itself.
    /// </summary>
    public void Refresh()
    {
        Candidates.ForEach(c => c.Refresh());
        OnPropertyChanged(""); // Everything can be different.
    }
}
