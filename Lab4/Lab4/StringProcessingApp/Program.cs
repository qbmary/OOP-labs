using System;
using StringProcessingLib;

namespace StringProcessingApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Для корректного отображения кириллицы в консоли
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Выберите задачу:");
            Console.WriteLine("1 - Подсчет русских букв в строке");
            Console.WriteLine("2 - Поиск предложений с датами в в диапазоне 31.08.09 — 12.09.11");
            Console.Write("Введите номер задачи (1 или 2): ");

            string choice = Console.ReadLine() ?? string.Empty;

            switch (choice)
            {
                case "1":
                    RunLetterCounterTask();
                    break;
                case "2":
                    RunSentenceProcessorTask();
                    break;
                default:
                    Console.WriteLine("Некорректный выбор. Завершение программы.");
                    break;
            }
        }

        /// <summary>
        /// Запуск первой задачи по подсчёту русских букв.
        /// </summary>
        static void RunLetterCounterTask()
        {
            Console.Write("Введите текст (до 200 символов): ");
            string input = Console.ReadLine() ?? string.Empty;

            var counter = new LetterCounter();
            var results = counter.CountLetters(input);
            string formatted = counter.FormatResult(results);

            Console.WriteLine("Результат подсчета букв:");
            Console.WriteLine(formatted);
        }

        /// <summary>
        /// Запуск второй задачи по поиску предложений с датами.
        /// </summary>
        static void RunSentenceProcessorTask()
        {
            Console.WriteLine("Введите текст (или пустую строку для завершения):");
            string text = Console.ReadLine() ?? string.Empty;

            var processor = new SentenceProcessor();
            var sentences = processor.SplitIntoSentences(text);
            var filtered = processor.GetSentencesWithDatesInRange(
                sentences,
                new DateTime(2009, 8, 31),
                new DateTime(2011, 9, 12));

            Console.WriteLine("\nПредложения с датами в диапазоне 31.08.09 — 12.09.11:");
            if (filtered.Length == 0)
            {
                Console.WriteLine("Ничего не найдено.");
            }
            else
            {
                foreach (var sentence in filtered)
                {
                    Console.WriteLine($"- {sentence}");
                }
            }

        }
    }
}