using System;
using System.Globalization;
using System.Linq;

namespace EquipmentReplacement.Parsing
{
    /// <summary>
    /// Преобразование строк из текстовых полей в числа.
    /// Вынесено из формы, чтобы UI не занимался форматами и CultureInfo.
    /// Все ошибки приводятся к FormatException с понятным сообщением.
    /// </summary>
    public static class InputParser
    {
        public static int ParseInt(string s, int min, int max, string fieldName)
        {
            if (!int.TryParse(s, out int v) || v < min || v > max)
                throw new FormatException($"{fieldName}: введите целое число от {min} до {max}.");
            return v;
        }

        public static double ParseDouble(string s, string fieldName)
        {
            if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v) || v < 0)
                throw new FormatException($"{fieldName}: введите неотрицательное число.");
            return v;
        }

        public static double[] ParseRunningCosts(string s)
        {
            var parts = s.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries)
                         .Select(x => x.Trim())
                         .Where(x => x.Length > 0)
                         .ToArray();
            if (parts.Length == 0)
                throw new FormatException("Укажите хотя бы одну стоимость эксплуатации.");

            var result = new double[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                if (!double.TryParse(parts[i], NumberStyles.Float, CultureInfo.InvariantCulture, out double v) || v < 0)
                    throw new FormatException($"Некорректное значение затрат на позиции {i + 1}: «{parts[i]}».");
                result[i] = v;
            }
            return result;
        }
    }
}