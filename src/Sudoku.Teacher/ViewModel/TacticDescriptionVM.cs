using Microsoft.UI.Xaml.Media.Imaging;

namespace Sudoku.Teacher.ViewModel;

public partial class TacticDescriptionVM : ObservableObject
{
    [ObservableProperty]
    public partial bool Show { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Image))]
    public partial int TacticNumber { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Name))]
    public partial string TacticName { get; set; } = "";
    [ObservableProperty]
    public partial string Description { get; set; } = "";

    public string Name => $"Beskrivelse af taktik {TacticName}";
    public ImageSource? Image => TacticNumber == 0 ? null : new BitmapImage(new Uri($"ms-appx:///Media/Tactic{TacticNumber}.png"));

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
        return File.Exists(path) ? File.ReadAllText(path).Trim() : "";
    }

    public void Close() => Show = false;
}
