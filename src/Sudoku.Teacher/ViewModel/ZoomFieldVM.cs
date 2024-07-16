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
            //CurrentFieldX = _x - _width + (_field.X == 0 ? _width : 0) - (_field.X == 8 ? _width : 0);
            CurrentFieldX = (_x - 1) * _width + (_field.X == 0 ? _width : 0) - (_field.X == 8 ? _width : 0);
            //CurrentFieldX = _x - _field.Width + (_field.X == 0 ? _field.Width : 0) - (_field.X == 8 ? _field.Width : 0);
            //CurrentFieldY = _y - _height + (_field.Y == 0 ? _height : 0) - (_field.Y == 8 ? _height : 0);
            CurrentFieldY = (_y - 1) * _height + (_field.Y == 0 ? _height : 0) - (_field.Y == 8 ? _height : 0);
            //CurrentFieldY = _y - _field.Height + (_field.Y == 0 ? _field.Height : 0) - (_field.Y == 8 ? _field.Height : 0);
            CurrentFieldWidth = _width * 3;
            //CurrentFieldWidth = _field.Width * 3;
            CurrentFieldHeight = _height * 3;
            //CurrentFieldHeight = _field.Height * 3;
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
        FieldSelected(message.Value.Item1, message.Value.Item1.X, message.Value.Item1.Y, message.Value.Item2, message.Value.Item3);
    }
}
