//Part 1

var lines = File.ReadAllLines("/home/capy/DEV/AOC2026/day03.input");
var squares = 0;

for (var i = 0; i < lines.Count() - 1; i++)
{
    for (var j = 0; j < lines[i].Length - 1; j++)
    {
        if (lines[i][j] == '#')
        {
            for (var k = j + 1; k < lines[i].Length; k++)
            {
                if (lines[i][k] == '#')//potential square
                {
                    var setoff = k - j;

                    if (i + setoff < lines.Count())
                    {
                        if (lines[i + setoff][j + setoff] == '#' && lines[i + setoff][j] == '#')
                            squares++;
                    }
                }
            }
        }
    }
}

System.Console.WriteLine($"Part 1: {squares}");


//Part 2
for (var i = 0; i < lines.Count() - 1; i++)
{
    for (var j = 0; j < lines[i].Length - 1; j++)
    {
        if (lines[i][j] == '#')
        {
            for (var k = i + 1; k < lines.Count(); k++)
            {
                for (var l = j + 1; l < lines[i].Length; l++)
                {
                    if (lines[k][l] == '#')//potential square
                    {
                        var setoffRow = k - i;
                        var setoffCol = l - j;

                        var (thirdPointRow, thirdPointCol) = (i + setoffCol, j - setoffRow);
                        var (fourthPointRow, fourthPointCol) = (i + setoffCol + setoffRow, j + setoffCol - setoffRow);

                        if (fourthPointRow < lines.Count() && thirdPointRow < lines.Count()
                            && thirdPointCol >= 0 && fourthPointCol >= 0)
                        {
                            if (lines[thirdPointRow][thirdPointCol] == '#'
                            && lines[fourthPointRow][fourthPointCol] == '#')
                                squares++;
                        }
                    }
                }
            }
        }
    }
}


System.Console.WriteLine($"Part 2: {squares}");
