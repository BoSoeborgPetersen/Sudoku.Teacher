namespace Sudoku.Teacher.ViewModel;

public class CandidateVM(Field field, int number)
{
    public string Value => field.HasCandidate(number) ? number.ToString() : "";
    public SolidColorBrush Color => new(field.CandidateColor(number) switch
    {
        0 => Colors.Transparent,
        1 => Colors.LightBlue,
        2 => Colors.PaleVioletRed,
        3 => Colors.MediumPurple,
        _ => Colors.Black
    });

    public void Select()
    {
        if (field.HasCandidate(number)) WeakReferenceMessenger.Default.Send(new CandidateSelected(field, number));
    }
}
