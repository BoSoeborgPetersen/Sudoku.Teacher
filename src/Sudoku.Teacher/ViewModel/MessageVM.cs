namespace Sudoku.Teacher.ViewModel;

public enum MessageKind { Info, Found, Applied, Undone, Success, Problem }

/// <summary>
/// Something that is told to the user.
/// </summary>
public class MessageVM(MessageKind kind, string title, string detail)
{
    public MessageKind Kind => kind;
    public string Title => title;
    public string Detail => detail;
}
