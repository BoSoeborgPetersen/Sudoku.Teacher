using Microsoft.UI;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;

namespace Sudoku.Teacher.ViewModel;

public class CurrentTacticConverter : IValueConverter
{
    public object Convert(object value, Type typeName, object parameter, string language)
    {
        var val = System.Convert.ToBoolean(value);
        return new SolidColorBrush(val ? Colors.Blue : Colors.Transparent);
    }

    public object ConvertBack(object value, Type typeName, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}
