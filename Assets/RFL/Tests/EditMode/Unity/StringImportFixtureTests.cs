#nullable enable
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
            Header + "a.b,Versi {0},Version\n",
            "line 2: 'a.b' placeholders differ: id has {0}, en has {}"
        )]
        [TestCase(
            Header + "a.b,{0} lawan {1},{0} vs {2}\n",
            "line 2: 'a.b' placeholders differ: id has {0,1}, en has {0,2}"
        )]
        [TestCase(Header + "a.b,\"Ya,Yes\n", "line 2: quote opened here is never closed")]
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
