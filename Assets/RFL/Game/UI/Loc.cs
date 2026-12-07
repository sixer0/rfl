#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace RFL.Game.UI
{
    /// <summary>
    /// String lookup for the "UI" string table (ID and EN). Player-facing numbers are formatted with the
    /// selected locale ("1.550" in Bahasa Indonesia, "1,550" in English); data never is (PF-REQ-071).
    /// </summary>
    public static class Loc
    {
        public const string Table = "UI";

        public static event Action? Changed;

        static bool _hooked;
        static bool _warnedNoTable;

        // Keys already reported missing, per language, so a label refreshed every frame warns once.
        // A (code, key) pair, not a joined string: a miss allocates nothing after the first warning.
        static readonly HashSet<(string Code, string Key)> Warned =
            new HashSet<(string Code, string Key)>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            Changed = null;
            _hooked = false;
            _warnedNoTable = false;
            Warned.Clear();
        }

        static void Hook()
        {
            if (_hooked)
                return;
            _hooked = true;
            // Remove first: with domain reload off, the handler of the previous play session is still attached.
            LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
            LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        }

        static void OnLocaleChanged(Locale _) => Changed?.Invoke();

        public static bool Ready => LocalizationSettings.InitializationOperation.IsDone;

        public static string Code
        {
            get
            {
                var l = LocalizationSettings.SelectedLocale;
                return l != null ? l.Identifier.Code : "en";
            }
        }

        public static IFormatProvider Formatter
        {
            get
            {
                var l = LocalizationSettings.SelectedLocale;
                return l != null && l.Formatter != null
                    ? l.Formatter
                    : CultureInfo.InvariantCulture;
            }
        }

        public static string Get(string key)
        {
            Hook();
            if (string.IsNullOrEmpty(key))
                return string.Empty;
            var table = LocalizationSettings.StringDatabase.GetTable(Table);
            if (table == null)
            {
                // Not a missing key: the table is not loaded yet. Not remembered per key, so a key that is
                // really missing still warns once the table is there.
                if (!_warnedNoTable)
                {
                    _warnedNoTable = true;
                    UnityEngine.Debug.LogWarning(
                        $"String table {Table} is not loaded; keys are shown as they are."
                    );
                }
                return key;
            }
            var entry = table.GetEntry(key);
            if (entry == null)
            {
                if (Warned.Add((Code, key)))
                    UnityEngine.Debug.LogWarning(
                        $"Missing string '{key}' in table {Table} ({Code})."
                    );
                return key;
            }
            return entry.Value;
        }

        /// <summary>
        /// The text of a key with its {n} slots filled, numbers in the selected language. With no arguments the
        /// text is shown as written, except that the escapes {{ and }} become { and }, as string.Format does.
        /// </summary>
        public static string Format(string key, params object[] args) =>
            args == null || args.Length == 0
                ? Get(key).Replace("{{", "{").Replace("}}", "}")
                : string.Format(Formatter, Get(key), args);

        public static string Number(int value) => value.ToString("N0", Formatter);

        public static void SetLanguage(string code)
        {
            Hook();
            var locale = LocalizationSettings.AvailableLocales.GetLocale(
                new LocaleIdentifier(code)
            );
            if (locale != null && LocalizationSettings.SelectedLocale != locale)
                LocalizationSettings.SelectedLocale = locale;
        }
    }
}
