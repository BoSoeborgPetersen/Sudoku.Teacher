using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Media;

/// <summary>
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.ViewModel
{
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
}
