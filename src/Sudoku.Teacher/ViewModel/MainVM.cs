using System.Diagnostics.CodeAnalysis;

namespace Sudoku.Teacher.ViewModel;

public partial class MainVM : ObservableRecipient, IRecipient<ShowTacticDescription>, IRecipient<CandidateSelected>
{
    // The Sudoku shown when the application starts.
    private static readonly int[] StartSudoku =
    [
        4, 0, 2, 0, 5, 0, 0, 0, 6,
        0, 0, 7, 0, 0, 2, 1, 0, 5,
        0, 0, 0, 0, 0, 0, 8, 3, 0,
        0, 3, 0, 0, 0, 8, 2, 6, 4,
        7, 2, 1, 6, 0, 4, 5, 9, 8,
        6, 4, 8, 5, 0, 0, 0, 1, 0,
        0, 7, 4, 0, 0, 0, 0, 0, 0,
        8, 0, 6, 4, 0, 0, 3, 0, 0,
        2, 0, 0, 0, 6, 0, 4, 0, 7
    ];
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private static readonly MessageVM Welcome = new(MessageKind.Info, "Learn to solve a Sudoku",
        "Find the next tactic to see what it is based on, and apply it to go on. You can also click a field, or type a number in it, to solve it yourself.");

    public TacticDescriptionVM TacticDescriptionVM { get; } = new();
    public DifficultyVM DifficultyVM { get; } = new();
    public GenerateVM GenerateVM { get; }
    public AboutVM AboutVM { get; } = new();

    [ObservableProperty]
    public partial GameBoardVM GameBoardVM { get; set; }

    [ObservableProperty]
    public partial GameBoardVM NewGameBoard { get; set; }

    [ObservableProperty]
    public partial bool ShowEnterNewGameBoard { get; set; }

    /// <summary>Why the new Sudoku can not be used.</summary>
    [ObservableProperty]
    public partial string NewError { get; set; } = "";

    /// <summary>The newest message, which is not in the history yet.</summary>
    [ObservableProperty]
    public partial MessageVM Message { get; set; } = Welcome;
    /// <summary>The older messages, with the newest first.</summary>
    public ObservableCollection<MessageVM> History { get; } = [];
    public ZoomFieldVM ZoomField { get; } = new();

    public List<TacticVM> Tactics { get; } = [.. Tactic.All.Select((t, i) => new TacticVM(i + 1, t.Name))];
    public List<int> TacticsCount => TacticEngine.TacticsCount;
    public int TacticCount => TacticEngine.LastTacticNumber;
    public string CurrentTacticName => TacticEngine.CurrentTacticName;
    public bool CanApplyTactic => TacticEngine.HasApplicableTactic && !IsGameBoardFinished();
    public bool CanRevertTactic => TacticEngine.HasLastGameBoard();
    // A tactic is applied in two steps, where the first shows what it is based on.
    public string ApplyText => TacticEngine.DidLastTacticColor ? "Apply tactic" : "Find next tactic";
    public bool HasColors => TacticEngine.DidLastTacticColor;
    public string ApplyGlyph => TacticEngine.DidLastTacticColor ? "\uE73E" : "\uE82F";
    public int SolvedCount => GameBoardVM.GameBoard.Fields.Count(f => f.Solved);
    public string ProgressText => $"{SolvedCount} of 81 fields solved";

    private readonly ValidateEngine ValidateEngine = new();
    private readonly RateDifficultyEngine RateDifficultyEngine = new();
    private TacticEngine TacticEngine;
    private GameBoard start;

    public MainVM()
    {
        NewGameBoard = new();
        GenerateVM = new(StartGenerated);

        GameBoardVM gameBoard = new();
        for (int i = 0; i < StartSudoku.Length; i++) if (StartSudoku[i] != 0) gameBoard.GameBoard.Fields[i].SetSolved(StartSudoku[i]);
        Start(gameBoard);

        IsActive = true;
    }

    /// <summary>
    /// Shows a GameBoard, and starts over with solving it.
    /// </summary>
    [MemberNotNull(nameof(TacticEngine), nameof(GameBoardVM), nameof(start))]
    private void Start(GameBoardVM gameBoard)
    {
        TacticEngine = new(ValidateEngine);
        GameBoardVM = gameBoard;
        start = gameBoard.GameBoard.Copy;
        foreach (FieldVM f in gameBoard.Fields) f.IsGiven = !f.Unsolved;
        Refresh();
    }

