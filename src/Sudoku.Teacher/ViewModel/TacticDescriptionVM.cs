using Microsoft.UI.Xaml.Media.Imaging;

namespace Sudoku.Teacher.ViewModel;

public partial class TacticDescriptionVM : ObservableObject
{
    [ObservableProperty]
    public partial bool Show { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Image), nameof(HasOtherRule))]
    public partial int TacticNumber { get; set; }
    /// <summary>Some tactics have two rules, with a description and a picture each.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Image), nameof(OtherRuleText))]
    public partial int Rule { get; set; } = 1;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Name))]
    public partial string TacticName { get; set; } = "";
    [ObservableProperty]
    public partial string Description { get; set; } = "";

    public string Name => $"Description of the tactic {TacticName}";
    public ImageSource? Image => TacticNumber == 0 ? null : new BitmapImage(new Uri($"ms-appx:///Media/{FileName(TacticNumber, Rule)}.png"));
    public bool HasOtherRule => ReadDescription(TacticNumber, 2) != "";
    public string OtherRuleText => $"Show rule {OtherRule}";
    private int OtherRule => 3 - Rule;

    public void Open(int tacticNumber, string tacticName)
    {
        Rule = 1;
        TacticNumber = tacticNumber;
        TacticName = tacticName;
        Description = ReadDescription(tacticNumber);
        Show = true;
    }

    public void ShowOtherRule()
    {
        Rule = OtherRule;
        Description = ReadDescription(TacticNumber, Rule);
    }

    // The base directory is used, because it works both when the application is packaged and unpackaged.
    public static string ReadDescription(int tacticNumber, int rule = 1)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Media", $"{FileName(tacticNumber, rule)}.txt");
        return File.Exists(path) ? File.ReadAllText(path).Trim() : "";
    }

    private static string FileName(int tacticNumber, int rule) => $"Tactic{tacticNumber}{(rule == 1 ? "" : $"-{rule}")}";

    public void Close() => Show = false;
}
