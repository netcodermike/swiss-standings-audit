# Swiss Standings Audit

Calculate Swiss tournament scores and Buchholz tie-breaks from completed games.

![Sample run from Swiss Standings Audit](docs/demo.webp)

## Run

Install .NET 8 SDK and runtime. Run these commands from the repository root.

```sh
dotnet build --nologo
dotnet bin/Debug/net8.0/App.dll sample.json
```

Replace `sample.json` with a JSON file following the same structure. The app prints a JSON report to standard output.

Each game gives white, black and result. Surrounding whitespace is ignored when matching player names. Names remain case-sensitive. Wins are one point and draws half. Buchholz is the sum of opponents’ final points. Players with equal points and Buchholz share a place, such as 1, 1, 3. Rows within a tie still sort by name. Each row also shows the number of completed games.

## Verify

Run `python check.py` with Python 3.11 or newer after the build step when applicable. The check verifies the bundled scenario and confirms that an invalid input returns an error.
