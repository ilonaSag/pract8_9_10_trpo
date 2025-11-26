using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace pract8_trpo.Validation
{
    public class Number : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (input == string.Empty)
            {
                return new ValidationResult(false, "Ввод телефона обязателен");
            }

            string cleanPhone = input.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "").Replace("+", "");

            foreach (char c in cleanPhone)
            {
                if (!char.IsDigit(c))
                {
                    return new ValidationResult(false, "Телефон должен содержать только цифры");
                }
            }

            if ( cleanPhone.Length != 11)
            {
                return new ValidationResult(false, "Телефон должен содержать 11 цифр");
            }

            if (cleanPhone.Length == 11)
            {
                if (cleanPhone[0] != '7' && cleanPhone[0] != '8')
                {
                    return new ValidationResult(false, "Телефон должен начинаться с 7 или 8");
                }
            }


            return ValidationResult.ValidResult;
        }
    }
}
