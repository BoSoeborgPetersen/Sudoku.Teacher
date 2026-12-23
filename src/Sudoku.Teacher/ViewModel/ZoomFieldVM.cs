using Windows.Foundation;

namespace Sudoku.Teacher.ViewModel;

public partial class ZoomFieldVM : ObservableRecipient, IRecipient<FieldSelected>
{
    [ObservableProperty]
    public partial bool ShowCurrentField { get; set; }
    [ObservableProperty]
    public partial FieldVM CurrentField { get; set; }
    [ObservableProperty]
    public partial double CurrentFieldX { get; set; }
    [ObservableProperty]
    public partial double CurrentFieldY { get; set; }
    [ObservableProperty]
    public partial double CurrentFieldWidth { get; set; }
    [ObservableProperty]
    public partial double CurrentFieldHeight { get; set; }

    public ZoomFieldVM()
    {
        IsActive = true;
    }

    /// <summary>
    /// Shows a field in three times its size on top of the field, and moved so it stays inside the GameBoard.
    /// </summary>
    public void FieldSelected(FieldVM field, Rect bounds)
    {
        CurrentField = field;
        CurrentFieldX = bounds.X - (field.X == 0 ? 0 : field.X == 8 ? 2 : 1) * bounds.Width;
        CurrentFieldY = bounds.Y - (field.Y == 0 ? 0 : field.Y == 8 ? 2 : 1) * bounds.Height;
        CurrentFieldWidth = bounds.Width * 3;
        CurrentFieldHeight = bounds.Height * 3;
        ShowCurrentField = true;
    }

    public void FieldDeselected()
    {
        ShowCurrentField = false;
        CurrentField = null;
    }

    public void Receive(FieldSelected message)
    {
        if (CurrentField == null) FieldSelected(message.Value.Field, message.Value.Bounds);
        else FieldDeselected();
    }
}
