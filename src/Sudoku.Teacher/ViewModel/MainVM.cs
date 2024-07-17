namespace Sudoku.Teacher.ViewModel;

public partial class MainVM : ObservableRecipient, IRecipient<ShowTacticDescription>
{
    public TacticDescriptionVM TacticDescriptionVM { get; set; } = new();
    // --------------------------------

    private const string DataFolderName = "SudokuXXX";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TacticCountIndex))]
    [NotifyPropertyChangedFor(nameof(TacticsCount))]
    [NotifyPropertyChangedFor(nameof(TacticsIsCurrent))]
    private GameBoardVM gameBoardVM;
    public ObservableCollection<StringVM> ConsoleTexts { get; } = [];
    [ObservableProperty]
    private int consoleIndex;

    //public List<TacticVM> Tactics => TacticEngine.TacticsName.Zip(TacticEngine.TacticsCount, (n, c) => new TacticVM() { Name = n, Count = c }).ToList();
    //public List<TacticVM> Tactics => Enumerable.Range(1, TacticsCount.Count).Zip(TacticEngine.TacticsCount, (n, c) => new TacticVM() { Number = n, Name = TacticsName[n - 1], Count = c }).ToList();
    public List<TacticVM> Tactics => Enumerable.Range(1, TacticsCount.Count).Zip(TacticEngine.TacticsCount, (n, c) => new TacticVM() { Number = n, Name = TacticsName[n - 1], Count = c, Selected = n == TacticEngine.LastTacticNumber }).ToList();
    public List<string> TacticsName => TacticEngine.TacticsName;
    public List<int> TacticsCount => TacticEngine.TacticsCount;
    public List<bool> TacticsIsCurrent => Enumerable.Range(1, TacticEngine.NumberOfTactics).Select(x => x == TacticEngine.LastTacticNumber).ToList();

    public int TacticCount => TacticEngine.LastTacticNumber;
    public int TacticCountIndex => TacticEngine.LastTacticNumber == 0 ? 19 : TacticEngine.LastTacticNumber - 1;

    private TacticEngine TacticEngine;
    private ValidateEngine ValidateEngine;
    private RateDifficultyEngine RateDifficultyEngine;

    [ObservableProperty]
    private GameBoardVM newGameBoard;

    [ObservableProperty]
    private ZoomFieldVM zoomField;

    [ObservableProperty]
    private bool showEnterNewGameBoard;

    //[ObservableProperty]
    //private bool showTacticDescription;
    public string CurrentTacticName => TacticEngine.CurrentTacticName;
    //[ObservableProperty]
    //private string currentTacticDescription;
    //[ObservableProperty]
    //private string currentTacticImagePath;

    public MainVM()
    {
        NewGameBoard = new(this);
        ZoomField = new();

        GameBoardVM = new(this);
        ValidateEngine = new();
        TacticEngine = new(ValidateEngine);
        RateDifficultyEngine = new();

        int[] data = [4, 0, 6, 0, 2, 0, 1, 0, 5, 0, 0, 7, 3, 0, 6, 9, 0, 0, 0, 0, 0, 1, 0, 8, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 8, 0, 9, 0, 5, 3, 1, 0, 4, 0, 6, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 4, 0, 2, 0, 0, 0, 0, 0, 4, 6, 0, 3, 8, 0, 0, 8, 0, 3, 0, 7, 0, 6, 0, 4];
        for (int i = 0; i < 9; i++) for (int j = 0; j < 9; j++) if (data[i * 9 + j] != 0) GameBoardVM.GameBoard.Fields.Get(j, i).SetSolved(data[i * 9 + j]);

        //MigrateSaveFiles();
        IsActive = true;
    }

    private void MigrateSaveFiles()
    {
        foreach (string path in Directory.GetFiles("C:\\git\\Sudoku.Teacher\\src\\Sudoku.Teacher\\Data"))
            MigrateSaveFile(path);
    }

    private void MigrateSaveFile(string path)
    {
        LoadStream(File.OpenRead(path));
        SaveStream(File.OpenWrite(path + ".json"));
    }

    //private GameBoard gb;
    private void NPC_GameBoard()
    {
        OnPropertyChanged(nameof(GameBoardVM));
        //GameBoardVM gb = GameBoardVM;
        //GameBoardVM = null;
        //GameBoardVM = gb;
        //OnPropertyChanged(nameof(GameBoardVM));

        //if (GameBoardVM.GameBoard != null) GameBoardVM.GameBoard = null;
        //else GameBoardVM.GameBoard = 

        //GameBoardVM.Fields.ForEach(f => f.Final = "3");
        //GameBoardVM.Fields.ForEach(f => f.NPC());
        //GameBoardVM = new GameBoardVM(this);
        //GameBoardVM.GameBoard.Fields[new Random().Next(0, 81)].SetSolved(2);
        OnPropertyChanged(nameof(Tactics));
    }

    public bool CanApplyTactic => TacticEngine.HasApplicableTactic;

    public bool ApplyTactic()
    {
        if (TacticEngine.HasApplicableTactic)
        {
            var success = TacticEngine.ApplyTactic(GameBoardVM.GameBoard);
            NPC_GameBoard();

            ConsoleTexts.Insert(0, new("----------------------------------"));
            if (!string.IsNullOrWhiteSpace(TacticEngine.LastTacticDescription)) ConsoleTexts.Insert(0, new(TacticEngine.LastTacticDescription));
            ConsoleTexts.Insert(0, new("Tactic " + TacticEngine.CurrentTacticName + " was " + (TacticEngine.DidLastTacticColor ? "colored" : "applied")));
            ConsoleIndex = 0;

            return success;

            //string description = "";

            ////print information to the consol.
            //if (oneColor == 1)
            //{
            //    Consol.pp(
            //            "The candidates " + oneList.toString() + " is the solution to the field ("
            //            + (xpos + 1) + "," + ((char)(ypos + 65)) + ").");
            //}
            //if (oneColor == 2)
            //{
            //    Consol.pp(
            //            "The candidates " + oneList.toString() + " can be removed from field ("
            //            + (xpos + 1) + "," + ((char)(ypos + 65)) + ").");
            //}
            //if (oneColor == 3)
            //{
            //    Consol.pp(
            //            "The candidates " + oneList.toString() + " from field (" + (xpos + 1)
            //            + "," + ((char)(ypos + 65)) + ") helps in tactic.");
            //}
        }

        return false;
    }

    public bool CanRevertTactic => true; // TacticEngine.HasLastGameBoard();

    public bool RevertTactic()
    {
        GameBoard gameBoard = TacticEngine.LastGameBoard();
        if (gameBoard != null)
        {
            GameBoardVM.GameBoard = gameBoard;
            NPC_GameBoard();

            ConsoleTexts.Add(new("Tactic " + TacticEngine.CurrentTacticName + " was " + (TacticEngine.DidLastTacticColor ? "uncolored" : "reverted")));
        }
        return gameBoard != null;
    }

    public void Reset()
    {
        GameBoardVM = new GameBoardVM(this);
        ValidateEngine = new ValidateEngine();
        TacticEngine = new TacticEngine(ValidateEngine);
        RateDifficultyEngine = new RateDifficultyEngine();
        NPC_GameBoard();

        ConsoleTexts.Add(new("The Sudoku was reset"));
    }

    public bool Solve()
    {
        while (TacticEngine.HasApplicableTactic) TacticEngine.ApplyTactic(GameBoardVM.GameBoard);
        var success = ValidateEngine.ValidateFinishedGameBoard(GameBoardVM.GameBoard);
        NPC_GameBoard();

        if (success)
            ConsoleTexts.Add(new("The Sudoku was solved"));

        return success;
    }

    public void New() => ShowEnterNewGameBoard = true;

    public async Task Load()
    {
        var picker = new FileOpenPicker() { SuggestedStartLocation = PickerLocationId.DocumentsLibrary, FileTypeFilter = { ".sud" } };
        //InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(App.Window));

        var file = await picker.PickSingleFileAsync(); // TODO: Debug

        if (file != null)
        {
            await using Stream stream = await file.OpenStreamForReadAsync();
            LoadStream(stream);
        }
    }

    public void LoadStream(Stream stream)
    {
        Reset();

        var fields = JsonSerializer.Deserialize<List<Field>>(stream);
        fields.ForEach(f => GameBoardVM.GameBoard.Field(f.X, f.Y).Overwrite(f));

        //NPC("GameBoard");
        NPC_GameBoard();

        ConsoleTexts.Add(new("Sudoku file was opened"));
    }

    public async Task Save()
    {
        FileSavePicker picker = new() { SuggestedStartLocation = PickerLocationId.DocumentsLibrary };
        picker.FileTypeChoices.Add("Sudoku fil", [".json"]);
        //InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(App.Window));
        StorageFile file = await picker.PickSaveFileAsync();

        if (file != null)
        {
            await using Stream stream = await file.OpenStreamForWriteAsync();
            SaveStream(stream);
        }
    }

    public void SaveStream(Stream stream)
    {
        JsonSerializer.Serialize(stream, GameBoardVM.GameBoard.Fields, new JsonSerializerOptions { WriteIndented = true });

        ConsoleTexts.Add(new("Sudokuen blev gemt"));
    }

    public void ClearConsole() => ConsoleTexts.Clear();

    public void Receive(ShowTacticDescription message)
    {
        TacticDescriptionVM.Open(message.Value, TacticEngine.TacticName(message.Value));
    }

    //public void ShowTacticDescription(object sender)
    //{
    //    //int tacticNumber = int.Parse(((RotatedTextUC)sender).Name);

    //    //TacticDescriptionVM.Open(tacticNumber, TacticEngine.TacticName(tacticNumber));
    //}

    //public void CloseTacticDescription() => ShowTacticDescription = false;

    public void SaveNew()
    {
        foreach (Field f in NewGameBoard.GameBoard.Fields.Where(x => x.Final != 0)) f.SetSolved(f.Final);
        GameBoardVM = NewGameBoard;
        NPC_GameBoard();
        NewGameBoard = new GameBoardVM(this);
        ShowEnterNewGameBoard = false;
    }

    public void CloseNew() => ShowEnterNewGameBoard = false;

    public void ApplyChange(FieldVM _field)
    {
        //NPC_GameBoard();
        NPC_Field(_field);
        // TODO: Implement validate.
    }

    public void NPC_Field(FieldVM _field)
    {
        //_field.OnPropertyChanged("Final");
        //_field.OnPropertyChanged("Solved");
    }

    private void ApplyChange(GameBoard gameBoard, Field field)
    {
        Field changeField = gameBoard.Field(field.X, field.Y);

        if (field.Solved) changeField.SetSolved(field.Final);
        else
        {
            //changeField.Solved = false;
            changeField.Final = 0;
            //for (int i = 1; i <= 9; i++) changeField.SetCandidateValue(i, field.HasCandidate(i));
            changeField.KeepCandidates(field.Candidates);
        }
    }

    private bool ValidateChange(GameBoard gameBoard, Field changedField)
    {
        GameBoard copyGameBoard = gameBoard.Copy;
        ApplyChange(copyGameBoard, changedField);

        return ValidateEngine.ValidateGameBoardWithChange(copyGameBoard);
    }

    public int DifficultyRating()
    {
        GameBoard copyGameBoard = GameBoardVM.GameBoard.Copy;
        ValidateEngine validateEngine = new();
        TacticEngine tacticEngine = new(validateEngine);
        while (tacticEngine.HasApplicableTactic) tacticEngine.ApplyTactic(copyGameBoard);
        return RateDifficultyEngine.DifficultyRating(tacticEngine.TacticsCount);
    }

    public List<int> TacticsDifficulty() => RateDifficultyEngine.TacticsDifficulty;

    public List<int> SolvedTacticsCount()
    {
        GameBoard gameBoard = GameBoardVM.GameBoard.Copy;
        ValidateEngine validateEngine = new();
        TacticEngine tacticEngine = new(validateEngine);
        while (tacticEngine.HasApplicableTactic) tacticEngine.ApplyTactic(gameBoard);
        return tacticEngine.TacticsCount;
    }

    //public string CurrentTacticName()
    //{
    //    return TacticEngine.CurrentTacticName;
    //}

    public string TacticName(int number) => TacticEngine.TacticName(number);

    public bool IsGameBoardFinished() => ValidateEngine.ValidateFinishedGameBoard(GameBoardVM.GameBoard);

    public bool RequestChange(Field field)
    {
        if (ValidateChange(GameBoardVM.GameBoard, field))
        {
            ApplyChange(GameBoardVM.GameBoard, field);
            return true;
        }
        return false;
    }

    public Field Field(int x, int y) => GameBoardVM.GameBoard.Field(x, y);

    public bool ValidateSudoku() => ValidateEngine.ValidateGameBoard(GameBoardVM.GameBoard);
}