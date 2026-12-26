#!/usr/bin/env python3
"""Rebuilds data/spyware.tsv from Echap's stalkerware indicators (CC BY 4.0)."""
import csv, io, os, re, urllib.request

BASE = "https://raw.githubusercontent.com/AssoEchap/stalkerware-indicators/master/"
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "data", "spyware.tsv")


def get(name):
    return urllib.request.urlopen(BASE + name, timeout=60).read().decode("utf-8")


rows = {}
for block in re.split(r"(?m)^- name: ", get("ioc.yaml"))[1:]:
    family = block.split("\n", 1)[0].strip()
    found = re.search(r"(?m)^  packages:\n((?:  - .*\n)+)", block)
    for line in (found.group(1).splitlines() if found else []):
        package = line[4:].strip().strip("'\"")
        if re.fullmatch(r"[A-Za-z0-9_.]+", package):
            rows[("P", package)] = family
for row in csv.DictReader(io.StringIO(get("samples.csv"))):
    digest = row["SHA256"].strip().lower()
    if re.fullmatch(r"[0-9a-f]{64}", digest):
        rows[("H", digest)] = row["App"].strip()

with open(OUT, "w", encoding="utf-8", newline="\n") as f:
    f.write("# Source: https://github.com/AssoEchap/stalkerware-indicators (CC BY 4.0)\n")
    for (kind, key), name in sorted(rows.items()):
        f.write(f"{kind}\t{key}\t{name}\n")
print(sum(k == "P" for k, _ in rows), "packages,", sum(k == "H" for k, _ in rows), "hashes")
