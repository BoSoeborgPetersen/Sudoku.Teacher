namespace Sudoku.Teacher.ViewModel;

/// <summary>
/// Makes a new Sudoku with the difficulty chosen by the user.
/// </summary>
/// <param name="start">Is given the new Sudoku, and the name of its level.</param>
public partial class GenerateVM(Action<GameBoard, string> start) : ObservableObject
{
    // What it takes to solve a Sudoku of each level.
    private static readonly string[] Details =
    [
        "Many numbers from the start, and most fields have only one possible number. A good place to begin.",
        "Look for the fields where only one number is possible.",
        "Also look for numbers that only have one possible place in a row, a column or a box.",
        "Fewer numbers from the start, and sometimes a tactic with a pair of candidates.",
        "Needs a few of the advanced tactics, such as pairs, lines that claim boxes, and coloring.",
        "Needs several of the advanced tactics, such as X-wings, XY-wings and coloring.",
        "Needs the hardest tactics many times. These are rare, so it can take a while to find one."
    ];

    [ObservableProperty]
    public partial bool Show { get; set; }

    /// <summary>The position of the slider, from 0 to <see cref="HardestLevel"/>.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(LevelTitle))]
    [NotifyPropertyChangedFor(nameof(Detail))]
    public partial double Level { get; set; } = 1;

    public static double HardestLevel => RateDifficultyEngine.LevelCount - 1;
    public string LevelTitle => DifficultyVM.LevelTitle((int)Level);
    public string Detail => Details[(int)Level];

    public void Open() => Show = true;

    public void Close()
    {
        GenerateCommand.Cancel();
        Show = false;
    }

    [RelayCommand]
    private async Task Generate(CancellationToken cancellation)
    {
        int level = (int)Level;
        try
        {
            GameBoard gameBoard = await Task.Run(() => new GenerateEngine().Generate(level, cancellation), cancellation);
            // It can be closed after the Sudoku was found.
            if (cancellation.IsCancellationRequested) return;

            start(gameBoard, DifficultyVM.LevelTitle(level));
            Show = false;
        }
        catch (OperationCanceledException) { }
    }
}
