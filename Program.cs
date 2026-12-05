using AdventOfCode2026;

const string usage = """
    dotnet run -- new <day>
    dotnet run -- run <day> [--part 1|2] [--sample | --input <path>]
    """;

if (args.Length == 0 || args is ["--help"] or ["-h"])
{
    Console.WriteLine(usage);
    return 0;
}

if (args.Length < 2 || !int.TryParse(args[1], out int day) || day is < 1 or > 25)
    return Error($"Choose a day from 1 to 25.\n{usage}");

string name = $"Day{day:00}";
string fileName = $"day{day:00}";

try
{
    if (args is ["new", _])
    {
        Directory.CreateDirectory("Days");
        Directory.CreateDirectory("inputs");
        string path = Path.Combine("Days", $"{name}.cs");
        using var stream = new FileStream(path, FileMode.CreateNew);
        using var writer = new StreamWriter(stream);
        writer.WriteLine($$"""
            namespace AdventOfCode2026.Days;

            internal sealed class {{name}} : IPuzzle
            {
                public object Part1(string input) => throw new NotImplementedException();

                public object Part2(string input) => throw new NotImplementedException();
            }
            """);
        Console.WriteLine($"Created {path}");
        return 0;
    }

    if (args[0] != "run")
        return Error(usage);

    int? part = null;
    string? inputPath = null;
    for (int i = 2; i < args.Length; i++)
    {
        switch (args[i])
        {
            case "--part" when part is null && i + 1 < args.Length && args[i + 1] is "1" or "2":
                part = int.Parse(args[++i]);
                break;
            case "--sample" when inputPath is null:
                inputPath = Path.Combine("inputs", $"{fileName}.sample.txt");
                break;
            case "--input" when inputPath is null && i + 1 < args.Length &&
                !string.IsNullOrWhiteSpace(args[i + 1]) && !args[i + 1].StartsWith("--"):
                inputPath = args[++i];
                break;
            default:
                return Error($"Invalid or repeated option: {args[i]}\n{usage}");
        }
    }

    Type? puzzleType = typeof(IPuzzle).Assembly.GetType($"AdventOfCode2026.Days.{name}");
    if (puzzleType is null || !typeof(IPuzzle).IsAssignableFrom(puzzleType))
        return Error($"No solution for day {day}. Run 'dotnet run -- new {day}' to create one.");

    inputPath ??= Path.Combine("inputs", $"{fileName}.txt");
    string input = File.ReadAllText(inputPath);
    bool unfinished = false;
    foreach (int selectedPart in part is int singlePart ? new[] { singlePart } : new[] { 1, 2 })
    {
        var puzzle = (IPuzzle)Activator.CreateInstance(puzzleType)!;
        try
        {
            object answer = selectedPart == 1 ? puzzle.Part1(input) : puzzle.Part2(input);
            Console.WriteLine($"Part {selectedPart}: {answer}");
        }
        catch (NotImplementedException)
        {
            Console.Error.WriteLine($"Part {selectedPart} is unfinished.");
            unfinished = true;
        }
    }

    return unfinished ? 1 : 0;
}
catch (IOException ex)
{
    return Error(ex.Message);
}
catch (UnauthorizedAccessException ex)
{
    return Error(ex.Message);
}

static int Error(string message)
{
    Console.Error.WriteLine(message);
    return 1;
}
