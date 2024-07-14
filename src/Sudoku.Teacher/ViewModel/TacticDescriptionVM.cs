namespace Sudoku.Teacher.ViewModel;

public partial class TacticDescriptionVM : ObservableObject
{
    [ObservableProperty]
    private bool show;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ImagePath))]
    private int tacticNumber;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Name))]
    private string tacticName;
    public string Name => $"Beskrivelse af taktik {TacticName}";
    [ObservableProperty]
    private string description;
    public string ImagePath => $"/Media/tactic{TacticNumber}.png";

    public async void Open(int tacticNumber, string tacticName)
    {
        TacticNumber = tacticNumber;
        TacticName = tacticName;
        StorageFolder folder = Windows.ApplicationModel.Package.Current.InstalledLocation;
        StorageFile file = await folder.GetFileAsync(@"Media\Tactic" + tacticNumber + ".txt");
        Description = await FileIO.ReadTextAsync(file);
        Show = true;
    }

    public void Close() => Show = false;
}
