//Part 1
var lines = File.ReadAllLines("/home/capy/DEV/AOC2026/day04.input");
var sum = 0;

// lines = @"rgbrgbrgbr
// ?rv
// o??v???y
// ??bg?v??
// ??b?????
// ???".Split("\n");

foreach (var line in lines)
{
    var smallest = int.MaxValue;

    for (var k = 0; k < line.Length; k++)
    {
        var pattern = new List<char>();

        for (var i = k; i < line.Length; i++)
        {
            var patternFound = false;
            pattern.Add(line[i]);
            var patternDuplicate = new List<char>(pattern);

            for (var j = 0; j < line.Length; j++)
            {
                if (patternDuplicate[j % pattern.Count] == '?' && line[j] != '?')
                    patternDuplicate[j % pattern.Count] = line[j];

                if (line[j] != patternDuplicate[j % pattern.Count] && line[j] != '?')
                    break; //pattern incorrect

                if (j == line.Length - 1)
                    patternFound = true;
            }

            if (patternFound)
            {
                smallest = pattern.Count < smallest ? pattern.Count : smallest;
                break;
            }
        }
    }

    sum += smallest;
}

System.Console.WriteLine($"Part 1: {sum}");


//Part 2

var joinedLine = string.Join(string.Empty, lines);

var smallest2 = int.MaxValue;

for (var k = 0; k < joinedLine.Length; k++)
{
    var pattern = new List<char>();

    for (var i = k; i < joinedLine.Length; i++)
    {
        var patternFound = false;
        pattern.Add(joinedLine[i]);
        var patternDuplicate = new List<char>(pattern);

        for (var j = 0; j < joinedLine.Length; j++)
        {
            if (patternDuplicate[j % pattern.Count] == '?' && joinedLine[j] != '?')
                patternDuplicate[j % pattern.Count] = joinedLine[j];

            if (joinedLine[j] != patternDuplicate[j % pattern.Count] && joinedLine[j] != '?')
                break; //pattern incorrect

            if (j == joinedLine.Length - 1)
                patternFound = true;
        }

        if (patternFound)
        {
            smallest2 = pattern.Count < smallest2 ? pattern.Count : smallest2;
            break;
        }
    }
}

System.Console.WriteLine($"Part 2: {smallest2}");
