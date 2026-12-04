#!/usr/bin/env python3
"""Export every sheet of docs/timeline/rfl-timetable.xlsx to docs/timeline/csv/<sheet>.csv.

The CSV copies make each timetable change readable as a diff on GitHub (DN-015).

Usage:
    python3 tools/timeline_csv.py          use the values Excel saved (open and save the file in Excel first)
    python3 tools/timeline_csv.py --calc   compute the formulas instead (pip install formulas)

Needs openpyxl (pip install openpyxl). Exits 1 when a formula has no saved value.
"""
import csv
import datetime
import numbers
import pathlib
import sys

from openpyxl import load_workbook
from openpyxl.styles.numbers import is_date_format
from openpyxl.utils.datetime import from_excel

ROOT = pathlib.Path(__file__).resolve().parent.parent
XLSX = ROOT / "docs" / "timeline" / "rfl-timetable.xlsx"
OUT = ROOT / "docs" / "timeline" / "csv"


def computed_values():
    import formulas  # only needed with --calc

    solution = formulas.ExcelModel().loads(str(XLSX)).finish().calculate()
    values = {}
    for ref, value in solution.items():
        if ":" in ref or "]" not in ref:
            continue
        sheet, cell = ref.split("]", 1)[1].rsplit("!", 1)
        try:
            values[(sheet.strip("'").upper(), cell.upper())] = value.value[0][0]
        except (AttributeError, IndexError, TypeError):
            continue
    return values


def text(value, cell):
    if value is None:
        return ""
    if isinstance(value, (datetime.datetime, datetime.date)):
        return value.strftime("%Y-%m-%d")
    if isinstance(value, bool) or type(value).__name__ == "bool_":
        return "TRUE" if value else "FALSE"
    if isinstance(value, numbers.Number):
        number = float(value)
        if is_date_format(cell.number_format):
            return from_excel(number).strftime("%Y-%m-%d")
        if number.is_integer():
            return str(int(number))
        return f"{number:.4f}".rstrip("0").rstrip(".")
    return str(value)


def main():
    calc = "--calc" in sys.argv[1:]
    book = load_workbook(XLSX)
    saved = None if calc else load_workbook(XLSX, data_only=True)
    values = computed_values() if calc else None
    missing = []
    tables = {}
    for sheet in book.worksheets:
        rows = []
        for row in sheet.iter_rows(min_row=1, max_row=sheet.max_row, max_col=sheet.max_column):
            out = []
            for cell in row:
                raw = cell.value
                if isinstance(raw, str) and raw.startswith("="):
                    if calc:
                        raw = values.get((sheet.title.upper(), cell.coordinate))
                    else:
                        raw = saved[sheet.title][cell.coordinate].value
                    if raw is None:
                        missing.append(f"{sheet.title}!{cell.coordinate}")
                out.append(text(raw, cell))
            while out and out[-1] == "":
                out.pop()
            rows.append(out)
        while rows and not rows[-1]:
            rows.pop()
        tables[f"{sheet.title}.csv"] = rows
    if missing:
        print(f"FAIL: {len(missing)} formulas have no value (first: {missing[0]}); open and save the file in Excel, or use --calc")
        return 1
    OUT.mkdir(parents=True, exist_ok=True)
    for name, rows in tables.items():
        with (OUT / name).open("w", newline="", encoding="utf-8") as handle:
            csv.writer(handle, lineterminator="\n").writerows(rows)
    written = set(tables)
    for old in OUT.glob("*.csv"):
        if old.name not in written:
            old.unlink()
    print(f"ok   {len(written)} sheets written to {OUT.relative_to(ROOT)}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
