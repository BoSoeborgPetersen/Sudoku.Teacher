using System.Diagnostics.CodeAnalysis;

namespace Sudoku.Teacher.ViewModel;

public partial class MainVM : ObservableRecipient, IRecipient<ShowTacticDescription>, IRecipient<CandidateSelected>
{
    // The Sudoku shown when the application starts.
    private static readonly int[] StartSudoku =
    [
        4, 0, 6, 0, 2, 0, 1, 0, 5,
        0, 0, 7, 3, 0, 6, 9, 0, 0,
        0, 0, 0, 1, 0, 8, 0, 0, 0,
        5, 0, 0, 0, 0, 0, 0, 0, 8,
        0, 9, 0, 5, 3, 1, 0, 4, 0,
        6, 0, 0, 0, 0, 0, 0, 0, 1,
        0, 0, 0, 4, 0, 2, 0, 0, 0,
        0, 0, 4, 6, 0, 3, 8, 0, 0,
        8, 0, 3, 0, 7, 0, 6, 0, 4
    ];
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public TacticDescriptionVM TacticDescriptionVM { get; } = new();
    public DifficultyVM DifficultyVM { get; } = new();

    [ObservableProperty]
    public partial GameBoardVM GameBoardVM { get; set; }

    [ObservableProperty]
    public partial GameBoardVM NewGameBoard { get; set; }

    [ObservableProperty]
    public partial bool ShowEnterNewGameBoard { get; set; }

    [ObservableProperty]
    public partial int ConsoleIndex { get; set; }

    public ObservableCollection<StringVM> ConsoleTexts { get; } = [];
    public ZoomFieldVM ZoomField { get; } = new();

    public List<TacticVM> Tactics => [.. Enumerable.Range(1, TacticEngine.NumberOfTactics)
        .Select(n => new TacticVM(n, TacticEngine.TacticName(n), TacticsCount[n - 1], selected: n == TacticEngine.LastTacticNumber))];
    public List<int> TacticsCount => TacticEngine.TacticsCount;
    public int TacticCount => TacticEngine.LastTacticNumber;
    public string CurrentTacticName => TacticEngine.CurrentTacticName;
    public bool CanApplyTactic => TacticEngine.HasApplicableTactic;
    public bool CanRevertTactic => TacticEngine.HasLastGameBoard();

    private readonly ValidateEngine ValidateEngine = new();
    private readonly RateDifficultyEngine RateDifficultyEngine = new();
    private TacticEngine TacticEngine;

    public MainVM()
    {
        NewGameBoard = new();

        GameBoardVM gameBoard = new();
        for (int i = 0; i < StartSudoku.Length; i++) if (StartSudoku[i] != 0) gameBoard.GameBoard.Fields[i].SetSolved(StartSudoku[i]);
        Start(gameBoard);

        IsActive = true;
    }

    /// <summary>
    /// Shows a GameBoard, and starts over with solving it.
    /// </summary>
    [MemberNotNull(nameof(TacticEngine), nameof(GameBoardVM))]
    private void Start(GameBoardVM gameBoard)
    {
        TacticEngine = new(ValidateEngine);
        GameBoardVM = gameBoard;
        Refresh();
    }

    /// <summary>
    /// Has to be called when the GameBoard or the state of the TacticEngine has changed, because they do not notify about it themselves.
    /// </summary>
    private void Refresh()
    {
        ZoomField.FieldDeselected();
        GameBoardVM.Refresh();
        OnPropertyChanged(nameof(Tactics));
        OnPropertyChanged(nameof(TacticsCount));
        OnPropertyChanged(nameof(TacticCount));
        OnPropertyChanged(nameof(CurrentTacticName));
        OnPropertyChanged(nameof(CanApplyTactic));
        OnPropertyChanged(nameof(CanRevertTactic));
    }

    /// <summary>
    /// Writes to the console, where the newest text is at the top.
    /// </summary>
    private void Log(string text)
    {
        ConsoleTexts.Insert(0, new(text));
        ConsoleIndex = 0;
        // The selection of the list has moved with the text that was at the top before.
        OnPropertyChanged(nameof(ConsoleIndex));
    }

    public bool ApplyTactic()
    {
        if (!TacticEngine.HasApplicableTactic) return false;

        var success = TacticEngine.ApplyTactic(GameBoardVM.GameBoard);
        Refresh();

        Log("----------------------------------");
        if (success)
        {
            if (!string.IsNullOrWhiteSpace(TacticEngine.LastTacticDescription)) Log(TacticEngine.LastTacticDescription);
            Log($"Tactic {TacticEngine.CurrentTacticName} was {(TacticEngine.DidLastTacticColor ? "colored" : "applied")}");
        }
        else LogResult();

        return success;
    }

