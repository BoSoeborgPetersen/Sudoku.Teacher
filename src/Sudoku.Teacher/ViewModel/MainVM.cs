using CommunityToolkit.Mvvm.Input;
using Sudoku.Teacher.Model.Helpers;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Windows.Input;
using Windows.Storage;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace Sudoku.Teacher.ViewModel;

public class MainVM : ObservableObject
{
    private const string DataFolderName = "SudokuXXX";

    public GameBoardVM GameBoardVM { get; private set; }
    public ObservableCollection<string> ConsoleTexts { get; private set; }
    public int ConsoleIndex { get; set; }

    public List<int> TacticsCount { get { return TacticEngine.TacticsCount; } }
    public List<bool> TacticsIsCurrent { get { return Enumerable.Range(1, TacticEngine.NumberOfTactics).Select(x => x == TacticEngine.LastTacticNumber).ToList(); } }
    public List<string> TacticsName { get { return TacticEngine.TacticsName; } }

    private TacticEngine TacticEngine;
    private ValidateEngine ValidateEngine;
    private RateDifficultyEngine RateDifficultyEngine;

    public GameBoardVM NewGameBoard { get; private set; }
    public bool ShowEnterNewGameBoard { get; private set; }

    public bool ShowTacticDescription { get; private set; }
    public string CurrentTacticName => TacticEngine.CurrentTacticName;
    public string CurrentTacticDescription { get; private set; }
    public string CurrentTacticImagePath { get; private set; }

    public bool ShowCurrentField { get; private set; }
    public FieldVM CurrentField { get; private set; }
    public int CurrentFieldX { get; private set; }
    public int CurrentFieldY { get; private set; }
    public int CurrentFieldWidth { get; private set; }
    public int CurrentFieldHeight { get; private set; }

    public ICommand ApplyTacticCommand { get; private set; }
    public ICommand RevertTacticCommand { get; private set; }
    public ICommand RebootCommand { get; private set; }
    public ICommand SolveCommand { get; private set; }
    public ICommand NewCommand { get; private set; }
    public ICommand LoadCommand { get; private set; }
    public ICommand SaveCommand { get; private set; }
    public ICommand ClearConsoleCommand { get; private set; }
    public ICommand CloseTacticDescriptionCommand { get; private set; }
    public ICommand SaveNewGameBoardCommand { get; private set; }
    public ICommand CloseNewGameBoardCommand { get; private set; }

