#!/usr/bin/env python3
"""Asset licence register lint, PROVENANCE.md SHA-256 verifier, and attribution-list generator.

Fails (exit 1) when:
  - A git-tracked art, audio, heightmap, vector, animation, video, or font file under
    packages/ has no entry in the register Data/AssetLicenses/*.json.
  - Any package under packages/ is missing PROVENANCE.md, has tracked files absent from
    PROVENANCE.md, has stale PROVENANCE.md rows, or has SHA-256 checksum mismatches
    (supports both hydrated files and Git LFS pointer files).

Stale register entries (matching no tracked file) are warnings only. Stdlib only.

Usage:
  python3 ci/asset_licence_lint.py                      lint the git-tracked tree
  python3 ci/asset_licence_lint.py --credits-md OUT.md  also write the attribution list
  python3 ci/asset_licence_lint.py --credits-json OUT.json
  python3 ci/asset_licence_lint.py --credits-all ...    list every record, not only those
                                                        that require attribution
Exit codes: 0 clean, 1 unregistered asset(s) or provenance failure(s), 2 malformed register or git failure.
"""
import argparse
import datetime
import hashlib
import json
import os
import re
import subprocess
import sys

CHECKED_EXTENSIONS = frozenset(
    ".fbx .obj .blend .glb .gltf "  # models
    ".png .jpg .jpeg .tga .psd .exr .tif .tiff .hdr .svg "  # textures & vector UI
    ".raw "  # heightmaps
    ".wav .ogg .mp3 .aiff .flac "  # audio
    ".anim .controller "  # animation
    ".mp4 .webm "  # video
    ".ttf .otf".split()  # fonts
)
PACKAGES_ROOT = "packages/"
EXCLUDED_PREFIXES = ("packages/Tests/",)
EXCLUDED_FOLDER_SEGMENT = "/Editor/"
REGISTER_DIR = "Data/AssetLicenses"
LICENCE_VERSION = 1
REQUIRED_STRING_FIELDS = ("asset", "source", "license", "aiToolUsed", "date")
REQUIRED_BOOL_FIELDS = ("attributionRequired", "commercialUseOk")

LFS_POINTER_HEADER = b"version https://git-lfs.github.com/spec/v1\n"
LFS_OID_RE = re.compile(r"^oid sha256:([0-9a-f]{64})$", re.MULTILINE)
PROVENANCE_ROW_RE = re.compile(r"^\|\s*`([^`]+)`\s*\|\s*`([0-9a-fA-F]{64})`\s*\|")


class RegisterError(Exception):
    """The register is malformed; the lint cannot give a trustworthy answer."""


def is_checked_asset(path):
    """True when a tracked path is a shipped art/audio/heightmap/font/animation/video asset."""
    if not path.startswith(PACKAGES_ROOT):
        return False
    if path.startswith(EXCLUDED_PREFIXES) or EXCLUDED_FOLDER_SEGMENT in path:
        return False
    dot = path.rfind(".")
    slash = path.rfind("/")
    if dot <= slash:
        return False
    return path[dot:].lower() in CHECKED_EXTENSIONS


def entry_matches(entry_asset, path):
    """An entry is an exact path, or a folder prefix ending in '/'."""
    if entry_asset.endswith("/"):
        return path.startswith(entry_asset)
    return path == entry_asset


def validate_record(record, where):
    if not isinstance(record, dict):
        raise RegisterError("%s: record is not an object" % where)
    for name in REQUIRED_STRING_FIELDS:
        value = record.get(name)
        if not isinstance(value, str) or not value.strip():
            raise RegisterError("%s: field '%s' must be a non-empty string" % (where, name))
    for name in REQUIRED_BOOL_FIELDS:
        if not isinstance(record.get(name), bool):
            raise RegisterError("%s: field '%s' must be true or false" % (where, name))
    asset = record["asset"]
    if "\\" in asset or asset.startswith("/") or ".." in asset.split("/"):
        raise RegisterError("%s: asset '%s' must be a repo-relative path with '/' separators" % (where, asset))
    if not asset.startswith(PACKAGES_ROOT):
        raise RegisterError("%s: asset '%s' must start with '%s'" % (where, asset, PACKAGES_ROOT))
    try:
        datetime.date.fromisoformat(record["date"])
    except ValueError:
        raise RegisterError("%s: date '%s' must be YYYY-MM-DD" % (where, record["date"]))
    if record["attributionRequired"]:
        credit = record.get("attribution")
        if not isinstance(credit, str) or not credit.strip():
            raise RegisterError("%s: attributionRequired is true, so 'attribution' (the credit text) is required" % where)
    for name in ("attribution", "url"):
        if name in record and not isinstance(record[name], str):
            raise RegisterError("%s: optional field '%s' must be a string" % (where, name))


