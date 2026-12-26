"""Prints the tables of RESULTS.md from the CSV files of results/design/: the median of the five passes."""
import collections
import csv
import glob
import os
import statistics

ENVIRONMENTS = [
    ("mac-net10.0", "macOS, .NET 10"), ("mac-net11.0", "macOS, .NET 11"),
    ("console-net10.0", "macOS, .NET 10, no bundle"), ("console-net11.0", "macOS, .NET 11, no bundle"),
    ("console-net10.0-aot", "macOS, .NET 10 NativeAOT"), ("console-net11.0-aot", "macOS, .NET 11 NativeAOT"),
    ("iphone15-net10.0", "iPhone 15, .NET 10"), ("iphone17-net10.0", "iPhone 17, .NET 10"),
    ("iphone12-net11.0", "iPhone 12, .NET 11"), ("iphone15-net11.0", "iPhone 15, .NET 11"), ("iphone17-net11.0", "iPhone 17, .NET 11"),
]
root = os.path.join(os.path.dirname(os.path.abspath(__file__)), "results", "design")
values = collections.defaultdict(list)
for path in glob.glob(os.path.join(root, "*.csv")):
    with open(path, encoding="utf-8-sig") as file:
        for row in csv.DictReader(line for line in file if line.strip() and not line.startswith("#")):
            values[os.path.basename(path)[:-4], row["operation"], row["id"]].append(float(row["median"]))
for operation, digits in (("Frame5000", 2), ("SetVertexBuffer", 0), ("Length", 0)):
    print(f"\n### {operation}\n\n| | A | C | D | E | F | G | A / C | C / F |\n|---|---|---|---|---|---|---|---|---|")
    for key, name in ENVIRONMENTS:
        m = {i: statistics.median(values[key, operation, i]) if values[key, operation, i] else None for i in "ACDEFG"}
        cells = ["-" if m[i] is None else f"{m[i]:.{digits}f}" for i in "ACDEFG"]
        print(f"| {name} | " + " | ".join(cells) + f" | {'-' if m['A'] is None else format(m['A'] / m['C'], '.1f')} | {m['C'] / m['F']:.1f} |")
