namespace Sudoku.Teacher.ViewModel;

public partial class TacticDescriptionVM : ObservableObject
{
    [ObservableProperty]
    public partial bool Show { get; set; }
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasOtherRule))]
    public partial int TacticNumber { get; set; }
    /// <summary>Some tactics have two rules, with a description and an example each.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(OtherRuleText))]
    public partial int Rule { get; set; } = 1;
    [ObservableProperty]
    public partial string TacticName { get; set; } = "";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Paragraphs))]
    public partial string Description { get; set; } = "";
    public List<ParagraphVM> Paragraphs => ParagraphVM.Split(Description);

    /// <summary>The Sudoku that the description uses as an example, with the same colors as when the tactic is found.</summary>
    [ObservableProperty]
    public partial GameBoardVM? Example { get; set; }

    public bool HasOtherRule => ReadDescription(TacticNumber, 2) != "";
    public string OtherRuleText => $"Show rule {OtherRule}";
    private int OtherRule => 3 - Rule;

    public void Open(int tacticNumber, string tacticName)
    {
        TacticNumber = tacticNumber;
        TacticName = tacticName;
        ShowRule(1);
        Show = true;
    }

    public void ShowOtherRule() => ShowRule(OtherRule);

    private void ShowRule(int rule)
    {
        Rule = rule;
        Description = ReadDescription(TacticNumber, rule);
        Example = ReadExample(TacticNumber, rule);
    }

    public static string ReadDescription(int tacticNumber, int rule = 1) => Read(tacticNumber, rule, "txt");

    /// <summary>
    /// The fields are separated by spaces, and each of them is '=' and its number, or its candidates.
    /// A candidate is followed by '!' if it is the solution, '-' if it is removed, and '+' if it is the reason. A colored field starts with its color and ':'.
    /// </summary>
    public static GameBoardVM ReadExample(int tacticNumber, int rule = 1)
    {
        GameBoardVM example = new();
        foreach (var (text, field) in Read(tacticNumber, rule, "board").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Zip(example.Fields))
        {
            string[] parts = text.Split(':');
            if (parts.Length == 2) field.Field.Color = int.Parse(parts[0]);
            string content = parts[^1];
            field.IsGiven = content[0] == '=';
            if (field.IsGiven) field.Field.SetSolved(content[1] - '0');
            else
            {
                field.Field.KeepCandidates(content.Where(char.IsDigit).Select(c => c - '0'));
                foreach (var (candidate, mark) in content.Zip(content.Skip(1)))
                {
                    if (" !-+".IndexOf(mark) is > 0 and var role) field.Field.SetCandidateColor(candidate - '0', role);
                }
            }
        }
        example.Refresh();
        return example;
    }

    // The base directory is used, because it works both when the application is packaged and unpackaged.
    private static string Read(int tacticNumber, int rule, string extension)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Media", $"Tactic{tacticNumber}{(rule == 1 ? "" : $"-{rule}")}.{extension}");
        return File.Exists(path) ? File.ReadAllText(path).Trim() : "";
    }

    public void Close() => Show = false;
}
