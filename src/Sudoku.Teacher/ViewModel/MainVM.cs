using CommunityToolkit.Mvvm.Input;
using Sudoku.Teacher.Model.Helpers;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Windows.Storage;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace Sudoku.Teacher.ViewModel;

public partial class MainVM : ObservableObject
{
    private const string DataFolderName = "SudokuXXX";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TacticsCount))]
    [NotifyPropertyChangedFor(nameof(TacticsIsCurrent))]
    //[NotifyCanExecuteChangedFor(nameof(RevertTacticCommand))]
    private GameBoardVM gameBoardVM;
    public ObservableCollection<string> ConsoleTexts { get; private set; }
    [ObservableProperty]
    private int consoleIndex;
    
    public List<int> TacticsCount => TacticEngine.TacticsCount;
    public List<bool> TacticsIsCurrent => Enumerable.Range(1, TacticEngine.NumberOfTactics).Select(x => x == TacticEngine.LastTacticNumber).ToList();
    public List<string> TacticsName { get { return TacticEngine.TacticsName; } }

    private TacticEngine TacticEngine;
    private ValidateEngine ValidateEngine;
    private RateDifficultyEngine RateDifficultyEngine;

    [ObservableProperty]
    private GameBoardVM newGameBoard;

    [ObservableProperty]
    private bool showEnterNewGameBoard;

    [ObservableProperty]
    private bool showTacticDescription;
    public string CurrentTacticName => TacticEngine.CurrentTacticName;
    [ObservableProperty]
    private string currentTacticDescription;
    [ObservableProperty]
    private string currentTacticImagePath;

    [ObservableProperty]
    private bool showCurrentField;
    [ObservableProperty]
    private FieldVM currentField;
    [ObservableProperty]
    private int currentFieldX;
    [ObservableProperty]
    private int currentFieldY;
    [ObservableProperty]
    private int currentFieldWidth;
    [ObservableProperty]
    private int currentFieldHeight;

    public ICommand ApplyTacticCommand { get; private set; }
    public IRelayCommand RevertTacticCommand { get; private set; }
    public ICommand SolveCommand { get; private set; }

    public MainVM()
    {
        NewGameBoard = new(this);

        GameBoardVM = new(this);
        ConsoleTexts = [];
        ValidateEngine = new();
        TacticEngine = new(ValidateEngine);
        RateDifficultyEngine = new();

        int[] data = [ 4, 0, 6, 0, 2, 0, 1, 0, 5, 0, 0, 7, 3, 0, 6, 9, 0, 0, 0, 0, 0, 1, 0, 8, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 8, 0, 9, 0, 5, 3, 1, 0, 4, 0, 6, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 4, 0, 2, 0, 0, 0, 0, 0, 4, 6, 0, 3, 8, 0, 0, 8, 0, 3, 0, 7, 0, 6, 0, 4];
        for (int i = 0; i < 9; i++) for (int j = 0; j < 9; j++) if (data[i * 9 + j] != 0) GameBoardVM.GameBoard.Fields.Get(j, i).SetSolved(data[i * 9 + j]);

        ApplyTacticCommand = new RelayCommand(() => ApplyTactic(), CanApplyTactic);
        RevertTacticCommand = new RelayCommand(() => RevertTactic(), CanRevertTactic);
        SolveCommand = new RelayCommand(() => Solve());

		 //MigrateSaveFiles();
    }

	private void MigrateSaveFiles()
	{
        foreach (string path in Directory.GetFiles("C:\\git\\Sudoku.Teacher\\src\\Sudoku.Teacher\\Data"))
            MigrateSaveFile(path);
	}

	private void MigrateSaveFile(string path)
	{
        Load(File.OpenRead(path));
        Save(File.OpenWrite(path + ".json"));
    }

    private void NPC_GameBoard()
    {
        GameBoardVM gb = GameBoardVM;
        GameBoardVM = null;
        GameBoardVM = gb;
    }

    public bool CanApplyTactic()
    {
        return TacticEngine.HasApplicableTactic;
    }

    public bool ApplyTactic()
    {
        if (TacticEngine.HasApplicableTactic)
        {
            var success = TacticEngine.ApplyTactic(GameBoardVM.GameBoard);
            NPC_GameBoard();

            ConsoleTexts.Insert(0, "----------------------------------");
            if (TacticEngine.LastTacticDescription != "") ConsoleTexts.Insert(0, TacticEngine.LastTacticDescription);
            string s = "Taktikken " + TacticEngine.CurrentTacticName + " blev " + (TacticEngine.DidLastTacticColor ? "farvet" : "brugt");
            ConsoleTexts.Insert(0, s);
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

    public bool CanRevertTactic()
    {
        return true;
        //return TacticEngine.HasLastGameBoard();
    }

    public bool RevertTactic()
    {
        GameBoard gameBoard = TacticEngine.LastGameBoard();
        if (gameBoard != null)
        {
            GameBoardVM.GameBoard = gameBoard;
            NPC_GameBoard();

            ConsoleTexts.Add("Taktikken " + TacticEngine.CurrentTacticName + " blev " + (TacticEngine.DidLastTacticColor ? "unfarvet" : "fjernet"));
        }
        return (gameBoard != null);
    }

    [RelayCommand]
    public void Reboot()
    {
        GameBoardVM = new GameBoardVM(this);
        ValidateEngine = new ValidateEngine();
        TacticEngine = new TacticEngine(ValidateEngine);
        RateDifficultyEngine = new RateDifficultyEngine();
        NPC_GameBoard();

        ConsoleTexts.Add("Sudokuen blev nulstillet");
    }

    public bool Solve()
    {
        while (TacticEngine.HasApplicableTactic) TacticEngine.ApplyTactic(GameBoardVM.GameBoard);
        var success = ValidateEngine.ValidateFinishedGameBoard(GameBoardVM.GameBoard);
        NPC_GameBoard();
        
        if (success)
            ConsoleTexts.Add("Sudokuen blev løst");

        return success;
    }

    [RelayCommand]
    public void New() => ShowEnterNewGameBoard = true;

    [RelayCommand]
    public async Task Load()
    {
        var picker = new FileOpenPicker() { SuggestedStartLocation = PickerLocationId.DocumentsLibrary, FileTypeFilter = { ".sud" } };
        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(App.Window));

        var file = await picker.PickSingleFileAsync();

        if (file != null)
        {
            using Stream stream = await file.OpenStreamForReadAsync();
            Load(stream);
        }
    }

    public void Load(Stream stream)
    {
        Reboot();

        var fields = JsonSerializer.Deserialize(stream, typeof(List<Field>));

        foreach (Field f in ((List<Field>)fields)) GameBoardVM.GameBoard.Field(f.X, f.Y).Overwrite(f);

        //NPC("GameBoard");
        NPC_GameBoard();

        ConsoleTexts.Add("Sudoku blev åbnet");
    }

    [RelayCommand]
    public async Task Save()
    {
        FileSavePicker picker = new() { SuggestedStartLocation = PickerLocationId.DocumentsLibrary };
        picker.FileTypeChoices.Add("Sudoku fil", new List<string> { ".json" });
        InitializeWithWindow.Initialize(picker, WindowNative.GetWindowHandle(App.Window));
        StorageFile file = await picker.PickSaveFileAsync();

        if (file != null)
        {
            using Stream stream = await file.OpenStreamForWriteAsync();
            Save(stream);
        }
    }

    public void Save(Stream stream)
    {
        JsonSerializer.Serialize(stream, GameBoardVM.GameBoard.Fields, new JsonSerializerOptions { WriteIndented = true });

        ConsoleTexts.Add("Sudokuen blev gemt");
    }

    [RelayCommand]
    public void ClearConsole() => ConsoleTexts.Clear();

    public async void PointerReleasedTacticCommand(object sender)
    {
        int tacticNumber = int.Parse(((RotatedTextUC)sender).Name);
        //CurrentTacticName = "Beskrivelse af taktik " + tacticNumber;
        //NPC("CurrentTacticName");
        StorageFolder folder = Windows.ApplicationModel.Package.Current.InstalledLocation;
        StorageFile file = await folder.GetFileAsync(@"Media\Tactic" + tacticNumber + ".txt");
        string text = await FileIO.ReadTextAsync(file);
        CurrentTacticDescription = text;
        CurrentTacticImagePath = "/Media/tactic" + tacticNumber + ".png";
        ShowTacticDescription = true;
    }

    [RelayCommand]
    public void CloseTacticDescription()
    {
        ShowTacticDescription = false;
    }

    [RelayCommand]
    public void SaveNewGameBoard()
    {
        foreach (Field f in NewGameBoard.GameBoard.Fields.Where(x => x.Final != 0)) f.SetSolved(f.Final);
        GameBoardVM = NewGameBoard;
        NPC_GameBoard();
        NewGameBoard = new GameBoardVM(this);
        ShowEnterNewGameBoard = false;
    }

    [RelayCommand]
    public void CloseNewGameBoard() => ShowEnterNewGameBoard = false;

    public void FieldSelected(FieldVM _field, int _x, int _y, int _width, int _height)
    {
        if (CurrentField == null)
        {
            ShowCurrentField = true;
            CurrentField = _field;
            CurrentFieldX = _x - _width + (_field.X == 0 ? _width : 0) - (_field.X == 8 ? _width : 0);
            CurrentFieldY = _y - _height + (_field.Y == 0 ? _height : 0) - (_field.Y == 8 ? _height : 0);
            CurrentFieldWidth = _width * 3;
            CurrentFieldHeight = _height * 3;
        }
        else FieldDeselected();
    }

    public void FieldDeselected()
    {
        ShowCurrentField = false;
        CurrentField = null;
    }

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

    public int TacticCount() => TacticEngine.LastTacticNumber;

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