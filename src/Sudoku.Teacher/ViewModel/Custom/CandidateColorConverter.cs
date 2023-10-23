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
    public class CandidateColorConverter : IValueConverter
    {
        public object Convert(object value, Type typeName, object parameter, string language)
        {
            var val = System.Convert.ToInt32(value);
            return new SolidColorBrush(val == 0 ? Colors.Transparent : val == 1 ? Colors.LightBlue : val == 2 ? Colors.PaleVioletRed : val == 3 ? Colors.MediumPurple : Colors.Black);
        }

        public object ConvertBack(object value, Type typeName, object parameter, string language)
        {
            throw new NotImplementedException();
        }
    }
}
