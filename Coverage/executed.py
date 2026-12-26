"""Lists the messages that the tests have sent, from the coverage report of a test run.

Usage: python Coverage/executed.py <coverage.cobertura.xml> <output.json> <where it ran>
"""
import json
import pathlib
import re
import sys
import xml.etree.ElementTree as ElementTree

root = pathlib.Path(__file__).parent.parent / "Evergine.Bindings.Metal"
sources = {path.name: path.read_text(encoding="utf-8").splitlines() for path in root.rglob("*.cs") if "obj" not in path.parts}
selectors = {}
for name, lines in sources.items():
    for line in lines:
        if field := re.search(r'nint (\S+) = ObjC\.Selector\("([^"]+)"u8\)', line):
            selectors[name[:-3], field[1]] = field[2]

classes, functions, constants = {}, set(), set()
for file in ElementTree.parse(sys.argv[1]).iter("class"):
    name = re.split(r"[\\/]", file.get("filename"))[-1]
    for number in {int(line.get("number")) for line in file.iter("line") if int(line.get("hits")) > 0}:
        code = sources[name][number - 1] if name in sources and number <= len(sources[name]) else ""
        statics = set(re.findall(r"Sel\.Class, (?:\w+\.)?Sel\.(\S+?)[,)]", code))
        for owner, field in re.findall(r"(?:(\w+)\.)?Sel\.(@?\w+)", code):
            owner = owner or name[:-3]
            if (owner, field) in selectors:
                classes.setdefault(owner, set()).add(("+" if field in statics else "-") + selectors[owner, field])
        functions.update(re.findall(r"Native\.(\w+)\(", code))
        constants.update(re.findall(r'ObjC\.Constant<\w+>\("(\w+)"\)', code))

result = {"where": sys.argv[3], "classes": {name: sorted(classes[name]) for name in sorted(classes)}, "functions": sorted(functions), "constants": sorted(constants)}
pathlib.Path(sys.argv[2]).write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8", newline="\n")
print(f"{sum(map(len, classes.values()))} methods of {len(classes)} classes, {len(functions)} functions, {len(constants)} constants")
