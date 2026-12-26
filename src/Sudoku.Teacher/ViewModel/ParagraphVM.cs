namespace Sudoku.Teacher.ViewModel;

/// <summary>
/// A part of the description of a tactic, which is shown in its own way.
/// </summary>
public class ParagraphVM(string text, bool isExample = false)
{
    private const string Bullet = "\u2022 ", Example = "In the example";

    public string Text { get; } = text.StartsWith(Bullet) ? text[Bullet.Length..] : text;
    public bool IsExample => isExample;
    public bool IsHeading { get; } = !isExample && text.StartsWith("Rule ") && text.Length < 10;
    public bool IsBullet { get; } = !isExample && text.StartsWith(Bullet);
    public bool IsPlain => !(IsExample || IsHeading || IsBullet);

    /// <summary>
    /// Every line is a paragraph, except for the example, which is the rest of the description.
    /// </summary>
    public static List<ParagraphVM> Split(string description)
    {
        string[] lines = description.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        List<ParagraphVM> paragraphs = [.. lines.TakeWhile(l => !l.StartsWith(Example)).Select(l => new ParagraphVM(l))];
        string example = string.Join("\n", lines.Skip(paragraphs.Count));
        return example == "" ? paragraphs : [.. paragraphs, new(example, isExample: true)];
    }
}
