#nullable enable
using System.Collections.Generic;
using System.Text;
using NUnit.Framework;
using RFL.Editor;

namespace RFL.Tests
{
    /// <summary>Every bad fixture is rejected by the string importer with a message naming the line (APP-017).</summary>
    public class StringImportFixtureTests
    {
        const string Header = "key,id,en\n";

        [TestCase("key,en,id\na.b,Ya,Yes\n", "header must be exactly key,id,en")]
        [TestCase(Header + "a.b,Ya\n", "line 2: expected 3 fields, found 2")]
        [TestCase(Header + "a.b,Ya,Yes,extra\n", "line 2: expected 3 fields, found 4")]
        [TestCase(
            Header + "Menu.Title,Ya,Yes\n",
            "line 2: key 'Menu.Title' is not lower-case dotted"
        )]
        [TestCase(Header + "single,Ya,Yes\n", "line 2: key 'single' is not lower-case dotted")]
        [TestCase(Header + "a.b,Ya,Yes\na.b,Tidak,No\n", "line 3: key 'a.b' appears twice")]
        [TestCase(Header + "a.b, ,Yes\n", "line 2: 'a.b' has no Bahasa Indonesia text")]
        [TestCase(Header + "a.b,Ya,\n", "line 2: 'a.b' has no English text")]
        [TestCase(
            Header + "a.b, Ya,Yes\n",
            "line 2: 'a.b' Bahasa Indonesia text has spaces at the start or end"
        )]
        [TestCase(
            Header + "a.b,Ya,Yes \n",
            "line 2: 'a.b' English text has spaces at the start or end"
        )]
        [TestCase(
            Header + "a.b,Versi {0},Version\n",
            "line 2: 'a.b' placeholders differ: id has {0}, en has {}"
        )]
        [TestCase(
            Header + "a.b,{0} lawan {1},{0} vs {2}\n",
            "line 2: 'a.b' placeholders differ: id has {0,1}, en has {0,2}"
        )]
        [TestCase(Header + "a.b,\"Ya,Yes\n", "line 2: quote opened here is never closed")]
        // Texts Loc.Format would throw on at runtime fail the import.
        [TestCase(
            Header + "a.b,Halo {name},Hello {name}\n",
            "line 2: 'a.b' Bahasa Indonesia text is not a valid format string"
        )]
        [TestCase(
            Header + "a.b,Versi {0},Version {0\n",
            "line 2: 'a.b' English text is not a valid format string"
        )]
        [TestCase(
            Header + "a.b,Skor } 1,Score } 1\n",
            "line 2: 'a.b' English text is not a valid format string"
        )]
        [TestCase(
            Header + "a.b,Ronde {10},Round {10}\n",
            "line 2: 'a.b' English text is not a valid format string"
        )]
        // Slot numbers that int.Parse would throw on are reported, not thrown.
        [TestCase(
            Header + "a.b,Ronde {99999999999},Round {99999999999}\n",
            "line 2: 'a.b' English text is not a valid format string"
        )]
        [TestCase(
            Header + "a.b,Ronde {\u0660},Round {\u0660}\n",
            "line 2: 'a.b' English text is not a valid format string"
        )]
        // A quoted value over two lines: the next row is reported on its own file line, line 4.
        [TestCase(
            Header + "a.b,\"dua\nbaris\",two lines\nBad.Key,Ya,Yes\n",
            "line 4: key 'Bad.Key' is not lower-case dotted"
        )]
        // An escaped {{0}} is literal text, not slot 0.
        [TestCase(
            Header + "a.b,Skor {{0}},Score {0}\n",
            "line 2: 'a.b' placeholders differ: id has {}, en has {0}"
        )]
        public void BadFixtureIsRejected(string csv, string expected)
        {
            StringTableImporter.Parse(csv, out var errors);
            Assert.IsNotEmpty(errors, "fixture was accepted");
            Assert.IsTrue(
                errors.Exists(e => e.Contains(expected)),
                $"expected an error containing \"{expected}\", got:\n" + string.Join("\n", errors)
            );
        }

        [Test]
        public void InvalidUtf8IsRejectedWithItsLine()
        {
            // 0xFF never appears in UTF-8; a lenient read would turn it into U+FFFD and pass.
            var bytes = new List<byte>(Encoding.ASCII.GetBytes(Header + "a.b,Ya,Yes\nc.d,Ya"));
            bytes.Add(0xFF);
            bytes.AddRange(Encoding.ASCII.GetBytes(",Yes\n"));
            var rows = StringTableImporter.Parse(bytes.ToArray(), out var errors);
            Assert.IsEmpty(rows);
            Assert.IsTrue(
                errors.Exists(e => e.Contains("line 3: not valid UTF-8")),
                "got:\n" + string.Join("\n", errors)
            );
        }

        [Test]
        public void Utf8WithBomIsAccepted()
        {
            var bytes = new List<byte> { 0xEF, 0xBB, 0xBF };
            bytes.AddRange(Encoding.UTF8.GetBytes(Header + "a.b,Pukulan ✓,Punch ✓\n"));
            var rows = StringTableImporter.Parse(bytes.ToArray(), out var errors);
            Assert.IsEmpty(errors, string.Join("\n", errors));
            Assert.AreEqual("Pukulan ✓", rows[0].Id);
        }

        [Test]
        public void SamePlaceholdersInAnyOrderAreAccepted()
        {
            var rows = StringTableImporter.Parse(
                Header + "a.b,{1} dari {0:N0},{0:N0} of {1}\n",
                out var errors
            );
            Assert.IsEmpty(errors, string.Join("\n", errors));
            Assert.AreEqual(1, rows.Count);
        }

        [Test]
        public void EscapedBracesAreAccepted()
        {
            var rows = StringTableImporter.Parse(
                Header + "a.b,Kurung {{ }} dan {0},Braces {{ }} and {0}\n",
                out var errors
            );
            Assert.IsEmpty(errors, string.Join("\n", errors));
            Assert.AreEqual(1, rows.Count);
        }

        [Test]
        public void GoodFixtureWithBomAndCrlfIsAccepted()
        {
            var rows = StringTableImporter.Parse(
                "\uFEFFkey,id,en\r\na.b,\"Bahasa, suara\",\"Language, sound\"\r\n",
                out var errors
            );
            Assert.IsEmpty(errors, string.Join("\n", errors));
            Assert.AreEqual("Bahasa, suara", rows[0].Id);
            Assert.AreEqual("Language, sound", rows[0].En);
        }
    }
}
