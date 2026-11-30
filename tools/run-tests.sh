#!/usr/bin/env bash
# Run the RFL test suites headless.
#   tools/run-tests.sh              core suite, .NET, no Unity (Linux, Mac, Windows)
#   tools/run-tests.sh --editmode   Unity EditMode suite
#   tools/run-tests.sh --playmode   Unity PlayMode suite
# Unity: UNITY_PATH (the editor binary), or the Hub install of the project version.
# Results and logs: Logs/tests/. Exit 0 only when tests ran and all passed.
set -u
cd "$(dirname "$0")/.." || exit 1

mode=core
case "${1:-}" in
    "") ;;
    --editmode) mode=EditMode ;;
    --playmode) mode=PlayMode ;;
    *) echo "usage: tools/run-tests.sh [--editmode|--playmode]"; exit 2 ;;
esac

# Only the docs CI job sets this. 77 means: nothing ran.
if [ "${RFL_DOCS_ONLY:-}" = "1" ]; then
    echo "skipped: 0 tests run (RFL_DOCS_ONLY=1)"
    exit 77
fi

python=$(command -v python3 || command -v python) || { echo "FAIL: python not found"; exit 1; }
out="Logs/tests"
mkdir -p "$out"
out=$(cd "$out" && pwd)

check() { "$python" -I tools/check_test_results.py "$@"; }

if [ "$mode" = core ]; then
    command -v dotnet >/dev/null || { echo "FAIL: .NET SDK not found"; exit 1; }
    # Build files elsewhere in the tree could replace or filter the run unseen.
    stray=$(find . \( -name Library -o -name Temp -o -name Logs -o -name .git -o -path ./tools/core_tests \) -prune -o \
        \( -iname 'Directory.*.props' -o -iname 'Directory.*.targets' -o -iname 'Directory.*.rsp' \
        -o -iname 'nuget.config' -o -iname 'global.json' -o -iname '*.runsettings' -o -iname 'MSBuild.rsp' \) -print)
    if [ -n "$stray" ]; then
        echo "FAIL core suite: build files outside tools/core_tests:"
        echo "$stray"
        exit 1
    fi
    # Links first: nothing is deleted through one.
    for dir in tools tools/core_tests tools/core_tests/sim tools/core_tests/data tools/core_tests/tests; do
        if [ -L "$dir" ] || [ ! -d "$dir" ]; then
            echo "FAIL core suite: $dir is a link or missing"
            exit 1
        fi
    done
    # One core run at a time: the generated folders and the result file are shared.
    lock="$out/core.lock"
    if ! mkdir "$lock" 2>/dev/null; then
        echo "FAIL core suite: another run is active; if none is, delete $lock"
        exit 1
    fi
    trap 'rmdir "$lock" 2>/dev/null' EXIT
    trap 'exit 130' INT TERM
    # Only these files may build the suite; generated folders are made fresh every time.
    rm -rf tools/core_tests/sim/obj tools/core_tests/sim/bin tools/core_tests/data/obj \
        tools/core_tests/data/bin tools/core_tests/tests/obj tools/core_tests/tests/bin
    expected="tools/core_tests/.gitignore
tools/core_tests/data/RFL.Data.csproj
tools/core_tests/data/packages.lock.json
tools/core_tests/nuget.config
tools/core_tests/sim/RFL.Sim.csproj
tools/core_tests/sim/packages.lock.json
tools/core_tests/tests/RFL.Tests.EditMode.csproj
tools/core_tests/tests/RepositoryRoot.cs
tools/core_tests/tests/packages.lock.json"
    found=$(find tools/core_tests ! -type d ! -name .DS_Store | LC_ALL=C sort)
    if [ "$found" != "$expected" ]; then
        echo "FAIL core suite: tools/core_tests holds other files than expected:"
        printf '%s\n' "$expected" > "$out/core-expected.txt"
        printf '%s\n' "$found" | diff "$out/core-expected.txt" - || true
        exit 1
    fi
    links=$(find tools/core_tests -type l; find minimum_tests.txt -type l 2>/dev/null)
    if [ -n "$links" ]; then
        echo "FAIL core suite: links are not allowed here:"
        echo "$links"
        exit 1
    fi
    minimum=$(tr -d ' \r\n' < minimum_tests.txt)
    case "$minimum" in ""|*[!0-9]*) echo "FAIL: minimum_tests.txt"; exit 1 ;; esac
    results="$out/core-results.trx"
    rm -f "$results"
    unset VSTestTestCaseFilter VSTestListTests
    echo "core suite, .NET SDK $(dotnet --version)"
    dotnet test tools/core_tests/tests/RFL.Tests.EditMode.csproj --nologo -v quiet -noAutoResponse \
        -p:ImportDirectoryBuildProps=false -p:ImportDirectoryBuildTargets=false \
        -p:ImportDirectoryPackagesProps=false -p:VSTestTestCaseFilter= \
        -p:RestoreLockedMode=true -p:RestoreConfigFile="$PWD/tools/core_tests/nuget.config" \
        --logger "trx;LogFileName=core-results.trx" --results-directory "$out"
    code=$?
    check "$results" RFL.Tests.EditMode "$minimum"
    checked=$?
    if [ "$code" -ne 0 ] || [ "$checked" -ne 0 ]; then
        echo "FAIL core suite: dotnet test exit $code"
        exit 1
    fi
    echo "ok   core suite"
    exit 0
fi

version=$(sed -n 's/^m_EditorVersion: //p' ProjectSettings/ProjectVersion.txt | tr -d '\r')
if ! printf '%s\n' "$version" | grep -Eqx '[0-9]+\.[0-9]+\.[0-9]+[abfp][0-9]+'; then
    echo "FAIL: no valid Unity version in ProjectSettings/ProjectVersion.txt"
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

assembly="RFL.Tests.$mode"
results="$out/$mode-results.xml"
log="$out/$mode.log"
rm -f "$results" "$log"
echo "Unity project version $version, editor $unity"
graphics=""
[ "$mode" = EditMode ] && graphics="-nographics"
# shellcheck disable=SC2086  # $graphics is empty or one flag
"$unity" -batchmode $graphics -projectPath "$PWD" -runTests \
    -testPlatform "$mode" -assemblyNames "$assembly" \
    -testResults "$results" -logFile "$log"
code=$?
check "$results" "$assembly"
checked=$?
if [ "$code" -ne 0 ] || [ "$checked" -ne 0 ]; then
    [ -f "$log" ] && grep -E 'error CS[0-9]+|No valid Unity Editor license|Scripts have compiler errors' "$log" | sort -u | head -20
    echo "FAIL $assembly: Unity exit $code; log: $log"
    exit 1
fi
echo "ok   $assembly"
