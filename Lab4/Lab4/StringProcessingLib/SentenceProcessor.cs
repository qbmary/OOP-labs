using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace StringProcessingLib
{
    /// <summary>
    /// Класс, содержащий регулярные выражения для работы с текстом.
    /// </summary>
    public static class RegexPatterns
    {
        /// <summary>
        /// Регулярное выражение для поиска дат форматов
        /// дд.мм.гггг, дд/мм/гггг, дд.мм.гг
        /// </summary>
        public static readonly Regex DatePattern = new Regex(
            @"\b\d{2}[./]\d{2}[./]\d{2,4}\b",
            RegexOptions.Compiled);
    }

    /// <summary>
    /// Класс для обработки текста: разбиение на предложения и поиск предложений с датами в диапазоне.
    /// </summary>
    public class SentenceProcessor
    {
        /// <summary>
        /// Разбивает текст на предложения по точкам, восклицательным и вопросительным знакам,
        /// но при этом не ломает даты вида dd.MM.yy/dd.MM.yyyy/dd/MM/yy внутри строки.
        /// </summary>
        public string[] SplitIntoSentences(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return Array.Empty<string>();

            // Находим все даты и заменяем их временными плейсхолдерами.
            var foundDates = new List<string>();
            int idx = 0;
            string protectedText = RegexPatterns.DatePattern.Replace(text, m =>
            {
                foundDates.Add(m.Value);
                return $"__DATE{idx++}__";
            });

            // Разбиваем уже "безопасный" текст по разделителям предложений.
            char[] sentenceEndings = { '.', '!', '?' };
            var parts = protectedText
                .Split(sentenceEndings, StringSplitOptions.RemoveEmptyEntries)
                .Select(s => s.Trim())
                .Where(s => !string.IsNullOrEmpty(s))
                .ToArray();

            // Восстанавливаем даты в каждом фрагменте (заменяем плейсхолдеры обратно).
            for (int i = 0; i < parts.Length; i++)
            {
                if (foundDates.Count == 0) break;

                for (int j = 0; j < foundDates.Count; j++)
                {
                    parts[i] = parts[i].Replace($"__DATE{j}__", foundDates[j]);
                }
            }

            return parts;
        }


        /// <summary>
        /// Пробует распознать дату в форматах дд.мм.гг и дд.мм.гггг.
        /// Для двухзначного года автоматически добавляет 2000 (чтобы 09 → 2009).
        /// </summary>
        private bool TryParseDate(string input, out DateTime date)
        {
            string[] formats = { "dd.MM.yy", "dd.MM.yyyy", "dd/MM/yy", "dd/MM/yyyy" };

            if (DateTime.TryParseExact(
                input,
                formats,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
            {
                if (date.Year < 100)
                    date = date.AddYears(2000);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Возвращает предложения, содержащие даты в заданном диапазоне.
        /// </summary>
        public string[] GetSentencesWithDatesInRange(string[] sentences, DateTime startDate, DateTime endDate)
        {
            var result = new List<string>();

            foreach (var sentence in sentences)
            {
                var matches = RegexPatterns.DatePattern.Matches(sentence);

                foreach (Match match in matches)
                {
                    string dateText = match.Value;

                    if (TryParseDate(dateText, out DateTime date))
                    {
                        if (date >= startDate && date <= endDate)
                        {
                            result.Add(sentence);
                            break; // Добавляем предложение только один раз
                        }
                    }
                }
            }

            return result.ToArray();
        }
    }
}