def load_register(register_dir):
    """Read every *.json (except *.schema.json) in register_dir; return a list of records
    with an added '_file' key."""
    records = []
    if not os.path.isdir(register_dir):
        return records
    for name in sorted(os.listdir(register_dir)):
        if not name.lower().endswith(".json") or name.lower().endswith(".schema.json"):
            continue
        full = os.path.join(register_dir, name)
        try:
            with open(full, "r", encoding="utf-8") as handle:
                doc = json.load(handle)
        except (OSError, ValueError) as exc:
            raise RegisterError("%s: cannot read as JSON (%s)" % (name, exc))
        if not isinstance(doc, dict) or doc.get("licenseVersion") != LICENCE_VERSION:
            raise RegisterError("%s: expected an object with licenseVersion %d" % (name, LICENCE_VERSION))
        recs = doc.get("records")
        if not isinstance(recs, list):
            raise RegisterError("%s: 'records' must be an array" % name)
        for index, record in enumerate(recs):
            validate_record(record, "%s records[%d]" % (name, index))
            copy = dict(record)
            copy["_file"] = name
            records.append(copy)
    return records


def lint(tracked_files, records):
    """Return (checked, unregistered, warnings). checked/unregistered are sorted path lists."""
    checked = sorted(p for p in tracked_files if is_checked_asset(p))
    unregistered = [p for p in checked if not any(entry_matches(r["asset"], p) for r in records)]
    warnings = []
    seen = {}
    for r in records:
        asset = r["asset"]
        if not any(entry_matches(asset, p) for p in tracked_files):
            hint = ""
            if not asset.endswith("/") and any(p.startswith(asset + "/") for p in tracked_files):
                hint = " (it names a folder: add a trailing '/')"
            warnings.append("stale entry '%s' in %s matches no tracked file%s" % (asset, r["_file"], hint))
        if asset in seen:
            warnings.append("duplicate entry '%s' in %s and %s" % (asset, seen[asset], r["_file"]))
        seen.setdefault(asset, r["_file"])
        if not r["commercialUseOk"]:
            warnings.append("entry '%s' in %s has commercialUseOk=false" % (asset, r["_file"]))
    return checked, unregistered, warnings


def file_sha256(abs_path):
    """Compute SHA-256 of a file, transparently reading the OID hash from Git LFS pointer files."""
    with open(abs_path, "rb") as handle:
        head = handle.read(256)
        if head.startswith(LFS_POINTER_HEADER):
            text = (head + handle.read()).decode("utf-8", errors="replace")
            match = LFS_OID_RE.search(text)
            if match:
                return match.group(1).lower()
        handle.seek(0)
        digest = hashlib.sha256()
        for chunk in iter(lambda: handle.read(65536), b""):
            digest.update(chunk)
        return digest.hexdigest().lower()


def parse_provenance_checksums(prov_abs_path):
    """Parse markdown table rows `| `rel/path` | `<sha256>` |` from PROVENANCE.md."""
    entries = {}
    duplicates = []
    with open(prov_abs_path, "r", encoding="utf-8") as handle:
        for line in handle:
            match = PROVENANCE_ROW_RE.match(line.strip())
            if not match:
                continue
            rel_path, sha = match.group(1), match.group(2).lower()
            if rel_path in entries:
                duplicates.append(rel_path)
            entries[rel_path] = sha
    return entries, duplicates


def verify_provenance(repo_root, tracked_files):
    """Verify PROVENANCE.md exists and SHA-256 hashes match for every package under packages/.

    Returns (packages_checked, hashes_verified, errors).
    """
    packages = sorted({
        p.split("/")[1]
        for p in tracked_files
        if p.startswith(PACKAGES_ROOT) and len(p.split("/")) >= 3
    })
    errors = []
    hashes_verified = 0

    for pkg in packages:
        pkg_prefix = "%s%s/" % (PACKAGES_ROOT, pkg)
        prov_rel = pkg_prefix + "PROVENANCE.md"
        prov_abs = os.path.join(repo_root, prov_rel)

        if prov_rel not in tracked_files or not os.path.isfile(prov_abs):
            errors.append("missing PROVENANCE.md for package '%s' (%s)" % (pkg, prov_rel))
            continue

        entries, duplicates = parse_provenance_checksums(prov_abs)
        for dup in duplicates:
            errors.append("%s: duplicate SHA-256 row for '%s'" % (prov_rel, dup))
        if not entries:
            errors.append("%s: no SHA-256 checksum rows found" % prov_rel)
            continue

        pkg_tracked_rels = sorted(
            p[len(pkg_prefix):]
            for p in tracked_files
            if p.startswith(pkg_prefix) and p != prov_rel
        )

        for rel in pkg_tracked_rels:
            if rel not in entries:
                errors.append("%s: missing SHA-256 entry for tracked file '%s'" % (prov_rel, rel))

        for rel, expected_sha in sorted(entries.items()):
            if rel not in pkg_tracked_rels:
                errors.append("%s: stale SHA-256 entry '%s' matches no tracked file" % (prov_rel, rel))
                continue
            full_path = os.path.join(repo_root, pkg_prefix + rel)
            if not os.path.isfile(full_path):
                errors.append("%s: tracked file missing on disk '%s'" % (prov_rel, pkg_prefix + rel))
                continue
            actual_sha = file_sha256(full_path)
            if actual_sha != expected_sha:
                errors.append(
                    "%s: SHA-256 mismatch for '%s' (expected %s, got %s)"
                    % (prov_rel, rel, expected_sha, actual_sha)
                )
            else:
                hashes_verified += 1

    return packages, hashes_verified, errors