    public bool RevertTactic()
    {
        // The name is not the name of a tactic, if no more tactics could be applied.
        string tacticName = TacticEngine.LastTacticNumber > TacticEngine.NumberOfTactics ? "" : $"{TacticEngine.CurrentTacticName} ";
        bool didColor = TacticEngine.DidLastTacticColor;
        bool isManualChange = TacticEngine.LastTacticNumber == 0;

        if (TacticEngine.LastGameBoard() is not { } gameBoard) return false;

        GameBoardVM.GameBoard.Overwrite(gameBoard);
        Refresh();

        Log(isManualChange ? "The change was reverted" : $"Tactic {tacticName}was {(didColor ? "uncolored" : "reverted")}");
        return true;
    }

    public void Reset()
    {
        Start(new());
        Log("The Sudoku was reset");
    }

    public bool Solve()
    {
        while (TacticEngine.HasApplicableTactic) TacticEngine.ApplyTactic(GameBoardVM.GameBoard);
        Refresh();
        LogResult();

        return IsGameBoardFinished();
    }

    private void LogResult() => Log(
        IsGameBoardFinished() ? "The Sudoku was solved" :
        ValidateSudoku() ? "The Sudoku could not be solved with the known tactics" :
        "The Sudoku can not be solved, because it breaks the rules");

    /// <summary>
    /// Tells if the Sudoku can be solved, also when the known tactics can not do it.
    /// </summary>
    public void Validate() => Log(
        !ValidateSudoku() ? "The Sudoku breaks the rules, because a number is used more than once in a row, column or box" :
        ValidateEngine.CountSolutions(GameBoardVM.GameBoard, max: 2) switch
        {
            0 => "The Sudoku follows the rules, but it has no solution",
            1 => "The Sudoku is valid, because it has exactly one solution",
            _ => "The Sudoku follows the rules, but it has more than one solution"
        });

    /// <summary>
    /// Shows how difficult it is to solve the rest of the Sudoku.
    /// </summary>
    public void Rate()
    {
        (GameBoard result, List<int> counts) = SolveCopy();
        int rating = RateDifficultyEngine.DifficultyRating(counts);
        int percent = RateDifficultyEngine.DifficultyPercent(rating);

        TacticDescriptionVM.Close();
        DifficultyVM.Open(
            [.. Tactic.All.Select((t, i) => new TacticRatingVM(t.Name, counts[i], t.Difficulty))],
            IsGameBoardFinished() ? "The Sudoku is already solved" :
            !ValidateSudoku() ? "The Sudoku can not be solved, because it breaks the rules" :
            ValidateEngine.ValidateFinishedGameBoard(result) ? $"Difficulty: {percent}% ({RateDifficultyEngine.DifficultyLevel(percent)})" :
            "The Sudoku could not be solved with the known tactics");
    }

    public void New() => ShowEnterNewGameBoard = true;

    [RelayCommand]
    private async Task Load()
    {
        FileOpenPicker picker = new(App.Window.AppWindow.Id) { SuggestedStartLocation = PickerLocationId.DocumentsLibrary, FileTypeFilter = { ".sud" } };
        PickFileResult file = await picker.PickSingleFileAsync();
        if (file is not null) LoadFile(file.Path);
    }

    public void LoadFile(string path)
    {
        try
        {
            using Stream stream = File.OpenRead(path);
            LoadStream(stream);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException or InvalidDataException)
        {
            Log($"The Sudoku file could not be opened: {e.Message}");
        }
    }

    public void LoadStream(Stream stream)
    {
        // Read the whole file, before the current Sudoku is replaced, so it is kept if the file is not valid.
        var fields = JsonSerializer.Deserialize<List<Field>>(stream);
        if (fields is null || fields.Count != 81 || !fields.All(IsValid) || fields.DistinctBy(f => f.ArrayPosition).Count() != 81)
            throw new InvalidDataException("The file does not contain a Sudoku.");

        GameBoardVM gameBoard = new();
        fields.ForEach(f => gameBoard.GameBoard.Field(f.X, f.Y).Overwrite(f));
        Start(gameBoard);

        Log("The Sudoku file was opened");

        static bool IsValid(Field f) => f is { X: >= 0 and < 9, Y: >= 0 and < 9, Final: >= 0 and <= 9, CandidateColors.Count: 9, Candidates: not null } && f.Candidates.All(c => c is >= 0 and <= 9);
    }

