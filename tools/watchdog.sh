#!/usr/bin/env bash
# Pipeline watchdog: every commit must keep these checks green.
# Runs on every push and pull request via .github/workflows/ci.yml,
# and locally before pushing: bash tools/watchdog.sh
set -u
cd "$(dirname "$0")/.." || exit 1
fail=0
ok() { printf 'ok   %s\n' "$1"; }
bad() { printf 'FAIL %s\n' "$1"; fail=1; }

# 1. Every relative markdown link resolves from its own directory.
if python3 -I - <<'PY' # -I: a stray .py in the repository cannot replace a module
import re, os, sys
root = os.getcwd()
bad = []
for d in ["", "docs", "art", "story", "apps"]:
    full = os.path.join(root, d)
    if not os.path.isdir(full):
        continue
    for f in sorted(os.listdir(full)):
        if not f.endswith(".md"):
            continue
        path = os.path.join(full, f)
        text = open(path, encoding="utf-8").read()
        for m in re.finditer(r'\[[^\]]*\]\(([^)\s]+)\)', text):
            link = m.group(1)
            if link.startswith(("http://", "https://", "#", "mailto:")):
                continue
            target = os.path.normpath(os.path.join(full, link.split("#")[0]))
            if not os.path.exists(target):
                bad.append(path + ": " + link)
for line in bad:
    print(line)
sys.exit(1 if bad else 0)
PY
then ok "links resolve"; else bad "links resolve"; fi

# 2. Ticket files keep the standard shape: Assignee field and checklist boxes.
for f in art/TICKETS.md story/TICKETS.md apps/TICKETS.md docs/TICKETS.md; do
    if grep -q 'Assignee:' "$f" && grep -q -- '- \[ \]' "$f"; then
        ok "ticket shape $f"
    else
        bad "ticket shape $f"
    fi
done

# 3. Mission pointer exists and is exactly one line.
if [ -f docs/.active-mission ] && [ "$(grep -c . docs/.active-mission)" = "1" ]; then
    ok "active mission set"
else
    bad "active mission set"
fi

# 4. Latest G-SEC verdict is PASS, or CAUTION accepted by the person.
verdicts=$(find docs -path '*08_verification/verdicts.md' | sort | tail -n1)
if [ -n "$verdicts" ]; then
    last=$(grep '^- G-SEC' "$verdicts" | tail -n1)
    case "$last" in
        *'G-SEC PASS'*) ok "latest verdict PASS" ;;
        *'G-SEC CAUTION'*'| accepted:'*) ok "latest verdict CAUTION accepted" ;;
        *) bad "latest verdict ($last)" ;;
    esac
else
    bad "verdicts.md found"
fi

# 5. Core suite. Only the docs CI job may skip them (RFL_DOCS_ONLY=1, exit 77).
if [ ! -x tools/run-tests.sh ]; then
    bad "run-tests.sh missing or not executable"
else
    tools/run-tests.sh
    code=$?
    if [ "$code" -eq 0 ]; then
        ok "run-tests.sh"
    elif [ "$code" -eq 77 ] && [ "${RFL_DOCS_ONLY:-}" = "1" ]; then
        printf 'skip %s\n' "skipped: 0 tests run"
    else
        bad "run-tests.sh (exit $code)"
    fi
fi

