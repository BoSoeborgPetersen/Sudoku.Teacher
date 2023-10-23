using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Data;

/// <summary>
/// <author>Bo Søborg Petersen</author>
/// </summary>
namespace Sudoku.Teacher.ViewModel
{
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
}
