namespace AdventOfCode;

public class Day02 : BaseDay
{
    private readonly string _input;

    public Day02()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public override ValueTask<string> Solve_1() => new(CalculatePart1(_input).ToString());

    private static long CalculatePart1(string input)
    {
        var parsedInput = ParseInput(input);
        return parsedInput.Count(x =>
        {
            var line = x.ToArray();
            return IsSafeLine(line);
        });
    }

    public override ValueTask<string> Solve_2() => new(CalculatePart2(_input).ToString());

    private static long CalculatePart2(string input)
    {
        var parsedInput = ParseInput(input);
        return parsedInput.Count(x =>
        {
            var line = x.ToArray();

            return Enumerable.Range(-1, line.Length + 1).Any(skipIndex =>
            {
                var duplicate = line.ToList();
                if (skipIndex >= 0)
                {
                    duplicate.RemoveAt(skipIndex);
                }

                return IsSafeLine(duplicate);
            });
        });
    }

    private static bool IsSafeLine(in IEnumerable<long> line)
    {
        var lineArray = line.ToArray();
        var shouldIncrement = lineArray[1] - lineArray[0] > 0;

        return line.Zip(line.Skip(1)).All((tuple => IsSafe(shouldIncrement, tuple.First, tuple.Second) == 0));
    }

    private static int IsSafe(bool shouldIncrement, double First, double Second)
    {
        switch (shouldIncrement)
        {
            case true when Second - First < 0:
            case false when Second - First > 0:
                return 1;
            default:
            {
                var abs = Math.Abs(First - Second);
                return abs is >= 1 and <= 3 ? 0 : 1;
            }
        }
    }

    private static IEnumerable<IEnumerable<long>> ParseInput(string input)
        => input.Split(Environment.NewLine).Select(x => x.Split(" ", StringSplitOptions.RemoveEmptyEntries).AsLongArray());
}