# 6, 7 and 8. Files the Git LFS rules cover are committed as LFS pointers, no other binary file
# is committed outside LFS, and no committed file is over 100 MB (ART-013). Reads the index
# and every commit since origin/main, since a pushed file stays public after a later commit
# removes it; needs neither git-lfs nor the contents. CI checks out the full history.
lfs_out=$(python3 -I - <<'PY'
import subprocess
LIMIT = 100_000_000
POINTER = b"version https://git-lfs.github.com/spec/v1\n"
# Binary files kept as plain git files (Budi, PR 29, 7 Dec): the manual, and any timetable
# workbook directly under docs/timeline/ (DN-015 lets Budi push there and rename it) that really
# is an xlsx, which is a zip file.
PLAIN_BINARY = {b"RFL Production Manual 002-GSP-KT-XI-2026 RevA.pdf"}


def plain_binary(path, body):
    if path in PLAIN_BINARY:
        return True
    folder, _, file = path.rpartition(b"/")
    return folder == b"docs/timeline" and file.lower().endswith(b".xlsx") and body.startswith(b"PK\x03\x04")


listing = subprocess.run(["git", "ls-files", "-s", "-z"], capture_output=True, check=True).stdout
blobs = {}  # (path, sha) -> "" when in the tree now, else the commit that added it
for entry in listing.split(b"\0"):
    if entry:
        meta, path = entry.split(b"\t", 1)
        blobs[(path, meta.split()[1])] = ""
base = subprocess.run(["git", "rev-parse", "--verify", "-q", "origin/main"], capture_output=True)
# A shallow clone lacks the older commits of the branch, so they could not be scanned.
shallow = subprocess.run(["git", "rev-parse", "--is-shallow-repository"], capture_output=True).stdout.strip() == b"true"
commits = set()
if base.returncode == 0:
    # One call for the whole branch. -m: a merge is compared with each parent, so a file added only
    # in its resolution is seen. Each commit starts with \x01 and its hash, then its raw diff lines.
    log = subprocess.run(["git", "log", "-m", "--raw", "-z", "--no-renames", "--no-abbrev", "--format=%x01%H",
                          base.stdout.strip() + b"..HEAD"], capture_output=True, check=True).stdout.split(b"\0")
    commit, i = "", 0
    while i < len(log):
        field = log[i].lstrip(b"\n")
        if field.startswith(b"\x01"):
            commit = field[1:8].decode()
            commits.add(commit)
        elif field.startswith(b":"):
            meta, path = field.split(), log[i + 1]
            i += 1
            if meta[4] != b"D" and meta[1] != b"160000":
                blobs.setdefault((path, meta[3]), commit)
        i += 1
paths = {path for path, _ in blobs}
attrs = subprocess.run(["git", "check-attr", "-z", "--stdin", "filter"], input=b"\0".join(paths) + b"\0",
                       capture_output=True, check=True).stdout.split(b"\0")
lfs = {attrs[i] for i in range(0, len(attrs) - 2, 3) if attrs[i + 2] == b"lfs"}
cat = subprocess.Popen(["git", "cat-file", "--batch"], stdin=subprocess.PIPE, stdout=subprocess.PIPE)
not_pointer, too_big, binary, malformed, missing = [], [], [], [], []
for (path, sha), commit in blobs.items():
    cat.stdin.write(sha + b"\n")
    cat.stdin.flush()
    header = cat.stdout.readline().split()
    # Escape control characters: a crafted name must not write its own line into the CI log.
    name = "".join(ch if ch.isprintable() else f"\\x{ord(ch):02x}" for ch in path.decode("utf-8", "replace"))
    name += f" (commit {commit}, removed later)" if commit else ""
    if header[1] == b"missing":  # a shallow or partial clone: the file cannot be checked, so fail
        missing.append(name)
        continue
    kind, size = header[1], int(header[2])
    body = cat.stdout.read(size)
    cat.stdout.read(1)
    if kind != b"blob":
        continue
    if body.startswith(POINTER) and size < 1024:
        sizes = [l[5:] for l in body.split(b"\n") if l.startswith(b"size ")]
        if len(sizes) != 1 or not sizes[0].isdigit():
            malformed.append(name)
            continue
        size = int(sizes[0])
    elif path in lfs and size > 0:  # git-lfs leaves an empty file empty, so it is no pointer
        not_pointer.append(name)
    elif b"\0" in body[:8000] and not plain_binary(path, body):  # git's own test for binary
        binary.append(name)
    if size > LIMIT:
        too_big.append(f"{name} ({size:,} bytes)")
cat.stdin.close()
cat.wait()
for name in not_pointer:
    print("  not an LFS pointer: " + name)
for name in malformed:
    print("  malformed LFS pointer: " + name)
for name in binary:
    print("  binary outside LFS: " + name)
for name in too_big:
    print("  over 100 MB: " + name)
for name in missing:
    print("  not in this clone, so not checked: " + name)
if base.returncode != 0:
    print("  origin/main not found: run git fetch origin")
if shallow:
    print("  shallow clone, older commits not scanned: run git fetch --unshallow origin")
print("history=" + ("ok" if base.returncode == 0 and not missing and not shallow else "bad") + f" commits={len(commits)}")
print("pointers=" + ("bad" if not_pointer or malformed else "ok") + " binary=" + ("bad" if binary else "ok")
      + " size=" + ("bad" if too_big else "ok"))
PY
)
printf '%s\n' "$lfs_out" | grep '^  '
case "$lfs_out" in
    *'history=ok'*) ok "branch commits scanned since origin/main" ;;
    *) bad "branch commits scanned since origin/main" ;;
esac
case "$lfs_out" in
    *'pointers=ok'*) ok "LFS files committed as pointers" ;;
    *) bad "LFS files committed as pointers" ;;
esac
case "$lfs_out" in
    *'binary=ok'*) ok "no binary file outside LFS" ;;
    *) bad "no binary file outside LFS" ;;
esac
case "$lfs_out" in
    *'size=ok'*) ok "no file over 100 MB" ;;
    *) bad "no file over 100 MB" ;;
esac

exit $fail
