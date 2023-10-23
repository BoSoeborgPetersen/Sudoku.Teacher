using CommunityToolkit.Mvvm.Input;
using Sudoku.Teacher.Engine;
using Sudoku.Teacher.Model;
using Sudoku.Teacher.View;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Serialization;
using Windows.Storage;
using Windows.Storage.Pickers;

/// <summary>
/// The MainVM is the nerve centre of the application, which connects the view with the functionality of the engines, and expands the functionality.
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.ViewModel
{
    public class MainViewModel : BaseViewModel
    {
        private const string DataFolderName = "SudokuXXX";

        public GameBoard GameBoard { get; private set; }
        public ReversedObservableCollection<string> ConsoleTexts { get; private set; }
        public int ConsoleIndex { get; set; }

        public List<int> TacticsCount { get { return TacticEngine.TacticsCount; } }
        public List<bool> TacticsIsCurrent { get { return Enumerable.Range(1, TacticEngine.NumberOfTactics).Select(x => x == TacticEngine.LastTacticNumber).ToList(); } }
        public List<string> TacticsName { get { return TacticEngine.TacticsName; } }

        private TacticEngine TacticEngine;
        private ValidateEngine ValidateEngine;
        private RateDifficultyEngine RateDifficultyEngine;

        public GameBoard NewGameBoard { get; private set; }
        public bool ShowEnterNewGameBoard { get; private set; }

        public bool ShowTacticDescription { get; private set; }
        public string CurrentTacticName { get; private set; }
        public string CurrentTacticDescription { get; private set; }
        public string CurrentTacticImagePath { get; private set; }

        public bool ShowCurrentField { get; private set; }
        public Field CurrentField { get; private set; }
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

        public MainViewModel()
        {
            NewGameBoard = new GameBoard();

            GameBoard = new GameBoard();
            ConsoleTexts = new ReversedObservableCollection<string>();
            ValidateEngine = new ValidateEngine();
            TacticEngine = new TacticEngine(ValidateEngine);
            RateDifficultyEngine = new RateDifficultyEngine();

            int[] data = { 4, 0, 6, 0, 2, 0, 1, 0, 5, 0, 0, 7, 3, 0, 6, 9, 0, 0, 0, 0, 0, 1, 0, 8, 0, 0, 0, 5, 0, 0, 0, 0, 0, 0, 0, 8, 0, 9, 0, 5, 3, 1, 0, 4, 0, 6, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 4, 0, 2, 0, 0, 0, 0, 0, 4, 6, 0, 3, 8, 0, 0, 8, 0, 3, 0, 7, 0, 6, 0, 4 };
            for(int i = 0; i < 9; i++) for(int j = 0; j < 9; j++) if(data[i * 9 + j] != 0) GameBoard.Field(j, i).SetSolved(data[i * 9 + j]);

            ApplyTacticCommand = new RelayCommand(ApplyTactic, CanApplyTactic);
            RevertTacticCommand = new RelayCommand(RevertTactic, CanRevertTactic);
            RebootCommand = new RelayCommand(Reboot);
            SolveCommand = new RelayCommand(Solve);
            NewCommand = new RelayCommand(New);
            LoadCommand = new RelayCommand(LoadUI);
            SaveCommand = new RelayCommand(SaveUI);
            ClearConsoleCommand = new RelayCommand(ClearConsole);
            CloseTacticDescriptionCommand = new RelayCommand(CloseTacticDescription);
            SaveNewGameBoardCommand = new RelayCommand(SaveNewGameBoard);
            CloseNewGameBoardCommand = new RelayCommand(CloseNewGameBoard);
        }

        private void NPC_GameBoard()
        {
            GameBoard gb = GameBoard;
            GameBoard = null;
            NPC("GameBoard");
            //RaisePropertyChanged(() => GameBoard);
            GameBoard = gb;
            NPC("GameBoard");
            //RaisePropertyChanged(() => GameBoard);

            //NPC("GameBoard");
            NPC("TacticsCount");
            NPC("TacticsIsCurrent");
            
            // Not working.
            NPC("RevertTacticCommand");
            NPC("CanRevertTactic");
            NPC("RevertTactic");
        }

        public bool CanApplyTactic()
        {
            return TacticEngine.HasApplicableTactic;
        }

        public void ApplyTactic()
        {
            if (TacticEngine.HasApplicableTactic)
            {
                TacticEngine.ApplyTactic(GameBoard);
                NPC_GameBoard();

                ConsoleTexts.AddLast("----------------------------------");
                if(TacticEngine.LastTacticDescription != "") ConsoleTexts.AddLast(TacticEngine.LastTacticDescription);
                string s = "Taktikken " + TacticEngine.CurrentTacticName + " blev " + (TacticEngine.DidLastTacticColor ? "farvet" : "brugt");
                ConsoleTexts.AddLast(s);
                ConsoleIndex = 0;
                NPC("ConsoleIndex");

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
        }

        public bool CanRevertTactic()
        {
            return true;
            //return TacticEngine.HasLastGameBoard();
        }

        public void RevertTactic()
        {
            GameBoard gameBoard = TacticEngine.LastGameBoard();
            if (gameBoard != null)
            {
                GameBoard = gameBoard;
                NPC_GameBoard();

                ConsoleTexts.Add("Taktikken " + TacticEngine.CurrentTacticName + " blev " + (TacticEngine.DidLastTacticColor ? "unfarvet" : "fjernet"));
            }
        }

        public void Reboot()
        {
            GameBoard = new GameBoard();
            ValidateEngine = new ValidateEngine();
            TacticEngine = new TacticEngine(ValidateEngine);
            RateDifficultyEngine = new RateDifficultyEngine();
            NPC_GameBoard();

            ConsoleTexts.Add("Sudokuen blev nulstillet");
        }

        public void Solve()
        {
            while (TacticEngine.HasApplicableTactic) TacticEngine.ApplyTactic(GameBoard);
            ValidateEngine.ValidateFinishedGameBoard(GameBoard);
            NPC_GameBoard();

            ConsoleTexts.Add("Sudokuen blev løst");
        }

        public void New()
        {
            ShowEnterNewGameBoard = true;
            NPC("ShowEnterNewGameBoard");
        }

        public async void LoadUI()
        {
            FileOpenPicker picker = new FileOpenPicker() { SuggestedStartLocation = PickerLocationId.DocumentsLibrary, FileTypeFilter = { ".sud" } };
            StorageFile file = await picker.PickSingleFileAsync();

            if(file != null) Load(file);
        }

        public void Load(StorageFile file)
        {
            Reboot();

            XmlSerializer xml = new XmlSerializer(typeof(List<Field>), new XmlRootAttribute("Sudoku"));
            GameBoard = new GameBoard();

            using (Stream stream = Task.Run(() => file.OpenStreamForReadAsync()).Result)
                foreach (Field f in ((List<Field>)xml.Deserialize(stream))) GameBoard.Field(f.X, f.Y).Overwrite(f);

            //NPC("GameBoard");
            NPC_GameBoard();

            ConsoleTexts.Add("Sudoku blev åbnet");
        }

        //public async void Save()
        //{
        //    IReadOnlyList<StorageFile> files = await Windows.Storage.KnownFolders.MusicLibrary.GetFilesAsync();

        //    XmlSerializer xml = new XmlSerializer(typeof(List<Field>), new XmlRootAttribute("Sudoku"));
        //    List<Field> fields;
        //    foreach (StorageFile file in files)
        //    {
        //        using (Stream stream = Task.Run(() => file.OpenStreamForReadAsync()).Result)
        //            fields = (List<Field>)xml.Deserialize(stream);
        //        StorageFile file2 = await Windows.Storage.KnownFolders.MusicLibrary.CreateFileAsync(file.Name + "x");
        //        using (Stream stream = Task.Run(() => file2.OpenStreamForWriteAsync()).Result)
        //            xml.Serialize(stream, fields);
        //    }
        //}

        public async void SaveUI()
        {
            FileSavePicker picker = new FileSavePicker() { SuggestedStartLocation = PickerLocationId.DocumentsLibrary };
            picker.FileTypeChoices.Add("Sudoku fil", new List<string> { ".sud" });
            StorageFile file = await picker.PickSaveFileAsync();

            if(file != null) Save(file);
        }

        public void Save(StorageFile file)
        {
            XmlSerializer xml = new XmlSerializer(typeof(List<Field>), new XmlRootAttribute("Sudoku"));

            using (Stream stream = Task.Run(() => file.OpenStreamForWriteAsync()).Result)
                xml.Serialize(stream, GameBoard.Fields);

            ConsoleTexts.Add("Sudokuen blev gemt");
        }

        public void ClearConsole()
        {
            ConsoleTexts.Clear();
        }

        public async void PointerReleasedTacticCommand(object sender)
        {
            int tacticNumber = int.Parse(((RotatedTextUC)sender).Name);
            CurrentTacticName = "Beskrivelse af taktik " + tacticNumber;
            NPC("CurrentTacticName");
            StorageFolder folder = Windows.ApplicationModel.Package.Current.InstalledLocation;
            StorageFile file = await folder.GetFileAsync(@"Media\Tactic" + tacticNumber + ".txt");
            string text = await Windows.Storage.FileIO.ReadTextAsync(file);
            CurrentTacticDescription = text;
            NPC("CurrentTacticDescription");
            CurrentTacticImagePath = "/Media/tactic" + tacticNumber + ".png";
            NPC("CurrentTacticImagePath");
            ShowTacticDescription = true;
            NPC("ShowTacticDescription");
        }

        public void CloseTacticDescription()
        {
            ShowTacticDescription = false;
            NPC("ShowTacticDescription");
        }

        public void SaveNewGameBoard()
        {
            foreach (Field f in NewGameBoard.Fields.Where(x => x.Final != 0)) f.SetSolved(f.Final);
            GameBoard = NewGameBoard;
            NPC_GameBoard();
            NewGameBoard = new GameBoard();
            NPC("NewGameBoard");
            ShowEnterNewGameBoard = false;
            NPC("ShowEnterNewGameBoard");
        }

        public void CloseNewGameBoard()
        {
            ShowEnterNewGameBoard = false;
            NPC("ShowEnterNewGameBoard");
        }

        public void FieldSelected(Field _field, int _x, int _y, int _width, int _height)
        {
            if (CurrentField == null)
            {
                ShowCurrentField = true;
                NPC("ShowCurrentField");
                CurrentField = _field;
                NPC("CurrentField");
                CurrentFieldX = _x - _width + (_field.X == 0 ? _width : 0) - (_field.X == 8 ? _width : 0);
                NPC("CurrentFieldX");
                CurrentFieldY = _y - _height + (_field.Y == 0 ? _height : 0) - (_field.Y == 8 ? _height : 0);
                NPC("CurrentFieldY");
                CurrentFieldWidth = _width * 3;
                NPC("CurrentFieldWidth");
                CurrentFieldHeight = _height * 3;
                NPC("CurrentFieldHeight");
            }
            else FieldDeselected();
        }

        public void FieldDeselected()
        {
            ShowCurrentField = false;
            NPC("ShowCurrentField");
            CurrentField = null;
        }

        public void ApplyChange(Field _field)
        {
            //NPC_GameBoard();
            NPC_Field(_field);
            // TODO: Implement validate.
        }

        public void NPC_Field(Field _field)
        {
            _field.NPC("Final");
            _field.NPC("Solved");
        }





        private void ApplyChange(GameBoard gameBoard, Field field)
        {
            Field changeField = gameBoard.Field(field.X, field.Y);

            if (field.Solved) changeField.SetSolved(field.Final);
            else {
                changeField.Solved = false;
                changeField.Final = 0;
                for (int i = 1; i <= 9; i++) changeField.SetCandidateValue(i, field.HasCandidate(i));
            }
        }

        //private bool ValidateChange(GameBoard gameBoard, Field changedField)
        //{
        //    GameBoard copyGameBoard = gameBoard.Copy;
        //    ApplyChange(copyGameBoard, changedField);

        //    return ValidateEngine.ValidateGameBoardWithChange(copyGameBoard);
        //}

        public int DifficultyRating()
        {
            GameBoard copyGameBoard = GameBoard.Copy;
            ValidateEngine validateEngine = new ValidateEngine();
            TacticEngine tacticEngine = new TacticEngine(validateEngine);
            while (tacticEngine.HasApplicableTactic) tacticEngine.ApplyTactic(copyGameBoard);
            return RateDifficultyEngine.DifficultyRating(tacticEngine.TacticsCount);
        }

        public List<int> TacticsDifficulty()
        {
            return RateDifficultyEngine.TacticsDifficulty;
        }

        public List<int> SolvedTacticsCount()
        {
            GameBoard gameBoard = GameBoard.Copy;
            ValidateEngine validateEngine = new ValidateEngine();
            TacticEngine tacticEngine = new TacticEngine(validateEngine);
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
            return ValidateEngine.ValidateFinishedGameBoard(GameBoard);
        }

        //public bool RequestChange(Field field)
        //{
        //    if (ValidateChange(GameBoard, field)) {
        //        ApplyChange(GameBoard, field);
        //        return true;
        //    }
        //    return false;
        //}

        public Field Field(int x, int y)
        {
            return GameBoard.Field(x, y);
        }

        public bool ValidateSudoku()
        {
            //return ValidateEngine.ValidateGameBoardWithChange(GameBoard);
            return ValidateEngine.ValidateGameBoard(GameBoard);
        }
    }
}