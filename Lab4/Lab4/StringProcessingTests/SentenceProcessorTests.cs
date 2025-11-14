using NUnit.Framework;
using StringProcessingLib;
using System;

namespace StringProcessingTests
{
    [TestFixture]
    public class SentenceProcessorTests
    {
        private SentenceProcessor processor;

        [SetUp]
        public void Setup()
        {
            processor = new SentenceProcessor();
        }

        [Test]
        public void SplitIntoSentences_MultipleSentences_ReturnsArray()
        {
            var text = "Привет! Как дела? Всё ок.";
            var result = processor.SplitIntoSentences(text);

            Assert.That(result.Length, Is.EqualTo(3));
            Assert.That(result[0], Is.EqualTo("Привет"));
            Assert.That(result[1], Is.EqualTo("Как дела"));
            Assert.That(result[2], Is.EqualTo("Всё ок"));
        }

        [Test]
        public void SplitIntoSentences_EmptyString_ReturnsEmptyArray()
        {
            var result = processor.SplitIntoSentences("");
            Assert.That(result.Length, Is.EqualTo(0));
        }

        [Test]
        public void GetSentencesWithDatesInRange_FindsCorrectSentences()
        {
            var text = "31.08.09 встреча. 15.10.11 дождь. 01.09.10 праздник.";
            var sentences = processor.SplitIntoSentences(text);

            var result = processor.GetSentencesWithDatesInRange(
                sentences,
                new DateTime(2009, 8, 31),
                new DateTime(2011, 9, 12));

            Assert.That(result.Length, Is.EqualTo(2));
            Assert.That(result[0], Does.Contain("31.08.09"));
            Assert.That(result[1], Does.Contain("01.09.10"));
        }

        [Test]
        public void GetSentencesWithDatesInRange_NoDates_ReturnsEmpty()
        {
            var text = "Сегодня хорошая погода. Завтра пойдём гулять!";
            var sentences = processor.SplitIntoSentences(text);

            var result = processor.GetSentencesWithDatesInRange(
                sentences,
                new DateTime(2009, 8, 31),
                new DateTime(2011, 9, 12));

            Assert.That(result.Length, Is.EqualTo(0));
        }

        [Test]
        public void GetSentencesWithDatesInRange_DateOutOfRange_ReturnsEmpty()
        {
            var text = "15.10.12 событие.";
            var sentences = processor.SplitIntoSentences(text);

            var result = processor.GetSentencesWithDatesInRange(
                sentences,
                new DateTime(2009, 8, 31),
                new DateTime(2011, 9, 12));

            Assert.That(result.Length, Is.EqualTo(0));
        }

        [Test]
        public void SplitAndFilter_MixedSentences_Correct()
        {
            var text = "Начало. 31.08.09 встреча! 01.09.10 праздник?";
            var sentences = processor.SplitIntoSentences(text);
            var result = processor.GetSentencesWithDatesInRange(
                sentences,
                new DateTime(2009, 8, 31),
                new DateTime(2011, 9, 12));

            Assert.That(result.Length, Is.EqualTo(2));
            Assert.That(result[0], Does.Contain("31.08.09"));
            Assert.That(result[1], Does.Contain("01.09.10"));
        }

        [Test]
        public void SplitIntoSentences_SentencesWithExtraSpaces_TrimmedCorrectly()
        {
            var text = "  Привет!  Как дела?  ";
            var sentences = processor.SplitIntoSentences(text);

            Assert.That(sentences[0], Is.EqualTo("Привет"));
            Assert.That(sentences[1], Is.EqualTo("Как дела"));
        }

        [Test]
        public void GetSentencesWithDatesInRange_OneDateAtBoundary_Included()
        {
            var text = "31.08.09 событие. 12.09.11 праздник.";
            var sentences = processor.SplitIntoSentences(text);

            var result = processor.GetSentencesWithDatesInRange(
                sentences,
                new DateTime(2009, 8, 31),
                new DateTime(2011, 9, 12));

            Assert.That(result.Length, Is.EqualTo(2));
        }

        [Test]
        public void GetSentencesWithDatesInRange_MultipleDatesInOneSentence_CountedOnce()
        {
            var text = "31.08.09 и 01.09.10 события.";
            var sentences = processor.SplitIntoSentences(text);

            var result = processor.GetSentencesWithDatesInRange(
                sentences,
                new DateTime(2009, 8, 31),
                new DateTime(2011, 9, 12));

            Assert.That(result.Length, Is.EqualTo(1));
        }
    }
}