    [RelayCommand]
    private async Task Save()
    {
        FileSavePicker picker = new(App.Window.AppWindow.Id) { SuggestedStartLocation = PickerLocationId.DocumentsLibrary, DefaultFileExtension = ".sud" };
        picker.FileTypeChoices.Add("Sudoku file", [".sud"]);
        PickFileResult file = await picker.PickSaveFileAsync();
        if (file is not null) SaveFile(file.Path);
    }

    public void SaveFile(string path)
    {
        try
        {
            using Stream stream = File.OpenWrite(path);
            SaveStream(stream);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            Log($"The Sudoku file could not be saved: {e.Message}");
        }
    }

    public void SaveStream(Stream stream)
    {
        // Remove the old content, or the end of it would be left, when it is longer than the new.
        if (stream.CanSeek) stream.SetLength(0);
        JsonSerializer.Serialize(stream, GameBoardVM.GameBoard.Fields, JsonOptions);

        Log("The Sudoku file was saved");
    }

    public void ClearConsole() => ConsoleTexts.Clear();

    public void Receive(ShowTacticDescription message)
    {
        DifficultyVM.Close();
        TacticDescriptionVM.Open(message.Value, TacticEngine.TacticName(message.Value));
    }

    /// <summary>
    /// Solves a field with the candidate selected by the user, if the Sudoku still has a solution.
    /// </summary>
    public void Receive(CandidateSelected message)
    {
        (Field field, int candidate) = message.Value;
        Field change = new(null, field.X, field.Y);
        change.SetSolved(candidate);
        bool success = RequestChange(change);
        Refresh();

        Log($"The field {field.NumberX}{field.LetterY} {(success ? "was solved with" : "can not be")} {candidate}");
    }

    public void SaveNew()
    {
        if (!ValidateEngine.ValidateGameBoard(NewGameBoard.GameBoard))
        {
            Log("The new Sudoku breaks the rules, because a number is used more than once in a row, column or box");
            return;
        }

        foreach (Field f in NewGameBoard.GameBoard.Fields.Where(x => x.Solved)) f.SetSolved(f.Final);
        Start(NewGameBoard);
        NewGameBoard = new();
        ShowEnterNewGameBoard = false;
    }

    public void CloseNew() => ShowEnterNewGameBoard = false;

    private static void ApplyChange(GameBoard gameBoard, Field field)
    {
        Field changeField = gameBoard.Field(field.X, field.Y);
        changeField.Candidates = [.. field.Candidates];
        changeField.Final = 0;
        if (field.Solved) changeField.SetSolved(field.Final);
    }

    /// <summary>
    /// Changes a field, if the Sudoku still has a solution.
    /// </summary>
    public bool RequestChange(Field field)
    {
        GameBoard copy = GameBoardVM.GameBoard.Copy;
        ApplyChange(copy, field);
        if (!ValidateEngine.ValidateGameBoardWithChange(copy)) return false;

        TacticEngine.PrepareManualChange(GameBoardVM.GameBoard);
        ApplyChange(GameBoardVM.GameBoard, field);
        return true;
    }

    public int DifficultyRating() => RateDifficultyEngine.DifficultyRating(SolvedTacticsCount());

    public List<int> TacticsDifficulty() => RateDifficultyEngine.TacticsDifficulty;

    public List<int> SolvedTacticsCount() => SolveCopy().TacticsCount;

    private (GameBoard Result, List<int> TacticsCount) SolveCopy()
    {
        GameBoard gameBoard = GameBoardVM.GameBoard.Copy;
        TacticEngine tacticEngine = new(ValidateEngine);
        while (tacticEngine.HasApplicableTactic) tacticEngine.ApplyTactic(gameBoard);
        return (gameBoard, tacticEngine.TacticsCount);
    }

    public string TacticName(int number) => TacticEngine.TacticName(number);

    public bool IsGameBoardFinished() => ValidateEngine.ValidateFinishedGameBoard(GameBoardVM.GameBoard);

    public Field Field(int x, int y) => GameBoardVM.GameBoard.Field(x, y);

    public bool ValidateSudoku() => ValidateEngine.ValidateGameBoard(GameBoardVM.GameBoard);
}
