"""Writes CALLS.md and the tables of RESULTS.md from the CSV files of results/, with the average of the five passes.

The ratios come from the medians, because an interruption of the machine moves the means."""
import collections
import csv
import glob
import os
import statistics

ROOT = os.path.dirname(os.path.abspath(__file__))
ENVIRONMENTS = [
    ("mac-net10.0", "macOS, .NET 10"), ("mac-net11.0", "macOS, .NET 11"),
    ("console-net10.0", "macOS, .NET 10, no bundle"), ("console-net11.0", "macOS, .NET 11, no bundle"),
    ("console-net10.0-aot", "macOS, .NET 10 NativeAOT"), ("console-net11.0-aot", "macOS, .NET 11 NativeAOT"),
    ("iphone15-net10.0", "iPhone 15, .NET 10"), ("iphone15-ios26-net10.0", "iPhone 15 with iOS 26, .NET 10"), ("iphone17-net10.0", "iPhone 17, .NET 10"),
    ("iphone12-net11.0", "iPhone 12, .NET 11"), ("iphone15-net11.0", "iPhone 15, .NET 11"), ("iphone17-net11.0", "iPhone 17, .NET 11"),
]
FRAME = "Frame5000"

rows = collections.defaultdict(list)
calls = {}
for path in glob.glob(os.path.join(ROOT, "results", "*.csv")):
    with open(path, encoding="utf-8-sig") as file:
        for row in csv.DictReader(line for line in file if line.strip() and not line.startswith("#")):
            calls[row["call"]] = row["area"]
            rows[os.path.basename(path)[:-4], row["call"], row["id"]].append(row)


def value(environment, call, variant, column="mean"):
    found = rows[environment, call, variant]
    return statistics.fmean(float(row[column]) for row in found) if found else None


def cell(number, digits=0):
    return "-" if number is None else f"{number:,.{digits}f}"


def ratio(a, b):
    return "-" if a is None or b is None else f"{a / b:.1f}"


tables = []
environments = [(key, name) for key, name in ENVIRONMENTS if value(key, FRAME, "N") is not None]
for title, areas in (("Every call", None), ("Only the calls of an encoder: Render, Compute, Blit and Metal 4", ("Render", "Compute", "Blit", "Metal 4"))):
    tables.append(f"\n## {title}\n\n| | Calls | A, mean ns | N, mean ns | F, mean ns | A / N | Worst A / N | N / F | Worst N / F |\n|---|---|---|---|---|---|---|---|---|")
    for key, name in environments:
        shared = "ANF" if value(key, FRAME, "A") is not None else "NF"
        measured = [c for c, area in calls.items() if c != FRAME and (areas is None or area in areas) and all(value(key, c, i) is not None for i in shared)]
        cells = [cell(statistics.fmean(value(key, c, i) for c in measured)) if i in shared else "-" for i in "ANF"]
        for a, b, worst in (("A", "N", min), ("N", "F", max)):
            ratios = {c: value(key, c, a, "median") / value(key, c, b, "median") for c in measured} if a in shared else None
            cells += ["-", "-"] if ratios is None else [f"{statistics.geometric_mean(ratios.values()):.1f}", f"{worst(ratios.values()):.1f} (`{worst(ratios, key=ratios.get)}`)"]
        tables.append(f"| {name} | {len(measured)} | " + " | ".join(cells) + " |")
areas = list(dict.fromkeys(area for call, area in calls.items() if call != FRAME))
tables.append("\n## Mean by area\n\nA against N, in nanoseconds.\n\n| | " + " | ".join(areas) + " |\n|---|" + "---|" * len(areas))
for key, name in environments:
    if value(key, FRAME, "A") is not None:
        measured = {area: [c for c in calls if calls[c] == area and value(key, c, "A") is not None] for area in areas}
        tables.append(f"| {name} | " + " | ".join(" / ".join(cell(statistics.fmean(value(key, c, i) for c in found)) for i in "AN") if found else "-" for found in measured.values()) + " |")
tables.append("\n## A frame of 5,000 draws\n\n| | A, mean ms | A, median | N, mean ms | N, median | F, mean ms | F, median | A / N | N / F | A, managed bytes | N, managed bytes |\n|---|---|---|---|---|---|---|---|---|---|---|")
for key, name in environments:
    m = {i: value(key, FRAME, i, "median") for i in "ANF"}
    tables.append(f"| {name} | " + " | ".join(f"{cell(value(key, FRAME, i), 2)} | {cell(m[i], 2)}" for i in "ANF") + f" | {ratio(m['A'], m['N'])} | {ratio(m['N'], m['F'])} | {cell(value(key, FRAME, 'A', 'managed_bytes'))} | {cell(value(key, FRAME, 'N', 'managed_bytes'))} |")
lines = ["# Every call, one by one\n\nNanoseconds, including what Metal does. Written by `summarize.py`; what each column is, in [RESULTS.md](RESULTS.md)."]
for key, name in environments:
    lines.append(f"\n## {name}\n\n| Area | Call | A, mean | A, median | N, mean | N, median | N, p10-p90 | F, mean | F, median | A / N | N / F | A, bytes | N, bytes |\n|---|---|---|---|---|---|---|---|---|---|---|---|---|")
    for call, area in calls.items():
        if call != FRAME and value(key, call, "N") is not None:
            m = {i: value(key, call, i, "median") for i in "ANF"}
            lines.append(f"| {area} | `{call}` | " + " | ".join([cell(value(key, call, "A")), cell(m["A"]), cell(value(key, call, "N")), cell(m["N"]), f"{cell(value(key, call, 'N', 'p10'))}-{cell(value(key, call, 'N', 'p90'))}", cell(value(key, call, "F")), cell(m["F"]), ratio(m["A"], m["N"]), ratio(m["N"], m["F"]), cell(value(key, call, "A", "managed_bytes")), cell(value(key, call, "N", "managed_bytes"))]) + " |")
with open(os.path.join(ROOT, "CALLS.md"), "w", encoding="utf-8", newline="\n") as file:
    file.write("\n".join(lines) + "\n")
path = os.path.join(ROOT, "RESULTS.md")
with open(path, encoding="utf-8") as file:
    before, rest = file.read().split("<!-- tables -->")
    after = rest.split("<!-- end of the tables -->")[1]
with open(path, "w", encoding="utf-8", newline="\n") as file:
    file.write(before + "<!-- tables -->\n" + "\n".join(tables) + "\n\n<!-- end of the tables -->" + after)
