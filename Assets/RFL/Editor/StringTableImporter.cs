#nullable enable
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Localization;
using UnityEngine.Localization;
using UnityEngine.Localization.Tables;

namespace RFL.Editor
{
    /// <summary>
    /// ui_strings.csv (key, id, en) → the "UI" string table collection. The CSV is the source;
    /// the tables are generated. Import fails with every problem listed.
    /// </summary>
    public static class StringTableImporter
    {
        public const string CsvPath = "Assets/RFL/Data/Strings/ui_strings.csv";
        public const string LocDir = "Assets/RFL/Localization";
        public const string TableName = "UI";
        public static readonly string[] Codes = { "id", "en" };
        static readonly Regex KeyFormat = new Regex(@"^[a-z0-9_]+(\.[a-z0-9_]+)+$");

        // [0-9], not \d: \d also matches non-ASCII digits, which string.Format does not accept.
        static readonly Regex Placeholder = new Regex(@"\{([0-9]+)[^}]*\}");

        public static List<StringRow> Load(out List<string> errors) =>
            Parse(File.ReadAllBytes(CsvPath), out errors);

        // Strict UTF-8: an invalid byte is an error, never a silent U+FFFD.
        static readonly UTF8Encoding StrictUtf8 = new UTF8Encoding(
            false,
            throwOnInvalidBytes: true
        );

        /// <summary>Decodes the CSV bytes as strict UTF-8, then checks them as <see cref="Parse(string, out List{string})"/>.</summary>
        public static List<StringRow> Parse(byte[] bytes, out List<string> errors)
        {
            string text;
            try
            {
                text = StrictUtf8.GetString(bytes);
            }
            catch (DecoderFallbackException e)
            {
                int line = 1;
                for (int i = 0; i < e.Index && i < bytes.Length; i++)
                    if (bytes[i] == (byte)'\n')
                        line++;
                errors = new List<string>
                {
                    $"{CsvPath}: line {line}: not valid UTF-8; save the file as UTF-8",
                };
                return new List<StringRow>();
            }
            return Parse(text, out errors);
        }

        /// <summary>Checks the CSV text; every problem found is listed in <paramref name="errors"/>.</summary>
        public static List<StringRow> Parse(string text, out List<string> errors)
        {
            errors = new List<string>();
            var rows = new List<StringRow>();
            List<string[]> table;
            List<int> lines;
            try
            {
                table = CsvTable.Read(text, out lines);
            }
            catch (System.FormatException e)
            {
                errors.Add($"{CsvPath}: {e.Message}");
                return rows;
            }
            if (table.Count == 0 || string.Join(",", table[0]) != "key,id,en")
            {
                errors.Add($"{CsvPath}: header must be exactly key,id,en");
                return rows;
            }
            var seen = new HashSet<string>();
            for (int i = 1; i < table.Count; i++)
            {
                var r = table[i];
                int line = lines[i];
                if (r.Length == 1 && string.IsNullOrWhiteSpace(r[0]))
                    continue;
                if (r.Length != 3)
                {
                    errors.Add($"line {line}: expected 3 fields, found {r.Length}");
                    continue;
                }
                string key = r[0].Trim();
                if (!KeyFormat.IsMatch(key))
                    errors.Add(
                        $"line {line}: key '{key}' is not lower-case dotted (for example ui.menu.versus)"
                    );
                if (!seen.Add(key))
                    errors.Add($"line {line}: key '{key}' appears twice");
                if (string.IsNullOrWhiteSpace(r[1]))
                    errors.Add($"line {line}: '{key}' has no Bahasa Indonesia text");
                if (string.IsNullOrWhiteSpace(r[2]))
                    errors.Add($"line {line}: '{key}' has no English text");
                CheckSpaces(errors, line, key, "Bahasa Indonesia", r[1]);
                CheckSpaces(errors, line, key, "English", r[2]);
                CheckFormat(errors, line, key, "Bahasa Indonesia", r[1]);
                CheckFormat(errors, line, key, "English", r[2]);
                string idSlots = Slots(r[1]);
                string enSlots = Slots(r[2]);
                if (idSlots != enSlots)
                    errors.Add(
                        $"line {line}: '{key}' placeholders differ: id has {{{idSlots}}}, en has {{{enSlots}}}"
                    );
                rows.Add(new StringRow(line, key, r[1], r[2]));
            }
            return rows;
        }

