using System.Text.Json;

try
{
    if (args.Length != 1) throw new ArgumentException("Pass one JSON input file");
    using var data = JsonDocument.Parse(File.ReadAllText(args[0]));
    Console.WriteLine(JsonSerializer.Serialize(Analyze(data.RootElement)));
    return 0;
}
catch (Exception error) when (error is IOException or JsonException or FormatException
                               or ArgumentException or InvalidOperationException
                               or KeyNotFoundException or OverflowException)
{
    Console.Error.WriteLine(error.Message);
    return 2;
}

static object Analyze(JsonElement input)
{
    var players = input.GetProperty("players").EnumerateArray().Select(ReadName).ToArray();
    if (players.Length == 0 || players.Any(string.IsNullOrEmpty) || players.Distinct(StringComparer.Ordinal).Count() != players.Length)
        throw new ArgumentException("Expected unique player names");
    var points = players.ToDictionary(player => player, _ => 0m);
    var opponents = players.ToDictionary(player => player, _ => new List<string>());
    foreach (var game in input.GetProperty("games").EnumerateArray())
    {
        if (game.GetArrayLength() != 3) throw new ArgumentException("Expected a three-field result");
        var white = ReadName(game[0]);
        var black = ReadName(game[1]);
        if (white == black || !points.ContainsKey(white) || !points.ContainsKey(black))
            throw new ArgumentException("Invalid pairing");
        var score = game[2].GetString() switch
        {
            "1-0" => 1m, "0-1" => 0m, "1/2-1/2" => .5m,
            _ => throw new ArgumentException("Invalid result")
        };
        points[white] += score;
        points[black] += 1 - score;
        opponents[white].Add(black);
        opponents[black].Add(white);
    }
    var sorted = players.Select(name => new {
            name, points = points[name], buchholz = opponents[name].Sum(opponent => points[opponent]),
            gamesPlayed = opponents[name].Count
        })
        .OrderByDescending(row => row.points).ThenByDescending(row => row.buchholz)
        .ThenBy(row => row.name, StringComparer.Ordinal).ToArray();
    var place = 1;
    var standings = sorted.Select((row, index) =>
    {
        if (index > 0 && (row.points != sorted[index - 1].points || row.buchholz != sorted[index - 1].buchholz))
            place = index + 1;
        return new { row.name, row.points, row.buchholz, place, row.gamesPlayed };
    }).ToArray();
    return new { leader = standings[0].name, count = standings.Length, standings };
}

static string ReadName(JsonElement value) => value.GetString()?.Trim() ?? "";
