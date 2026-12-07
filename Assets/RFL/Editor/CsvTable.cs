#nullable enable
using System;
using System.Collections.Generic;
using System.Text;

namespace RFL.Editor
{
    /// <summary>
    /// Minimal RFC 4180 CSV reader: commas, quoted fields, doubled quotes, CRLF or LF, an optional
    /// UTF-8 byte-order mark. An unterminated quote throws, naming the line where it opened.
    /// </summary>
    public static class CsvTable
    {
        public static List<string[]> Read(string text) => Read(text, out _);

        /// <summary>As <see cref="Read(string)"/>; <paramref name="lines"/> holds the file line each row starts on,
        /// which differs from the row number once a quoted value spans several lines.</summary>
        public static List<string[]> Read(string text, out List<int> lines)
        {
            var rows = new List<string[]>();
            lines = new List<int>();
            int rowLine = 1;
            var row = new List<string>();
            var field = new StringBuilder();
            bool quoted = false;
            int line = 1;
            int quoteLine = 0;
            int start = text.Length > 0 && text[0] == '\uFEFF' ? 1 : 0;
            for (int i = start; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '\n')
                    line++;
                if (quoted)
                {
                    if (c == '"')
                    {
                        if (i + 1 < text.Length && text[i + 1] == '"')
                        {
                            field.Append('"');
                            i++;
                        }
                        else
                        {
                            quoted = false;
                        }
                    }
                    else if (c != '\r' || i + 1 >= text.Length || text[i + 1] != '\n')
                    {
                        field.Append(c); // a CRLF inside a quoted field is kept as LF
                    }
                    continue;
                }
                switch (c)
                {
                    case '"':
                        quoted = true;
                        quoteLine = line;
                        break;
                    case ',':
                        row.Add(field.ToString());
                        field.Clear();
                        break;
                    case '\r':
                        break;
                    case '\n':
                        row.Add(field.ToString());
                        field.Clear();
                        rows.Add(row.ToArray());
                        lines.Add(rowLine);
                        rowLine = line;
                        row.Clear();
                        break;
                    default:
                        field.Append(c);
                        break;
                }
            }
            if (quoted)
                throw new FormatException($"line {quoteLine}: quote opened here is never closed");
            if (field.Length > 0 || row.Count > 0)
            {
                row.Add(field.ToString());
                rows.Add(row.ToArray());
                lines.Add(rowLine);
            }
            return rows;
        }
    }
}
