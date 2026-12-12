from pathlib import Path
import json
import subprocess
import sys
from tempfile import TemporaryDirectory

root = Path(__file__).resolve().parent
spec = json.loads((root / "check.json").read_text(encoding="utf-8"))
command = [sys.executable if item == "{python}" else item for item in spec["command"]]
result = subprocess.run([*command, "sample.json"], cwd=root, check=True, capture_output=True, text=True)
report = json.loads(result.stdout)
assert all(report[key] == value for key, value in spec["expected"].items()), report
invalid = subprocess.run([*command, "check.json"], cwd=root, capture_output=True, text=True)
assert invalid.returncode == 2 and invalid.stderr, "Malformed input was accepted"

with TemporaryDirectory() as folder:
    fixture = Path(folder) / "tournament.json"
    data = {"players": ["Ada", "Bob", "Cam"], "games": [[" Ada ", "Bob", "1/2-1/2"]]}
    fixture.write_text(json.dumps(data), encoding="utf-8")
    output = subprocess.run([*command, str(fixture)], cwd=root, check=True, capture_output=True, text=True)
    standings = json.loads(output.stdout)["standings"]
    assert [row["name"] for row in standings] == ["Ada", "Bob", "Cam"]
    assert [row["place"] for row in standings] == [1, 1, 3]
    assert [row["gamesPlayed"] for row in standings] == [1, 1, 0]

    data["players"].append(" Ada ")
    fixture.write_text(json.dumps(data), encoding="utf-8")
    invalid = subprocess.run([*command, str(fixture)], cwd=root, capture_output=True, text=True)
    assert invalid.returncode == 2 and "unique player names" in invalid.stderr

print("Sample, shared places, normalized names and invalid input checks passed.")
