using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace pract8_trpo
{
    public class NumberConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return string.Empty;

            string phone = value.ToString().Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");

            if (phone.Length == 11)
            {
                return $"+7 ({phone[1..4]}) {phone[4..7]} {phone[7..9]} {phone[9..]}";
            }

            return value.ToString();
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return null;
            string phone = value.ToString().Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Replace("+", "");
            return phone;
        }
    }
}
