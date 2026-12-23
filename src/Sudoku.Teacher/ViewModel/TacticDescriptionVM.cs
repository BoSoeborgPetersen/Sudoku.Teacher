using Microsoft.UI.Xaml.Media.Imaging;

namespace Sudoku.Teacher.ViewModel;

public partial class TacticDescriptionVM : ObservableObject
{
    [ObservableProperty]
    private bool show;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Image))]
    private int tacticNumber;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Name))]
    private string tacticName;
    [ObservableProperty]
    private string description;

    public string Name => $"Beskrivelse af taktik {TacticName}";
    public ImageSource Image => TacticNumber == 0 ? null : new BitmapImage(new Uri($"ms-appx:///Media/Tactic{TacticNumber}.png"));

    public void Open(int tacticNumber, string tacticName)
    {
        TacticNumber = tacticNumber;
        TacticName = tacticName;
        Description = ReadDescription(tacticNumber);
        Show = true;
    }

    // The base directory is used, because it works both when the application is packaged and unpackaged.
    public static string ReadDescription(int tacticNumber)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Media", $"Tactic{tacticNumber}.txt");
        return File.Exists(path) ? File.ReadAllText(path) : "";
    }

    public void Close() => Show = false;
}
