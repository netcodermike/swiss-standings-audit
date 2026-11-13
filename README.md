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

Each game gives white, black and result. Wins are one point and draws half. Buchholz is the sum of opponents’ final points. A remaining tie is sorted by name.

## Verify

Run `python check.py` with Python 3.11 or newer after the build step when applicable. The check verifies the bundled scenario and confirms that an invalid input returns an error.
