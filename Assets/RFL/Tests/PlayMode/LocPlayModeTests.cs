#nullable enable
using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using RFL.Game.UI;
using UnityEngine.Localization.Settings;
using UnityEngine.TestTools;

namespace RFL.Tests
{
    /// <summary>Loc in play mode, where the game uses it (APP-017).</summary>
    public class LocPlayModeTests
    {
        string _startCode = "en";

        [UnitySetUp]
        public IEnumerator WaitForLocalization()
        {
            yield return LocalizationSettings.InitializationOperation;
            _startCode = Loc.Code;
        }

        [TearDown]
        public void RestoreLanguage() => Loc.SetLanguage(_startCode);

        static string OtherThan(string code) => code == "id" ? "en" : "id";

        [UnityTest]
        public IEnumerator LanguageSwitchesAtRuntime()
        {
            Loc.SetLanguage("en");
            yield return null;
            Assert.AreEqual("en", Loc.Code);
            Assert.AreEqual("Main menu", Loc.Get("ui.menu.title"));
            Assert.AreEqual("1,550", Loc.Number(1550));

            Loc.SetLanguage("id");
            yield return null;
            Assert.AreEqual("id", Loc.Code);
            Assert.AreEqual("Menu utama", Loc.Get("ui.menu.title"));
            Assert.AreEqual("1.550", Loc.Number(1550));
        }

        [UnityTest]
        public IEnumerator SecondPlaySessionWithoutDomainReloadFiresChangedOnce()
        {
            Loc.Get("ui.menu.title"); // the first play session hooks the locale event
            // Entering play mode again with domain reload off runs only the reset, not a fresh domain.
            typeof(Loc)
                .GetMethod("ResetStatics", BindingFlags.NonPublic | BindingFlags.Static)!
                .Invoke(null, null);
            Loc.Get("ui.menu.title"); // the second session hooks again

            int changed = 0;
            Action count = () => changed++;
            Loc.Changed += count;
            try
            {
                Loc.SetLanguage(OtherThan(Loc.Code));
                yield return null;
                Assert.AreEqual(1, changed, "Loc.Changed fires once per switch");
            }
            finally
            {
                Loc.Changed -= count;
            }
        }
    }
}
