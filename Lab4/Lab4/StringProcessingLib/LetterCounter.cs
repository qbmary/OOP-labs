namespace StringProcessingLib
{
    /// <summary>
    /// Класс для подсчета русских букв в тексте и форматирования результата.
    /// </summary>
    public class LetterCounter
    {
        /// <summary>
        /// Метод принимает строку и считает, сколько раз встречаются буквы.
        /// </summary>
        /// <param name="text">Входной текст</param>
        /// <returns>Словарь: ключ — буква, значение — количество раз</returns>
        public Dictionary<char, int> CountLetters(string text)
        {
            var counts = new Dictionary<char, int>();

            foreach (var ch in text)
            {
                if (IsRussianLetter(ch))
                {
                    if (counts.ContainsKey(ch))
                    {
                        counts[ch]++;
                    }
                    else
                    {
                        counts[ch] = 1;
                    }
                }
            }

            return counts;
        }

        /// <summary>
        /// Проверяет, является ли символ русской буквой.
        /// </summary>
        /// <param name="ch"></param>
        /// <returns></returns>
        public static bool IsRussianLetter(char ch)
        {
            return (ch >= 'А' && ch <= 'Я') || (ch >= 'а' && ch <= 'я');
        }

        /// <summary>
        /// Формирует текстовый результат с правильной грамматической формой слова "раз".
        /// </summary>
        /// <param name="counts"></param>
        /// <returns></returns>
        public string FormatResult(Dictionary<char, int> counts)
        {
            var sb = new System.Text.StringBuilder();

            foreach (var kvp in counts)
            {
                int count = kvp.Value;
                string word;

                if (count == 1)
                {
                    word = "раз";
                }
                else if (count >= 2 && count <= 4)
                {
                    word = "раза";
                }
                else
                {
                    word = "раз";
                }
                sb.AppendLine($"{kvp.Key} - {count} {word}");
            } 
            return sb.ToString();
        }
    }
}
