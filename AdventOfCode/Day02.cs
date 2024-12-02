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

            var inc = (line[1] - line[0]) > 0;

            var result = line.Zip(line.Skip(1)).All((tuple =>
            {
                switch (inc)
                {
                    case true when tuple.Second - tuple.First < 0:
                    case false when tuple.Second - tuple.First > 0:
                        return false;
                    default:
                    {
                        var abs = Math.Abs(tuple.First - tuple.Second);
                        return abs is >= 1 and <= 3;
                    }
                }
            }));
            return result;
        });
    }


    public override ValueTask<string> Solve_2() => new(CalculatePart2(_input).ToString());

    private static long CalculatePart2(string input)
    {
        return 0l;
    }

    private static IEnumerable<IEnumerable<long>> ParseInput(string input)
        => input.Split(Environment.NewLine).Select(x => x.Split(" ", StringSplitOptions.RemoveEmptyEntries).AsLongArray());
}