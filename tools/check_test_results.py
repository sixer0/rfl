#!/usr/bin/env python3
"""Decide whether one Unity test run passed, from its result file.

A run passes only when the file exists, at least one RFL test ran, none failed
and none was left without a result. Unity's own exit code is not enough.
"""
import sys
import xml.etree.ElementTree as ET


def main() -> int:
    if len(sys.argv) != 3:
        print("usage: check_test_results.py <results.xml> <assembly name>")
        return 2
    path, assembly = sys.argv[1], sys.argv[2]
    try:
        root = ET.parse(path).getroot()
    except FileNotFoundError:
        print(f"FAIL {assembly}: no result file (compile error or Unity did not run)")
        return 1
    except ET.ParseError as e:
        print(f"FAIL {assembly}: unreadable result file ({e})")
        return 1

    counts = {"Passed": 0, "Failed": 0, "Skipped": 0}
    other = 0
    failed = []
    # A list, not a set: one test can appear once per fixture argument.
    for suite in root.iter("test-suite"):
        if suite.get("type") != "Assembly":
            continue
        if suite.get("name") != assembly + ".dll":
            continue
        for case in suite.iter("test-case"):
            result = case.get("result", "")
            if result in counts:
                counts[result] += 1
            else:
                other += 1
            if result != "Passed":
                failed.append(f"{result or 'no result'}: {case.get('fullname')}")

    print(
        f"{assembly}: {counts['Passed']} passed, {counts['Failed']} failed, "
        f"{counts['Skipped']} skipped, {other} other"
    )
    for line in failed:
        print("  " + line)
    if counts["Passed"] + counts["Failed"] == 0:
        print(f"FAIL {assembly}: 0 tests ran")
        return 1
    if counts["Failed"] or other:
        return 1
    if not root.get("result", "").startswith("Passed"):
        print(f"FAIL {assembly}: run result is {root.get('result')!r}")
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