        // A space at the start or end of a text is almost always a typing slip, and the CSV is shown as written.
        static void CheckSpaces(
            List<string> errors,
            int line,
            string key,
            string language,
            string text
        )
        {
            if (!string.IsNullOrWhiteSpace(text) && text != text.Trim())
                errors.Add($"line {line}: '{key}' {language} text has spaces at the start or end");
        }

        // Ten arguments: a text may use the slots {0} to {9}, with any alignment or format.
        static readonly object[] DummyArgs = Enumerable.Repeat<object>(0, 10).ToArray();

        /// <summary>
        /// Formats the text the way Loc.Format will at runtime, so a text it would throw on
        /// ({name}, an unclosed {0, a stray }) fails the import instead.
        /// </summary>
        static void CheckFormat(
            List<string> errors,
            int line,
            string key,
            string language,
            string text
        )
        {
            try
            {
                string.Format(CultureInfo.InvariantCulture, text, DummyArgs);
            }
            catch (System.FormatException)
            {
                errors.Add(
                    $"line {line}: '{key}' {language} text is not a valid format string "
                        + "(slots {0} to {9}; write {{ and }} for a literal brace)"
                );
            }
        }

        /// <summary>The distinct {n} indices of a text, sorted, e.g. "0,1"; escaped {{ and }} are not slots.</summary>
        static string Slots(string text) =>
            string.Join(
                ",",
                Placeholder
                    .Matches(text.Replace("{{", "").Replace("}}", ""))
                    .Cast<Match>()
                    .Select(m =>
                        int.TryParse(
                            m.Groups[1].Value,
                            NumberStyles.None,
                            CultureInfo.InvariantCulture,
                            out int n
                        )
                            ? n
                            : -1 // too large for int; CheckFormat has reported the text already
                    )
                    .Where(n => n >= 0)
                    .Distinct()
                    .OrderBy(n => n)
            );

        [MenuItem("RFL/Import UI Strings")]
        public static void Import()
        {
            var rows = Load(out var errors);
            if (errors.Count > 0)
                throw new System.InvalidOperationException(
                    "UI strings not imported:\n" + string.Join("\n", errors)
                );

            var coll = LocalizationEditorSettings.GetStringTableCollection(TableName)
                ?? LocalizationEditorSettings.CreateStringTableCollection(
                    TableName,
                    LocDir + "/Tables"
                );
            var keys = new HashSet<string>();
            foreach (var row in rows)
            {
                keys.Add(row.Key);
                if (!coll.SharedData.Contains(row.Key))
                    coll.SharedData.AddKey(row.Key);
                Set(coll, "id", row.Key, row.Id);
                Set(coll, "en", row.Key, row.En);
            }
            foreach (var key in coll.SharedData.Entries.Select(e => e.Key).ToList())
            {
                if (!keys.Contains(key))
                    coll.RemoveEntry(key);
            }
            EditorUtility.SetDirty(coll.SharedData);
            foreach (var t in coll.StringTables)
                EditorUtility.SetDirty(t);
            AssetDatabase.SaveAssets();
            UnityEngine.Debug.Log(
                $"UI strings imported: {rows.Count} keys in {Codes.Length} languages."
            );
        }

        static void Set(StringTableCollection coll, string code, string key, string value)
        {
            var table = (StringTable)coll.GetTable(new LocaleIdentifier(code));
            if (table == null)
                throw new System.InvalidOperationException(
                    $"No '{code}' table in {TableName}; the locales under {LocDir}/Locales are missing."
                );
            var entry = table.GetEntry(key);
            if (entry != null)
                entry.Value = value;
            else
                table.AddEntry(key, value);
        }
    }
}
