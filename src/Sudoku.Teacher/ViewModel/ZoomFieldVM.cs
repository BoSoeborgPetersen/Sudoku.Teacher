namespace Sudoku.Teacher.ViewModel;

public partial class ZoomFieldVM : ObservableRecipient, IRecipient<FieldSelected>
{
    [ObservableProperty]
    private bool showCurrentField;
    [ObservableProperty]
    private FieldVM currentField;
    [ObservableProperty]
    private int currentFieldX;
    [ObservableProperty]
    private int currentFieldY;
    [ObservableProperty]
    private int currentFieldWidth;
    [ObservableProperty]
    private int currentFieldHeight;

    public ZoomFieldVM()
    {
        IsActive = true;
    }

    public void FieldSelected(FieldVM _field, int _x, int _y, int _width, int _height)
    {
        if (CurrentField == null)
        {
            ShowCurrentField = true;
            CurrentField = _field;
            CurrentFieldX = _x - _width + (_field.X == 0 ? _width : 0) - (_field.X == 8 ? _width : 0);
            CurrentFieldY = _y - _height + (_field.Y == 0 ? _height : 0) - (_field.Y == 8 ? _height : 0);
            CurrentFieldWidth = _width * 3;
            CurrentFieldHeight = _height * 3;
        }
        else FieldDeselected();
    }

    public void FieldDeselected()
    {
        ShowCurrentField = false;
        CurrentField = null;
    }

    public void Receive(FieldSelected message)
    {
        FieldSelected(message.Value, 100, 100, 500, 500);
    }
}
