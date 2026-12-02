namespace AdventOfCode2026.Day02;

public class Day02
{
    // https://adventofcode.com/2026/day/2
    private readonly AdventSession _session = new(2026, 02, "Fulminating Farmland");

    [OneTimeSetUp]
    public void SetUp() => _session.PrintHeading();

    [TestCase("Sample.txt", 11)]
    [TestCase("Sample2.txt", 30)]
    [TestCase("Sample3.txt", 35)]
    [TestCase("Puzzle Input.txt", 3660)]
    public async Task Part1(string inputFile, int expected)
    {
        var input = await _session.Start(inputFile);
        var program = ParseInput(input);
        var answer = RunProgram(program);

        _session.PrintAnswer(1, answer);
        answer.ShouldBe(expected);
    }

    [TestCase("Sample4.txt", 33)]
    [TestCase("Sample5.txt", 55)]
    [TestCase("Sample6.txt", 103)]
    [TestCase("Puzzle Input.txt", 6067)]
    public async Task Part2(string inputFile, int expected)
    {
        var input = await _session.Start(inputFile);
        var program = ParseInput(input);
        var instructionCounts = program.GroupBy(x => x).ToDictionary(g => g.Key, g => g.Count());

        List<Waypoint> waypointsInDistanceOrder =
        [
            Waypoint.R,
            Waypoint.V,
            Waypoint.B,
            Waypoint.G,
            Waypoint.Y,
            Waypoint.O
        ];

        var rearrangedProgram = waypointsInDistanceOrder
            .Where(instructionCounts.ContainsKey)
            .Aggregate(
                new List<Waypoint>(),
                (current, waypoint) =>
                [
                    .. current,
                    .. Enumerable.Repeat(waypoint, instructionCounts[waypoint])
                ]);

        var answer = RunProgram(rearrangedProgram);

        _session.PrintAnswer(2, answer);
        answer.ShouldBe(expected);
    }

    private static IReadOnlyCollection<Waypoint> ParseInput(string input) =>
    [
        .. input.ToCharArray().Select(x => Enum.Parse<Waypoint>(x.ToString().ToUpperInvariant()))
    ];

    private static int RunProgram(IReadOnlyCollection<Waypoint> program)
    {
        var answer = 0;
        var current = Waypoint.R;

        foreach (var move in program)
        {
            answer += GetDistance(current, move);
            current = move;
        }

        return answer;
    }

    private static int GetDistance(Waypoint start, Waypoint end)
    {
        if  (start < end)
        {
            return end - start;
        }

        return end + Enum.GetNames<Waypoint>().Length - start;
    }

    private enum Waypoint
    {
        R, O, Y, G, B, V
    }
}
