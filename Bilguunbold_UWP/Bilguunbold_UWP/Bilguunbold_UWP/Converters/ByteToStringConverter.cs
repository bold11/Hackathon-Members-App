using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.UI.Xaml.Data;

namespace Bilguunbold_UWP.Converters
{
    public class ByteToStringConverter : IValueConverter //For YearExp
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
            try
            {
                if (value == null) return string.Empty;

                return String.Format("{0:n0}", value);
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            try
            {
                string val = value?.ToString() ?? "";
                string cleanVal = new string(val.Where(c => char.IsDigit(c)).ToArray());
                return string.IsNullOrEmpty(cleanVal) ? 0 : System.Convert.ToInt32(cleanVal);
            }
            catch (Exception)
            {
                return 0;
            }
        } //fixed bug
    }
}
