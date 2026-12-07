#nullable enable
using System;
using System.Text.RegularExpressions;
using NUnit.Framework;
using RFL.Game.UI;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.TestTools;

namespace RFL.Tests
{
    /// <summary>Runtime lookups through Loc against the imported UI table (APP-017).</summary>
    public class LocTests
    {
        string _startCode = "en";

        [SetUp]
        public void WaitForLocalization()
        {
            LocalizationSettings.InitializationOperation.WaitForCompletion();
            _startCode = Loc.Code;
        }

        [TearDown]
        public void RestoreLanguage() => Loc.SetLanguage(_startCode);

        [Test]
        public void MissingKeyWarnsOnceNotEveryCall()
        {
            string key = "ui.test.missing_" + Guid.NewGuid().ToString("N");
            LogAssert.Expect(LogType.Warning, new Regex(Regex.Escape($"Missing string '{key}'")));
            for (int frame = 0; frame < 60; frame++)
                Assert.AreEqual(key, Loc.Get(key));
            LogAssert.NoUnexpectedReceived();
        }

        [Test]
        public void EscapedBracesShowAsBracesWithoutArguments()
        {
            // No row uses braces yet. A missing key comes back as itself, so the key carries the text here.
            string key = "ui.test.braces_" + Guid.NewGuid().ToString("N") + " {{0}} }}";
            LogAssert.Expect(LogType.Warning, new Regex("Missing string"));
            Assert.AreEqual(key.Replace("{{", "{").Replace("}}", "}"), Loc.Format(key));
        }

        [Test]
        public void LanguageSwitchesAtRuntime()
        {
            Loc.SetLanguage("en");
            Assert.AreEqual("en", Loc.Code);
            Assert.AreEqual("Main menu", Loc.Get("ui.menu.title"));

            int changed = 0;
            Action count = () => changed++;
            Loc.Changed += count;
            try
            {
                Loc.SetLanguage("id");
                Assert.AreEqual("id", Loc.Code);
                Assert.AreEqual("Menu utama", Loc.Get("ui.menu.title"));
                Assert.AreEqual(1, changed, "Loc.Changed fires once per switch");
            }
            finally
            {
                Loc.Changed -= count;
            }
        }
    }
}
