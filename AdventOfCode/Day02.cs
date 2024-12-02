using System.Runtime.CompilerServices;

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
            if (IsSafeLine(line))
            {
                return true;
            }

            return Enumerable.Range(0, line.Length).Any(skipIndex =>
            {
                // Default flow did not succeed; try removing one index
                var duplicate = DuplicateArrayWithoutIndex(line, skipIndex);

                return IsSafeLine(duplicate);
            });
        });
    }

    private static long[] DuplicateArrayWithoutIndex(in long[] line, in int skipIndex)
    {
        var result = new long[line.Length - 1];

        var targetIndex = 0;
        for (var sourceIndex = 0; sourceIndex < line.Length; sourceIndex++)
        {
            if (sourceIndex == skipIndex)
            {
                continue;
            }

            result[targetIndex] = line[sourceIndex];
            targetIndex++;
        }

        return result;
    }

    private static bool IsSafeLine(in long[] line)
    {
        var shouldIncrement = line[1] - line[0] > 0;

        return shouldIncrement
            ? line.Zip(line.Skip(1)).All(ShouldIncrementCheck)
            : line.Zip(line.Skip(1)).All(ShouldDecrementCheck);

        static bool ShouldIncrementCheck((long First, long Second) tuple)
            => IsSafe(true, tuple.First, tuple.Second);

        static bool ShouldDecrementCheck((long First, long Second) tuple)
            => IsSafe(false, tuple.First, tuple.Second);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsSafe(bool shouldIncrement, in double first, in double second)
        => shouldIncrement
            ? InRange(second - first, 1, 3)
            : InRange(second - first, -3, -1);

    private static bool InRange(in double value, in int min, in int max)
        => value >= min && value <= max;

    private static IEnumerable<IEnumerable<long>> ParseInput(string input)
        => input.Split(Environment.NewLine).Select(x => x.Split(" ", StringSplitOptions.RemoveEmptyEntries).AsLongEnum());
}