def git_tracked_files(repo_root):
    try:
        out = subprocess.run(
            ["git", "-C", repo_root, "ls-files", "-z"], check=True, stdout=subprocess.PIPE
        ).stdout
    except (OSError, subprocess.CalledProcessError) as exc:
        raise RegisterError("git ls-files failed: %s" % exc)
    return [p for p in out.decode("utf-8").split("\0") if p]


def credits_records(records, include_all):
    chosen = [r for r in records if include_all or r["attributionRequired"]]
    return sorted(chosen, key=lambda r: (r["asset"], r["_file"]))


def credits_markdown(records, include_all=False):
    lines = ["# Asset credits", "",
             "Generated from Data/AssetLicenses/*.json by ci/asset_licence_lint.py. Do not edit by hand.", ""]
    chosen = credits_records(records, include_all)
    if not chosen:
        lines.append("The register is empty." if include_all else "No asset in the register requires attribution.")
        lines.append("")
        return "\n".join(lines)
    for r in chosen:
        credit = r.get("attribution", "").strip() or "(no attribution required)"
        lines.append("- **%s**: %s" % (r["asset"], credit))
        detail = "source: %s; licence: %s" % (r["source"], r["license"])
        if r.get("url"):
            detail += "; " + r["url"]
        lines.append("  - " + detail)
    lines.append("")
    return "\n".join(lines)


def credits_json(records, include_all=False):
    chosen = [{k: v for k, v in r.items() if k != "_file"} for r in credits_records(records, include_all)]
    return json.dumps({"licenseVersion": LICENCE_VERSION, "credits": chosen}, indent=2, ensure_ascii=False) + "\n"


def _annotate(level, message):
    if os.environ.get("GITHUB_ACTIONS") == "true":
        print("::%s::%s" % (level, message))


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__.split("\n")[0])
    parser.add_argument("--repo-root", default=os.path.join(os.path.dirname(os.path.abspath(__file__)), ".."))
    parser.add_argument("--credits-md", metavar="PATH")
    parser.add_argument("--credits-json", metavar="PATH")
    parser.add_argument("--credits-all", action="store_true",
                        help="list every record, not only those requiring attribution")
    args = parser.parse_args(argv)
    root = os.path.abspath(args.repo_root)

    try:
        records = load_register(os.path.join(root, REGISTER_DIR))
        tracked = git_tracked_files(root)
    except RegisterError as exc:
        print("ERROR: %s" % exc)
        _annotate("error", str(exc))
        return 2

    checked, unregistered, warnings = lint(tracked, records)
    packages, hashes_verified, provenance_errors = verify_provenance(root, tracked)

    if args.credits_md:
        with open(args.credits_md, "w", encoding="utf-8", newline="\n") as handle:
            handle.write(credits_markdown(records, args.credits_all))
    if args.credits_json:
        with open(args.credits_json, "w", encoding="utf-8", newline="\n") as handle:
            handle.write(credits_json(records, args.credits_all))

    for w in warnings:
        print("WARNING: " + w)
        _annotate("warning", w)
    for p in unregistered:
        print("UNREGISTERED: " + p)
        _annotate("error", "unregistered asset (add a record under %s): %s" % (REGISTER_DIR, p))
    for err in provenance_errors:
        print("PROVENANCE ERROR: " + err)
        _annotate("error", err)

    print(
        "asset licence lint: %d package(s), %d checked asset file(s), %d provenance hash(es) verified, "
        "%d unregistered, %d provenance error(s), %d warning(s), %d register record(s)"
        % (
            len(packages),
            len(checked),
            hashes_verified,
            len(unregistered),
            len(provenance_errors),
            len(warnings),
            len(records),
        )
    )
    return 1 if (unregistered or provenance_errors) else 0


if __name__ == "__main__":
    sys.exit(main())
