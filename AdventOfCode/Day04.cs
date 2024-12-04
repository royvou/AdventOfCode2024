namespace AdventOfCode;

public class Day04 : BaseDay
{
    private readonly string _input;

    public Day04()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public override ValueTask<string> Solve_1() => new(CalculatePart1(_input).ToString());


    private static readonly char[] CharsToFind = "xmas".ToUpper().ToCharArray();

    private static readonly HashSet<(int X, int Y)> Directions = new HashSet<(int X, int Y)>()
    {
        (-1, -1),
        (-1, 0),
        (-1, 1),

        (0, -1),
        (0, 0),
        (0, 1),

        (1, -1),
        (1, 0),
        (1, 1)
    };

    private static long CalculatePart1(string input)
    {
        var parsedInput = ParseInput(input);

        var upperBound0 = parsedInput.GetUpperBound(0);
        var upperBound1 = parsedInput.GetUpperBound(1);

        var result = 0l;
        for (int y = 0; y <= upperBound1; y++)
        {
            for (int x = 0; x <= upperBound0; x++)
            {
                if (parsedInput[x, y] != CharsToFind[0])
                {
                    continue;
                }

                foreach (var (xAdd, yAdd) in Directions)
                {
                    var newPos = (X: x, Y: y);
                    for (int chartoFindIndex = 1; chartoFindIndex < CharsToFind.Length; chartoFindIndex++)
                    {
                        newPos = (X: newPos.X + xAdd, Y: newPos.Y + yAdd);


                        if (!(
                                newPos.X >= 0 && newPos.X <= upperBound0 &&
                                newPos.Y >= 0 && newPos.Y <= upperBound1))
                        {
                            // Stop counting; out of bounds
                            break;
                        }

                        if (parsedInput[newPos.X, newPos.Y] != CharsToFind[chartoFindIndex])
                        {
                            // Continue counting
                            break;
                        }

                        // We can add score 
                        if (chartoFindIndex == CharsToFind.Length - 1)
                        {
                            result += 1;
                            break;
                        }
                    }
                }
            }
        }

        return result;
    }


    public override ValueTask<string> Solve_2() => new(CalculatePart2(_input).ToString());

    private static long CalculatePart2(string input)
    {
        var parsedInput = ParseInput(input);


        return 0l;
    }

    private static char[,] ParseInput(string input)
    {
        var lines = input.Split(Environment.NewLine);
        var multiArray = new char[lines[0].Length, lines.Length];
        for (var y = 0; y < lines.Length; y++)
        {
            var currentLine = lines[y];
            for (var x = 0; x < currentLine.Length; x++)
            {
                var c = currentLine[x];
                multiArray[x, y] = c;
            }
        }

        return multiArray;
    }
}