    public MainVM()
    {
        NewGameBoard = new GameBoardVM(this);

        GameBoardVM = new GameBoardVM(this);
        ConsoleTexts = new ObservableCollection<string>();
        ValidateEngine = new ValidateEngine();
        TacticEngine = new TacticEngine(ValidateEngine);
        RateDifficultyEngine = new RateDifficultyEngine();

        int[] data = { 4, 0, 6, 0, 2, 0, 1, 0, 5, 0, 0, 7, 3, 0, 6, 9, 0, 0, 0, 0, 0, 1, 0, 8, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 8, 0, 9, 0, 5, 3, 1, 0, 4, 0, 6, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 4, 0, 2, 0, 0, 0, 0, 0, 4, 6, 0, 3, 8, 0, 0, 8, 0, 3, 0, 7, 0, 6, 0, 4 };
        for (int i = 0; i < 9; i++) for (int j = 0; j < 9; j++) if (data[i * 9 + j] != 0) GameBoardVM.GameBoard.Fields.Get(j, i).SetSolved(data[i * 9 + j]);

        ApplyTacticCommand = new RelayCommand(() => ApplyTactic(), CanApplyTactic);
        RevertTacticCommand = new RelayCommand(() => RevertTactic(), CanRevertTactic);
        RebootCommand = new RelayCommand(Reboot);
        SolveCommand = new RelayCommand(() => Solve());
        NewCommand = new RelayCommand(New);
        LoadCommand = new RelayCommand(LoadUI);
        SaveCommand = new RelayCommand(SaveUI);
        ClearConsoleCommand = new RelayCommand(ClearConsole);
        CloseTacticDescriptionCommand = new RelayCommand(CloseTacticDescription);
        SaveNewGameBoardCommand = new RelayCommand(SaveNewGameBoard);
        CloseNewGameBoardCommand = new RelayCommand(CloseNewGameBoard);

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
        //NPC("GameBoard");
        OnPropertyChanged(nameof(GameBoardVM));
        //RaisePropertyChanged(() => GameBoard);
        GameBoardVM = gb;
        //NPC("GameBoard");
        OnPropertyChanged(nameof(GameBoardVM));
        //RaisePropertyChanged(() => GameBoard);

        //NPC("GameBoard");
        //NPC("TacticsCount");
        OnPropertyChanged(nameof(TacticsCount));
        //NPC("TacticsIsCurrent");
        OnPropertyChanged(nameof(TacticsIsCurrent));

        // Not working.
        //NPC("RevertTacticCommand");
        OnPropertyChanged(nameof(RevertTacticCommand));
        //NPC("CanRevertTactic");
        OnPropertyChanged(nameof(CanRevertTactic));
        //NPC("RevertTactic");
        OnPropertyChanged(nameof(RevertTactic));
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
            //NPC("ConsoleIndex");
            OnPropertyChanged(nameof(ConsoleIndex));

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

    public void New()
    {
        ShowEnterNewGameBoard = true;
        //NPC("ShowEnterNewGameBoard");
        OnPropertyChanged(nameof(ShowEnterNewGameBoard));
    }

    public async void LoadUI()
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

    public async void SaveUI()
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

    public void ClearConsole()
    {
        ConsoleTexts.Clear();
    }

    public async void PointerReleasedTacticCommand(object sender)
    {
        int tacticNumber = int.Parse(((RotatedTextUC)sender).Name);
        //CurrentTacticName = "Beskrivelse af taktik " + tacticNumber;
        //NPC("CurrentTacticName");
        StorageFolder folder = Windows.ApplicationModel.Package.Current.InstalledLocation;
        StorageFile file = await folder.GetFileAsync(@"Media\Tactic" + tacticNumber + ".txt");
        string text = await FileIO.ReadTextAsync(file);
        CurrentTacticDescription = text;
        //NPC("CurrentTacticDescription");
        OnPropertyChanged(nameof(CurrentTacticDescription));
        CurrentTacticImagePath = "/Media/tactic" + tacticNumber + ".png";
        //NPC("CurrentTacticImagePath");
        OnPropertyChanged(nameof(CurrentTacticImagePath));
        ShowTacticDescription = true;
        //NPC("ShowTacticDescription");
        OnPropertyChanged(nameof(ShowTacticDescription));
    }

    public void CloseTacticDescription()
    {
        ShowTacticDescription = false;
        //NPC("ShowTacticDescription");
        OnPropertyChanged(nameof(ShowTacticDescription));
    }

    public void SaveNewGameBoard()
    {
        foreach (Field f in NewGameBoard.GameBoard.Fields.Where(x => x.Final != 0)) f.SetSolved(f.Final);
        GameBoardVM = NewGameBoard;
        NPC_GameBoard();
        NewGameBoard = new GameBoardVM(this);
        //NPC("NewGameBoard");
        OnPropertyChanged(nameof(NewGameBoard));
        ShowEnterNewGameBoard = false;
        //NPC("ShowEnterNewGameBoard");
        OnPropertyChanged(nameof(ShowEnterNewGameBoard));
    }

    public void CloseNewGameBoard()
    {
        ShowEnterNewGameBoard = false;
        //NPC("ShowEnterNewGameBoard");
        OnPropertyChanged(nameof(ShowEnterNewGameBoard));
    }

    public void FieldSelected(FieldVM _field, int _x, int _y, int _width, int _height)
    {
        if (CurrentField == null)
        {
            ShowCurrentField = true;
            //NPC("ShowCurrentField");
            OnPropertyChanged(nameof(ShowCurrentField));
            CurrentField = _field;
            //NPC("CurrentField");
            OnPropertyChanged(nameof(CurrentField));
            CurrentFieldX = _x - _width + (_field.X == 0 ? _width : 0) - (_field.X == 8 ? _width : 0);
            //NPC("CurrentFieldX");
            OnPropertyChanged(nameof(CurrentFieldX));
            CurrentFieldY = _y - _height + (_field.Y == 0 ? _height : 0) - (_field.Y == 8 ? _height : 0);
            //NPC("CurrentFieldY");
            OnPropertyChanged(nameof(CurrentFieldY));
            CurrentFieldWidth = _width * 3;
            //NPC("CurrentFieldWidth");
            OnPropertyChanged(nameof(CurrentFieldWidth));
            CurrentFieldHeight = _height * 3;
            //NPC(nameof(CurrentFieldHeight));
            OnPropertyChanged(nameof(CurrentFieldHeight));
        }
        else FieldDeselected();
    }

    public void FieldDeselected()
    {
        ShowCurrentField = false;
        //NPC("ShowCurrentField");
        OnPropertyChanged(nameof(ShowCurrentField));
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

    public List<int> TacticsDifficulty()
    {
        return RateDifficultyEngine.TacticsDifficulty;
    }

    public List<int> SolvedTacticsCount()
    {
        GameBoard gameBoard = GameBoardVM.GameBoard.Copy;
        ValidateEngine validateEngine = new();
        TacticEngine tacticEngine = new(validateEngine);
        while (tacticEngine.HasApplicableTactic) tacticEngine.ApplyTactic(gameBoard);
        return tacticEngine.TacticsCount;
    }

    public int TacticCount()
    {
        return TacticEngine.LastTacticNumber;
    }

    //public string CurrentTacticName()
    //{
    //    return TacticEngine.CurrentTacticName;
    //}

    public string TacticName(int number)
    {
        return TacticEngine.TacticName(number);
    }

    public bool IsGameBoardFinished()
    {
        return ValidateEngine.ValidateFinishedGameBoard(GameBoardVM.GameBoard);
    }

    public bool RequestChange(Field field)
    {
        if (ValidateChange(GameBoardVM.GameBoard, field))
        {
            ApplyChange(GameBoardVM.GameBoard, field);
            return true;
        }
        return false;
    }

    public Field Field(int x, int y)
    {
        return GameBoardVM.GameBoard.Field(x, y);
    }

    public bool ValidateSudoku()
    {
        //return ValidateEngine.ValidateGameBoardWithChange(GameBoard);
        return ValidateEngine.ValidateGameBoard(GameBoardVM.GameBoard);
    }
}