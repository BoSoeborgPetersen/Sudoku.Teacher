namespace Sudoku.Teacher.ViewModel;

public partial class TacticVM(int number, string name) : ObservableObject
{
    public int Number => number;
    public string Name => name;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsUsed))]
    public partial int Count { get; set; }
    [ObservableProperty]
    public partial bool Selected { get; set; }
    public bool IsUsed => Count > 0;

    public void ShowTacticDescription() => WeakReferenceMessenger.Default.Send(new ShowTacticDescription(number));
}
