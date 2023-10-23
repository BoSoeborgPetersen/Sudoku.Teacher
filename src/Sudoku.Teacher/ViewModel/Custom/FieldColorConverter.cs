using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Media;

/// <summary>
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.ViewModel
{
    public class FieldColorConverter : IValueConverter
    {
        public object Convert(object value, Type typeName, object parameter, string language)
        {
            var val = System.Convert.ToInt32(value);
            if (val != 0)
            {
                int g = 2;
            }
            return new SolidColorBrush(val == 0 ? Colors.White : val == 1 ? Colors.DarkOrange : val == 2 ? Colors.DarkGreen : val == 3 ? Colors.DarkBlue : val == 4 ? Colors.Beige : Colors.Black);
        }

        public object ConvertBack(object value, Type typeName, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
