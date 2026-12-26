namespace Sudoku.Teacher.ViewModel;

public class TacticVM(int number, string name, int count, bool selected)
{
    public string Name => name;
    public int Count => count;
    public bool Selected => selected;
    public void ShowTacticDescription() => WeakReferenceMessenger.Default.Send(new ShowTacticDescription(number));
}
