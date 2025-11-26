using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace pract8_trpo.Validation
{
    public class DateVal : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value == null)
            {
                return new ValidationResult(false, "Выберите дату");
            }

            DateTime selectedDate = (DateTime)value;

            if (selectedDate > DateTime.Now)
            {
                return new ValidationResult(false, "Дата не может быть в будущем");
            }

            if (selectedDate < DateTime.Now.AddYears(-150))
            {
                return new ValidationResult(false, "Дата слишком старая");
            }

            return ValidationResult.ValidResult;
        }
    }
}
