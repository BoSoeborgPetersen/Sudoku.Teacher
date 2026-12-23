namespace Sudoku.Teacher.ViewModel;

public class CandidateVM(Field parent, int number)
{
    public string Value => parent.HasCandidate(number) ? number.ToString() : "";
    public SolidColorBrush Color => new(parent.CandidateColor(number) switch
    {
        0 => Colors.Transparent,
        1 => Colors.LightBlue,
        2 => Colors.PaleVioletRed,
        3 => Colors.MediumPurple,
        _ => Colors.Black
    });

    public void Select()
    {
        if (parent.HasCandidate(number)) WeakReferenceMessenger.Default.Send(new CandidateSelected(parent, number));
    }
}
