using Windows.Foundation;

namespace Sudoku.Teacher.ViewModel;

public class FieldVM(Field field) : ObservableObject
{
    public Field Field { get; } = field;
    public int X => Field.X;
    public int Y => Field.Y;
    public string Position => $"{Field.NumberX}{Field.LetterY}";
    public string Description => $"{Position}: {(Field.Solved ? Field.Final : string.Join(", ", Field.Candidates))}";
    public SolidColorBrush Color => new(Field.Color switch
    {
        0 => Colors.White,
        1 => Colors.DarkOrange,
        2 => Colors.DarkGreen,
        3 => Colors.DarkBlue,
        4 => Colors.Beige,
        _ => Colors.Black
    });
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
    public List<CandidateVM> Candidates => [.. Enumerable.Range(1, 9).Select(n => new CandidateVM(Field, n))];

    public void Select(Rect bounds) => WeakReferenceMessenger.Default.Send(new FieldSelected(this, bounds));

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
    public void Refresh() => OnPropertyChanged(""); // Everything can be different.
}
