using System;
using System.Text.RegularExpressions;

namespace PersonLibrary
{
    /// <summary>
    /// Содержит утилиты для проверки и форматирования строковых данных
    /// </summary>
    public static class StringFormat
    {
        /// <summary>
        /// Шаблон для проверки русских имен и фамилий
        /// </summary>
        public const string RussianPattern =
            @"^[А-Яа-яЁё]+(?:[ -][А-Яа-яЁё]+)*$";

        /// <summary>
        /// Шаблон для проверки английских имен и фамилий
        /// </summary>
        public const string EnglishPattern =
            @"^[A-Za-z]+(?:[ -][A-Za-z]+)*$";

        /// <summary>
        /// Проверяет строку на соответствие формату имени и приводит 
        /// её к правильному регистру.
        /// </summary>
        /// <param name="value">Входная строка.</param>
        /// <param name="fieldName">Название поля для вывода
        /// в сообщении об ошибке.</param>
        /// <returns>Отформатированная строка.</returns>
        /// <exception cref="ArgumentException">Строка пуста или имеет
        /// неверный формат.</exception>
        public static string FormatName(string value, string fieldName)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException
                    ($"{fieldName} не может быть пустым.");
            }

            if (!Regex.IsMatch(value, RussianPattern) &&
                !Regex.IsMatch(value, EnglishPattern))
            {
                throw new ArgumentException($"Поле '{fieldName}' содержит " +
                    $"недопустимые символы. Разрешены только русские или " +
                    $"английские буквы, пробелы и дефисы.");
            }

            // Приводим к нижнему регистру и делаем заглавной первую букву
            // каждого слова (после пробела или дефиса)
            string lowerCaseValue = value.ToLower();
            return Regex.Replace(lowerCaseValue, @"(^|[ -])([а-яёa-z])",
                match => match.Groups[1].Value +
                    match.Groups[2].Value.ToUpper());
        }

        /// <summary>
        /// Проверяет, написаны ли имя и фамилия на 
        /// одном языке (кириллица или латиница)
        /// </summary>
        /// <param name="name">Имя.</param>
        /// <param name="surname">Фамилия.</param>
        /// <exception cref="ArgumentException">Имя и фамилия написаны на 
        /// разных языках.</exception>
        public static void CompareLanguage(string name, string surname)
        {
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(surname))
            {
                return;
            }

            bool isNameRussian = Regex.IsMatch(name, RussianPattern);
            bool isSurnameRussian = Regex.IsMatch(surname, RussianPattern);

            if (isNameRussian != isSurnameRussian)
            {
                throw new ArgumentException("Имя и фамилия должны быть " +
                    "написаны на одном языке (либо оба на русском, либо " +
                    "оба на английском).");
            }
        }
    }
}