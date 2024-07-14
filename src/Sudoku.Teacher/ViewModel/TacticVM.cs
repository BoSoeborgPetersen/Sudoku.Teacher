namespace Sudoku.Teacher.ViewModel;

public class TacticVM
{
    public string Name { get; set; }
    //public int Number { get; set; }
    public int Count { get; set; }
    public bool Selected { get; set; }
    public void ShowTacticDescription() => WeakReferenceMessenger.Default.Send(new ShowTacticDescription(Count));
}
