using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace pract8_trpo.Validation
{
    public class NameVal : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (input == string.Empty)
            {
                return new ValidationResult(false, "Ввод поля обязателен");
            }

            if (input.Length < 2)
            {
                return new ValidationResult(false, "Поле должно содержать минимум 2 символа");
            }

            foreach (char c in input)
            {
                if (char.IsDigit(c))
                {
                    return new ValidationResult(false, "Поле не должно содержать цифры");
                }
            }

            return ValidationResult.ValidResult;
        }
    }
}
