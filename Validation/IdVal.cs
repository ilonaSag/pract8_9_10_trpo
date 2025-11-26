using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace pract8_trpo.Validation
{
    public class IdVal : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (input == string.Empty)
            {
                return new ValidationResult(false, "Ввод поля обязателен");
            }
            if (input.Length<7 || input.Length>7)
            {
                return new ValidationResult(false, "Id должно содержать 7 символов");
            }
            if (input[0]!='D' && input[1]!='_')
            {
                return new ValidationResult(false, "Id должно начинаться с D_");
            }
            return ValidationResult.ValidResult;
        }
    }
}
