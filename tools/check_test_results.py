#!/usr/bin/env python3
"""Decide whether one test run passed, from its result file (Unity XML or TRX).

A run passes only when the file exists, at least one test ran, and every test
passed. Skipped, ignored and inconclusive tests fail the run: exit codes hide them.
"""
import sys
import xml.etree.ElementTree as ET


def local(tag):
    return tag.rsplit("}", 1)[-1]


def outcomes(root, assembly):
    """(outcome, name) for every test of the assembly."""
    if local(root.tag) == "TestRun":
        return [
            (e.get("outcome", ""), e.get("testName", ""))
            for e in root.iter()
            if local(e.tag) == "UnitTestResult"
        ]
    found = []
    for suite in root.iter("test-suite"):
        if suite.get("type") == "Assembly" and suite.get("name") == assembly + ".dll":
            for case in suite.iter("test-case"):
                found.append((case.get("result", ""), case.get("fullname", "")))
    return found


def main() -> int:
    if len(sys.argv) not in (3, 4):
        print("usage: check_test_results.py <result file> <assembly name> [minimum]")
        return 2
    path, assembly = sys.argv[1], sys.argv[2]
    minimum = int(sys.argv[3]) if len(sys.argv) == 4 else 1
    try:
        root = ET.parse(path).getroot()
    except FileNotFoundError:
        print(f"FAIL {assembly}: no result file (compile error or nothing ran)")
        return 1
    except ET.ParseError as e:
        print(f"FAIL {assembly}: unreadable result file ({e})")
        return 1

    tests = outcomes(root, assembly)
    bad = [t for t in tests if t[0] != "Passed"]
    failed = sum(1 for t in bad if t[0] == "Failed")
    print(
        f"{assembly}: {len(tests) - len(bad)} passed, {failed} failed, "
        f"{len(bad) - failed} skipped or other"
    )
    for outcome, name in bad:
        print(f"  {outcome or 'no result'}: {name}")
    if not tests:
        print(f"FAIL {assembly}: 0 tests ran")
        return 1
    if len(tests) < minimum:
        print(f"FAIL {assembly}: {len(tests)} tests ran, at least {minimum} expected")
        return 1
    return 1 if bad else 0


if __name__ == "__main__":
    sys.exit(main())
