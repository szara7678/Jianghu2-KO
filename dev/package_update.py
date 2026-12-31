"""Make a cumulative drag-and-drop translation update from two complete patch ZIPs.

Usage: python dev/package_update.py BASE.zip TARGET.zip OUTPUT.zip
Use the oldest compatible Korean patch as BASE, on the same Steam game build.
When a plugin or another dependency changes, build and review a new baseline.
"""
from argparse import ArgumentParser
from hashlib import sha256
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED

DB = "下一站江湖Ⅱ_Data/StreamingAssets/DB/db2.txt"
TEXT = "BepInEx/Translation/ko/Text/JianghuKO.txt"
PAYLOAD = (DB, TEXT)


def verify(z):
    names = z.namelist()
    if len(set(n.casefold() for n in names)) != len(names) or z.testzip():
        raise ValueError("Corrupt or ambiguous input ZIP")
    for name in PAYLOAD:
        if z.getinfo(name).file_size == 0:
            raise ValueError("Empty file: " + name)


def structure(data):
    lines = iter(data.decode("utf-8-sig").split("\n"))
    for table, index in (("stringlang", 1), ("local_text_string", 2)):
        name, count = next(lines).split("|")
        if name != table:
            raise ValueError("Unexpected DB table: " + name)
        yield name, count
        for _ in range(int(count)):
            fields = next(lines).split("#")
            if len(fields) != 4:
                raise ValueError("Malformed DB row")
            del fields[index]
            yield fields
    if list(lines) != [""]:
        raise ValueError("Unexpected DB ending")


def main():
    parser = ArgumentParser(description=__doc__)
    for name in ("base", "target", "output"):
        parser.add_argument(name, type=Path)
    args = parser.parse_args()
    with ZipFile(args.base) as old, ZipFile(args.target) as new:
        verify(old)
        verify(new)
        runtime = set(old.namelist()) | set(new.namelist())
        for name in runtime.difference(PAYLOAD, {"KO_README.txt"}):
            if name not in old.namelist() or name not in new.namelist() or old.read(name) != new.read(name):
                raise ValueError("Additional runtime change requires review: " + name)
        for a, b in zip(structure(old.read(DB)), structure(new.read(DB)), strict=True):
            if a != b:
                raise ValueError("DB schema, IDs, or non-text fields changed")
        data = {name: new.read(name) for name in PAYLOAD}
    with ZipFile(args.output, "x", ZIP_DEFLATED, compresslevel=6) as out:
        for name, body in data.items():
            out.writestr(name, body)
    with ZipFile(args.output) as out:
        verify(out)
        if tuple(out.namelist()) != PAYLOAD or any(out.read(k) != v for k, v in data.items()):
            raise ValueError("Package verification failed")
    print(sha256(args.output.read_bytes()).hexdigest(), args.output)


if __name__ == "__main__":
    main()
