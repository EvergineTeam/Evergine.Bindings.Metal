"""Prints the tables of RESULTS.md from the CSV files of results/: the mean of the five passes."""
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
FRAME = "Frame5000"

rows = collections.defaultdict(list)
calls = {}
for path in glob.glob(os.path.join(os.path.dirname(os.path.abspath(__file__)), "results", "*.csv")):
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


environments = [(key, name) for key, name in ENVIRONMENTS if value(key, FRAME, "N") is not None]
print("\n### Every call together\n\n| | Calls | A, ns | N, ns | F, ns | A / N | N / F | Slowest ratio A / N |\n|---|---|---|---|---|---|---|---|")
for key, name in environments:
    measured = [c for c in calls if c != FRAME and value(key, c, "N") is not None and (value(key, FRAME, "A") is None or value(key, c, "A") is not None)]
    mean = {i: None if value(key, measured[0], i) is None else statistics.fmean(value(key, c, i) for c in measured) for i in "ANF"}
    pairs = {p: None if mean[p[0]] is None else [value(key, c, p[0]) / value(key, c, p[1]) for c in measured] for p in ("AN", "NF")}
    print(f"| {name} | {len(measured)} | {cell(mean['A'])} | {cell(mean['N'])} | {cell(mean['F'])} | " + " | ".join(
        "-" if pairs[p] is None else f"{statistics.geometric_mean(pairs[p]):.1f}" for p in ("AN", "NF")) + f" | {'-' if pairs['AN'] is None else format(min(pairs['AN']), '.1f')} |")
print("\n### Frame\n\n| | A, ms | N, ms | F, ms | A / N | N / F | A, managed bytes | N, managed bytes |\n|---|---|---|---|---|---|---|---|")
for key, name in environments:
    m = {i: value(key, FRAME, i) for i in "ANF"}
    print(f"| {name} | " + " | ".join(cell(m[i], 2) for i in "ANF") + f" | {ratio(m['A'], m['N'])} | {ratio(m['N'], m['F'])} | {cell(value(key, FRAME, 'A', 'managed_bytes'))} | {cell(value(key, FRAME, 'N', 'managed_bytes'))} |")
for key, name in environments:
    print(f"\n### {name}\n\n| Area | Call | A, mean | A, median | N, mean | N, median | N, p10-p90 | F, mean | A / N | N / F | A, bytes | N, bytes |\n|---|---|---|---|---|---|---|---|---|---|---|---|")
    for call, area in calls.items():
        if call != FRAME and value(key, call, "N") is not None:
            m = {i: value(key, call, i) for i in "ANF"}
            print(f"| {area} | `{call}` | {cell(m['A'])} | {cell(value(key, call, 'A', 'median'))} | {cell(m['N'])} | {cell(value(key, call, 'N', 'median'))} | {cell(value(key, call, 'N', 'p10'))}-{cell(value(key, call, 'N', 'p90'))} | {cell(m['F'])} | {ratio(m['A'], m['N'])} | {ratio(m['N'], m['F'])} | {cell(value(key, call, 'A', 'managed_bytes'))} | {cell(value(key, call, 'N', 'managed_bytes'))} |")