    /// <summary>
    /// Has to be called when the GameBoard or the state of the TacticEngine has changed, because they do not notify about it themselves.
    /// </summary>
    private void Refresh()
    {
        ZoomField.FieldDeselected();
        GameBoardVM.Refresh();
        foreach (TacticVM t in Tactics) (t.Count, t.Selected) = (TacticsCount[t.Number - 1], t.Number == TacticCount);
        OnPropertyChanged(nameof(TacticsCount));
        OnPropertyChanged(nameof(TacticCount));
        OnPropertyChanged(nameof(CurrentTacticName));
        OnPropertyChanged(nameof(CanApplyTactic));
        OnPropertyChanged(nameof(CanRevertTactic));
        OnPropertyChanged(nameof(ApplyText));
        OnPropertyChanged(nameof(ApplyGlyph));
        OnPropertyChanged(nameof(HasColors));
        OnPropertyChanged(nameof(SolvedCount));
        OnPropertyChanged(nameof(ProgressText));
    }

    private void Tell(MessageKind kind, string title, string detail)
    {
        if (Message != Welcome) History.Insert(0, Message);
        Message = new(kind, title, detail);
    }

    public bool ApplyTactic()
    {
        if (!TacticEngine.HasApplicableTactic) return false;

        var success = TacticEngine.ApplyTactic(GameBoardVM.GameBoard);
        Refresh();

        if (success)
        {
            (MessageKind kind, string done) = TacticEngine.DidLastTacticColor ? (MessageKind.Found, "found") : (MessageKind.Applied, "applied");
            Tell(kind, $"{CurrentTacticName} {done}", $"{TacticEngine.LastTacticDescription}.");
        }
        if (!success || IsGameBoardFinished()) TellResult();

        return success;
    }

    public bool RevertTactic()
    {
        // It is not the number of a tactic, if no more tactics could be applied, or if the user solved a field.
        string undone = TacticCount >= 1 && TacticCount <= TacticEngine.NumberOfTactics ? CurrentTacticName : "Change";

        if (TacticEngine.LastGameBoard() is not { } gameBoard) return false;

        GameBoardVM.GameBoard.Overwrite(gameBoard);
        Refresh();

        Tell(MessageKind.Undone, $"{undone} undone", "The Sudoku is back to how it was before.");
        return true;
    }

    public void Reset()
    {
        Start(new());
        Tell(MessageKind.Info, "Empty board", "All fields can be any number. Click a field, or type a number in it, to solve it.");
    }

    /// <summary>
    /// Goes back to the Sudoku as it was before anything was solved.
    /// </summary>
    public void StartOver()
    {
        GameBoardVM.GameBoard.Overwrite(start);
        Start(GameBoardVM);
        Tell(MessageKind.Info, "Started over", "The Sudoku is back to how it was at the start.");
    }

    public bool Solve()
    {
        while (TacticEngine.HasApplicableTactic) TacticEngine.ApplyTactic(GameBoardVM.GameBoard);
        Refresh();
        TellResult();

        return IsGameBoardFinished();
    }

    private const string BrokenRule = "A number is used more than once in a row, column or box.";

    private void TellResult()
    {
        if (IsGameBoardFinished()) Tell(MessageKind.Success, "The Sudoku is solved", $"It took {TacticsCount.Sum()} steps with {TacticsCount.Count(c => c > 0)} different tactics.");
        else if (ValidateSudoku()) Tell(MessageKind.Problem, "Stuck", "The Sudoku could not be solved with the known tactics.");
        else Tell(MessageKind.Problem, "The Sudoku breaks the rules", BrokenRule);
    }

    /// <summary>
    /// Tells if the Sudoku can be solved, also when the known tactics can not do it.
    /// </summary>
    public void Validate()
    {
        if (!ValidateSudoku()) Tell(MessageKind.Problem, "The Sudoku breaks the rules", BrokenRule);
        else switch (ValidateEngine.CountSolutions(GameBoardVM.GameBoard, max: 2))
        {
            case 0: Tell(MessageKind.Problem, "The Sudoku has no solution", "It follows the rules, but the empty fields cannot be filled."); break;
            case 1: Tell(MessageKind.Success, "The Sudoku is valid", "It has exactly one solution."); break;
            default: Tell(MessageKind.Problem, "The Sudoku has several solutions", "It follows the rules, but a real Sudoku only has one solution."); break;
        }
    }

