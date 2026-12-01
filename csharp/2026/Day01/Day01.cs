namespace AdventOfCode2026.Day01;

public class Day01
{
    // https://adventofcode.com/2026/day/1
    private readonly AdventSession _session = new(2026, 01, "Dusty Shed");

    [OneTimeSetUp]
    public void SetUp() => _session.PrintHeading();

    [TestCase("Sample.txt", 186_276)]
    [TestCase("Puzzle Input.txt", 11_420_235)]
    public async Task Part1(string inputFile, int expected)
    {
        var input = await _session.Start(inputFile);

        var answer = ParseInput(input)
            .GroupBy(x => x)
            .Select(x => (Id: x.Key, Count: x.Count()))
            .OrderByDescending(x => x.Count)
            .Take(3)
            .Select(x => x.Id)
            .Aggregate((x, acc) => x * acc);

        _session.PrintAnswer(1, answer);
        answer.ShouldBe(expected);
    }

    [TestCase("Sample.txt", 193_050)]
    [TestCase("Puzzle Input.txt", 54_025_476)]
    public async Task Part2(string inputFile, int expected)
    {
        var input = await _session.Start(inputFile);

        var answer = ParseInput(input)
            .GroupBy(x => x)
            .Select(x => (Id: x.Key, Count: x.Count()))
            .OrderBy(x => x.Count)
            .Take(3)
            .Select(x => x.Id)
            .Aggregate((x, acc) => x * acc);

        _session.PrintAnswer(2, answer);
        answer.ShouldBe(expected);
    }

    private static IReadOnlyCollection<int> ParseInput(string input) => [.. input.Split("\n").Select(int.Parse)];
}
