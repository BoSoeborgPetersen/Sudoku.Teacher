namespace Sudoku.Teacher.ViewModel;

public class CandidateVM(string value, int color)
{
    public string Value { get; set; } = value;
    public SolidColorBrush Color { get; } = new(color == 0 ? Colors.Transparent : color == 1 ? Colors.LightBlue : color == 2 ? Colors.PaleVioletRed : color == 3 ? Colors.MediumPurple : Colors.Black);
}
