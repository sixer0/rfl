#nullable enable
using System;
using NUnit.Framework;
using RFL.Editor;

namespace RFL.Tests
{
    /// <summary>The CSV reader behind the string importer (APP-017). Expected rows are written by hand.</summary>
    public class CsvTableTests
    {
        [Test]
        public void QuotedFieldKeepsItsComma()
        {
            var rows = CsvTable.Read("key,id,en\na.b,\"Bahasa, suara\",\"Language, sound\"\n");
            Assert.AreEqual(2, rows.Count);
            CollectionAssert.AreEqual(new[] { "a.b", "Bahasa, suara", "Language, sound" }, rows[1]);
        }

        [Test]
        public void DoubledQuoteIsOneQuote()
        {
            var rows = CsvTable.Read("a.b,\"Tekan \"\"A\"\"\",\"Press \"\"A\"\"\"\n");
            CollectionAssert.AreEqual(new[] { "a.b", "Tekan \"A\"", "Press \"A\"" }, rows[0]);
        }

        [Test]
        public void CrlfEndsRowsLikeLf()
        {
            var crlf = CsvTable.Read("key,id,en\r\na.b,Ya,Yes\r\n");
            var lf = CsvTable.Read("key,id,en\na.b,Ya,Yes\n");
            Assert.AreEqual(lf.Count, crlf.Count);
            for (int i = 0; i < lf.Count; i++)
                CollectionAssert.AreEqual(lf[i], crlf[i]);
        }

        [Test]
        public void CrlfInsideQuotesBecomesLf()
        {
            var rows = CsvTable.Read("a.b,\"satu\r\ndua\",\"one\r\ntwo\"\r\n");
            CollectionAssert.AreEqual(new[] { "a.b", "satu\ndua", "one\ntwo" }, rows[0]);
        }

        [Test]
        public void ByteOrderMarkIsSkipped()
        {
            var rows = CsvTable.Read("\uFEFFkey,id,en\n");
            CollectionAssert.AreEqual(new[] { "key", "id", "en" }, rows[0]);
        }

        [Test]
        public void UnterminatedQuoteThrowsWithItsLine()
        {
            var e = Assert.Throws<FormatException>(() =>
                CsvTable.Read("key,id,en\na.b,Ya,Yes\nc.d,\"Tidak,No\n")
            );
            StringAssert.StartsWith("line 3:", e!.Message);
        }

        [Test]
        public void LastRowWithoutNewlineIsKept()
        {
            var rows = CsvTable.Read("key,id,en\na.b,Ya,Yes");
            Assert.AreEqual(2, rows.Count);
            CollectionAssert.AreEqual(new[] { "a.b", "Ya", "Yes" }, rows[1]);
        }
    }
}
