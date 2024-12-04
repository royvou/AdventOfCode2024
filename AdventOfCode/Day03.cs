using System.Text.RegularExpressions;

namespace AdventOfCode;

public class Day03 : BaseDay
{
    private readonly string _input;

    public Day03()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public override ValueTask<string> Solve_1() => new(CalculatePart1(_input).ToString());

    private static long CalculatePart1(string input)
    {
        var parsedInput = ParseInput(input);
        return Regex.Matches(parsedInput, @"mul\((?<A>\d*),(?<B>\d*)\)").Select(x => x.Groups["A"].ValueSpan.AsLong() * x.Groups["B"].ValueSpan.AsLong()).Sum();
    }


    public override ValueTask<string> Solve_2() => new(CalculatePart2(_input).ToString());

    private static long CalculatePart2(string input)
    {
        var parsedInput = ParseInput(input);


        return 0l;
    }

    private static string ParseInput(string input)
        => input;
}