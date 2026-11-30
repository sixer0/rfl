#!/usr/bin/env bash
# Run the RFL test suites headless on this machine.
#   tools/run-tests.sh              EditMode suite
#   tools/run-tests.sh --playmode   PlayMode suite
# Unity: UNITY_PATH (the editor binary), or the Hub install of the project version.
# Results and log: Logs/tests/. Exit 0 only when tests ran and all passed.
set -u
cd "$(dirname "$0")/.." || exit 1

platform=EditMode
case "${1:-}" in
    "") ;;
    --playmode) platform=PlayMode ;;
    *) echo "usage: tools/run-tests.sh [--playmode]"; exit 2 ;;
esac

# Only the docs CI job sets this. 77 means: nothing ran.
if [ "${RFL_DOCS_ONLY:-}" = "1" ]; then
    echo "skipped: 0 Unity tests run (RFL_DOCS_ONLY=1)"
    exit 77
fi

version=$(sed -n 's/^m_EditorVersion: //p' ProjectSettings/ProjectVersion.txt | tr -d '\r')
if [ -z "$version" ]; then
    echo "FAIL: no Unity version in ProjectSettings/ProjectVersion.txt"
    exit 1
fi
unity="${UNITY_PATH:-/Applications/Unity/Hub/Editor/$version/Unity.app/Contents/MacOS/Unity}"
if [ ! -x "$unity" ]; then
    echo "FAIL: Unity $version not found at $unity; install it or set UNITY_PATH"
    exit 1
fi
# Another editor version rewrites ProjectVersion.txt and packages; allow it only on purpose.
case "$unity" in
    *"/$version/"*) ;;
    *)
        if [ "${RFL_ANY_UNITY:-}" != "1" ]; then
            echo "FAIL: $unity is not Unity $version; set RFL_ANY_UNITY=1 in a throw-away copy"
            exit 1
        fi
        echo "WARNING: not Unity $version; this run is no evidence for that version"
        ;;
esac
if [ -e Temp/UnityLockfile ] && command -v lsof >/dev/null && lsof Temp/UnityLockfile >/dev/null 2>&1; then
    echo "FAIL: the project is open in Unity; close it first"
    exit 1
fi

assembly="RFL.Tests.$platform"
out="Logs/tests"
mkdir -p "$out"
results="$PWD/$out/$platform-results.xml"
log="$PWD/$out/$platform.log"
rm -f "$results" "$log"

echo "Unity project version $version, editor $unity"
graphics=""
[ "$platform" = EditMode ] && graphics="-nographics"
# shellcheck disable=SC2086  # $graphics is empty or one flag
"$unity" -batchmode $graphics -projectPath "$PWD" -runTests \
    -testPlatform "$platform" -assemblyNames "$assembly" \
    -testResults "$results" -logFile "$log"
code=$?

python3 tools/check_test_results.py "$results" "$assembly"
checked=$?
if [ "$code" -ne 0 ] || [ "$checked" -ne 0 ]; then
    [ -f "$log" ] && grep -E 'error CS[0-9]+|No valid Unity Editor license|Scripts have compiler errors' "$log" | sort -u | head -20
    echo "FAIL $assembly: Unity exit $code; log: $log"
    exit 1
fi
echo "ok   $assembly"