    /// <summary>
    /// Shows how difficult it is to solve the Sudoku from the start.
    /// </summary>
    public void Rate()
    {
        (GameBoard result, List<int> counts) = TacticEngine.SolveCopy(start);
        int rating = RateDifficultyEngine.DifficultyRating(counts);
        int percent = RateDifficultyEngine.DifficultyPercent(rating);

        if (start.Solved && ValidateEngine.ValidateGameBoard(start)) DifficultyVM.Open("Already solved", "There was nothing to solve from the start.");
        else if (!ValidateEngine.ValidateGameBoard(start)) DifficultyVM.Open("Breaks the rules", BrokenRule);
        else if (!result.Solved) DifficultyVM.Open("Too hard to rate", "The Sudoku could not be solved with the known tactics.");
        else
        {
            List<TacticRatingVM> tactics = [.. Tactic.All.Select((t, i) => new TacticRatingVM(t.Name, counts[i], counts[i] * t.Difficulty, rating)).Where(t => t.Count > 0)];
            DifficultyVM.Open(DifficultyVM.LevelTitle(RateDifficultyEngine.Level(percent)), $"It takes {counts.Sum()} steps with {tactics.Count} different tactics to solve the Sudoku from the start.", percent, tactics);
        }
    }

    private void StartGenerated(GameBoard generated, string level)
    {
        GameBoardVM gameBoard = new();
        gameBoard.GameBoard.Overwrite(generated);
        Start(gameBoard);
        Tell(MessageKind.Info, "New Sudoku", $"{level}, with {ProgressText} from the start.");
    }

    public void TypeNew()
    {
        NewError = "";
        ShowEnterNewGameBoard = true;
    }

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
            Tell(MessageKind.Problem, "The file could not be opened", e.Message);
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

        Tell(MessageKind.Info, "Sudoku opened", ProgressText + " from the start.");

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
            Tell(MessageKind.Problem, "The file could not be saved", e.Message);
        }
    }

    public void SaveStream(Stream stream)
    {
        // Remove the old content, or the end of it would be left, when it is longer than the new.
        if (stream.CanSeek) stream.SetLength(0);
        JsonSerializer.Serialize(stream, GameBoardVM.GameBoard.Fields, JsonOptions);

        Tell(MessageKind.Info, "Sudoku saved", "It can be opened again with Load.");
    }

    public void ClearHistory()
    {
        History.Clear();
        Message = Welcome;
    }

    public void ExplainTactic() => Tactics[TacticCount - 1].ShowTacticDescription();

    public void Receive(ShowTacticDescription message) => TacticDescriptionVM.Open(message.Value, TacticEngine.TacticName(message.Value));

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

        string position = $"{field.NumberX}{field.LetterY}";
        if (!success) Tell(MessageKind.Problem, $"{position} cannot be {candidate}", "The Sudoku would have no solution with that number.");
        else Tell(MessageKind.Applied, $"{position} is {candidate}", "You solved the field yourself.");
        if (success && IsGameBoardFinished()) Tell(MessageKind.Success, "The Sudoku is solved", "Well done!");
    }

    public void SaveNew()
    {
        if (!ValidateEngine.ValidateGameBoard(NewGameBoard.GameBoard))
        {
            NewError = BrokenRule;
            return;
        }

        foreach (Field f in NewGameBoard.GameBoard.Fields.Where(x => x.Solved)) f.SetSolved(f.Final);
        Start(NewGameBoard);
        NewGameBoard = new();
        ShowEnterNewGameBoard = false;
        Tell(MessageKind.Info, "New Sudoku", ProgressText + " from the start.");
    }

    public void ClearNew()
    {
        NewGameBoard = new();
        NewError = "";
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

    public List<int> SolvedTacticsCount() => TacticEngine.SolveCopy(start).TacticsCount;

    public string TacticName(int number) => TacticEngine.TacticName(number);

    public bool IsGameBoardFinished() => ValidateEngine.ValidateFinishedGameBoard(GameBoardVM.GameBoard);

    public Field Field(int x, int y) => GameBoardVM.GameBoard.Field(x, y);

    public bool ValidateSudoku() => ValidateEngine.ValidateGameBoard(GameBoardVM.GameBoard);
}
