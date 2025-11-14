using NUnit.Framework;
using StringProcessingLib;
using System.Collections.Generic;

namespace StringProcessingTests
{
    [TestFixture]
    public class LetterCounterTests
    {
        private LetterCounter counter;

        [SetUp]
        public void Setup()
        {
            counter = new LetterCounter();
        }

        [Test]
        public void CountLetters_SingleRussianLetter_ReturnsOne()
        {
            var text = "а";
            var result = counter.CountLetters(text);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.ContainsKey('а'));
            Assert.That(result['а'], Is.EqualTo(1));
        }

        [Test]
        public void CountLetters_MixedText_CountsOnlyRussianLetters()
        {
            var text = "Привет, Hello!";
            var result = counter.CountLetters(text);

            Assert.That(result.Count, Is.EqualTo(6)); // только русские буквы
            Assert.That(result['П'], Is.EqualTo(1));
            Assert.That(result['р'], Is.EqualTo(1));
            Assert.That(result['и'], Is.EqualTo(1));
            Assert.That(result['в'], Is.EqualTo(1));
            Assert.That(result['е'], Is.EqualTo(1));
            Assert.That(result['т'], Is.EqualTo(1));
        }

        [Test]
        public void CountLetters_EmptyString_ReturnsEmptyDictionary()
        {
            var text = "";
            var result = counter.CountLetters(text);

            Assert.That(result.Count, Is.EqualTo(0));
        }

        [Test]
        public void FormatResult_GrammarCheck()
        {
            var counts = new Dictionary<char, int>
            {
                {'а', 1},
                {'б', 2},
                {'в', 5}
            };

            string formatted = counter.FormatResult(counts);

            Assert.That(formatted, Does.Contain("а - 1 раз"));
            Assert.That(formatted, Does.Contain("б - 2 раза"));
            Assert.That(formatted, Does.Contain("в - 5 раз"));
        }

        [Test]
        public void CountLetters_RepeatedLetters_CorrectCounts()
        {
            var text = "аааа ббв";
            var result = counter.CountLetters(text);

            Assert.That(result['а'], Is.EqualTo(4));
            Assert.That(result['б'], Is.EqualTo(2));
            Assert.That(result['в'], Is.EqualTo(1));
        }

        [Test]
        public void CountLetters_NoRussianLetters_ReturnsEmpty()
        {
            var text = "Hello 123!";
            var result = counter.CountLetters(text);

            Assert.That(result.Count, Is.EqualTo(0));
        }
    }
}
