using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

namespace Sudoku.Teacher.ViewModel;

public class BooleanToVisibilityConverter : IValueConverter
{
    public bool IsReversed { get; set; }

    public object Convert(object value, Type typeName, object parameter, string language)
    {
        var val = System.Convert.ToBoolean(value);
        if (this.IsReversed)
        {
            val = !val;
        }

        if (val)
        {
            return Visibility.Visible;
        }

        return Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type typeName, object parameter, string language)
    {
        throw new NotImplementedException();
    }
}
