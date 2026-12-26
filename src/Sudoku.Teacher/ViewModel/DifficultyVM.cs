namespace Sudoku.Teacher.ViewModel;

/// <summary>
/// Shows how difficult a Sudoku is, from the tactics that are needed to solve it.
/// </summary>
public partial class DifficultyVM : ObservableObject
{
    [ObservableProperty]
    public partial bool Show { get; set; }
    [ObservableProperty]
    public partial List<TacticRatingVM> Tactics { get; set; } = [];
    [ObservableProperty]
    public partial string Summary { get; set; } = "";

    public void Open(List<TacticRatingVM> tactics, string summary)
    {
        Tactics = tactics;
        Summary = summary;
        Show = true;
    }

    public void Close() => Show = false;
}

public class TacticRatingVM(string name, int count, int difficulty)
{
    public string Name => name;
    public int Count => count;
    public int Difficulty => difficulty;
    public int Points => count * difficulty;
}
