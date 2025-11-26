using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace pract8_trpo.Validation
{
    public class PasswordVal : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (input == string.Empty)
            {
                return new ValidationResult(false, "Ввод пароля обязателен");
            }

            if (input.Length < 6)
            {
                return new ValidationResult(false, "Пароль должен содержать минимум 6 символов");
            }

            return ValidationResult.ValidResult;
        }
    }
}
