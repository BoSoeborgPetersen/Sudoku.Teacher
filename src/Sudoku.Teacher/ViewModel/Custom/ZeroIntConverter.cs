using Microsoft.UI.Xaml.Data;

namespace Sudoku.Teacher.ViewModel;

public class ZeroIntConverter : IValueConverter
{
    public object Convert(object value, Type typeName, object parameter, string language)
    {
        var val = System.Convert.ToInt32(value);
        return val == 0 ? "" : val.ToString();
    }

    public object ConvertBack(object value, Type typeName, object parameter, string language)
    {
        var val = (string)value;
        return val == "" ? 0 : int.Parse(val);
    }
}
