using Windows.UI.Text;

namespace Sudoku.Teacher.View;

/// <summary>
/// The colors and icons for what the view models tell. The colors are defined in the ResourceDictionary for each theme.
/// </summary>
public static class Palette
{
    private static readonly SolidColorBrush Transparent = new(Colors.Transparent);
    private static readonly Dictionary<string, Brush> brushes = [];

    private static Brush Get(string key) => brushes.TryGetValue(key, out var brush) ? brush : brushes[key] = (Brush)Application.Current.Resources[key];

    public static Brush Field(int color, bool isGiven) => Get(color == 0 && isGiven ? "GivenFieldBrush" : $"Field{color}Brush");
    public static Brush Number(bool isGiven) => Get(isGiven ? "GivenBrush" : "FoundBrush");
    public static Brush Entry(bool isConflict) => Get(isConflict ? "ConflictBrush" : "GivenFieldBrush");

    public static Brush Candidate(int role) => role == 0 ? Transparent : Get($"Candidate{role}Brush");
    public static Brush CandidateText(int role) => role == 0 ? Get("CandidateBrush") : Get($"Candidate{role}TextBrush");
    // So the colors are not the only way to see it.
    public static TextDecorations CandidateDecoration(int role) => role == (int)Role.Removed ? TextDecorations.Strikethrough : TextDecorations.None;

    public static string Glyph(MessageKind kind) => kind switch
    {
        MessageKind.Found => "\uE82F",
        MessageKind.Applied => "\uE73E",
        MessageKind.Undone => "\uE7A7",
        MessageKind.Success => "\uE930",
        MessageKind.Problem => "\uE7BA",
        _ => "\uE946"
    };

    public static Brush Message(MessageKind kind) => Get(kind switch
    {
        MessageKind.Found => "SystemFillColorCautionBrush",
        MessageKind.Undone => "TextFillColorSecondaryBrush",
        MessageKind.Success => "SystemFillColorSuccessBrush",
        MessageKind.Problem => "SystemFillColorCriticalBrush",
        _ => "AccentTextFillColorPrimaryBrush"
    });
}
