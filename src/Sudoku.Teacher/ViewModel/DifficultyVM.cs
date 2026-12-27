namespace Sudoku.Teacher.ViewModel;

/// <summary>
/// Shows how difficult a Sudoku is, from the tactics that are needed to solve it.
/// </summary>
public partial class DifficultyVM : ObservableObject
{
    [ObservableProperty]
    public partial bool Show { get; set; }
    [ObservableProperty]
    public partial string Level { get; set; } = "";
    [ObservableProperty]
    public partial string Summary { get; set; } = "";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PercentText))]
    public partial int Percent { get; set; }
    /// <summary>The tactics that are used, or none if the Sudoku could not be rated.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasRating))]
    public partial List<TacticRatingVM> Tactics { get; set; } = [];

    public string PercentText => $"{Percent}%";
    public bool HasRating => Tactics.Count > 0;

    public void Open(string level, string summary, int percent = 0, List<TacticRatingVM>? tactics = null)
    {
        (Level, Summary, Percent, Tactics) = (level, summary, percent, tactics ?? []);
        Show = true;
    }

    public void Close() => Show = false;

    public static string LevelTitle(int level) => RateDifficultyEngine.LevelName(level) is var name ? $"{char.ToUpper(name[0])}{name[1..]}" : "";
}

public class TacticRatingVM(string name, int count, int points, int total)
{
    public string Name => name;
    public int Count => count;
    public int Points => points;
    public string CountText => $"{count} \u00D7";
    public string PointsText => $"{points} points";
    /// <summary>How much of the difficulty that comes from this tactic, in percent.</summary>
    public double Share => 100.0 * points / total;
}
