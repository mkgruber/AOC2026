internal class Program
{
    private static void Main(string[] args)
    {
        var buttonLine = File.ReadAllLines("/home/capy/DEV/AOC2026/day05.input").First();

        var actionsStr = buttonLine.Split(" ").ToList().Select(x => x.Replace("[", string.Empty).Replace("]", string.Empty)).ToList();
        var numberHist = new List<short>();

        //Part 1
        for (var i = 0; i < actionsStr.Count; i++)
        {
            var number1 = PressButton(0, actionsStr[i]);
            numberHist.Add(number1);
            for (var j = 0; j < actionsStr.Count; j++)
            {
                var number2 = PressButton(number1, actionsStr[j]);
                numberHist.Add(number2);
                for (var k = 0; k < actionsStr.Count; k++)
                {
                    var number3 = PressButton(number2, actionsStr[k]);
                    numberHist.Add(number3);
                }
            }
        }
        Console.WriteLine($"Part 1: {numberHist.Distinct().Aggregate((x, y) => (short) (x + y))}");

        //Part 2
        var numberHashSet = new HashSet<short>();
        var actionsStrArr = actionsStr.ToArray();
        PressButtonsUntilLimit(actionsStrArr, 0, numberHashSet);
        Console.WriteLine($"Part 2: {numberHashSet.ToList().Select(x => (int) x).Sum()}");
    }

    private static void PressButtonsUntilLimit(string[] actions, short number, HashSet<short> numberHashSet)
    {
        foreach (var action in actions)
        {
            var next = PressButtonPart2(number, action, out var hitLimit);
            if (hitLimit)
                continue;
            if (!numberHashSet.Add(next))
                continue;
            PressButtonsUntilLimit(actions, next, numberHashSet);
        }
    }

    private static short PressButton(short number, string action)
    {
        if (short.TryParse(action, out var addition))
        {
            number = number == 0 ? addition : Convert.ToInt16(string.Concat(number, addition));
        }
        else if (action[0] == '*')
        {
            var multiplier = Convert.ToInt16(action.Substring(1));
            number *= multiplier;
        }
        else if (action[0] == '/')
        {
            var divisor = Convert.ToInt16(action.Substring(1));
            number /= divisor;
        }
        else if (action.Contains("->"))
        {
            var replace = action.Split("->");
            number = Convert.ToInt16(number.ToString().Replace(replace[0], replace[1]));
        }
        else if (action == "oct")
        {
            number = Convert.ToInt16(Convert.ToString(number, 8));
        }
        else if (action == "bksp")
        {
            number /= 10;
        }
        else
            throw new NotImplementedException($"Action {action} not implemented!");

        return number;
    }

    private static short PressButtonPart2(short number, string action, out bool hitLimit)
    {
        var numberAtStart = number;
        var numInt32 = (int) number;
        hitLimit = false;
        if (action == "1" || action == "2" || action == "3" || action == "4" || action == "5" || action == "6" || action == "7" || action == "8" || action == "9")
        {
            numInt32 = number == 0 ? Convert.ToInt32(action) : Convert.ToInt32(string.Concat(number, action));
        }
        else if (action[0] == '*')
        {
            var multiplier = Convert.ToInt32(action.Substring(1));
            numInt32 *= multiplier;
        }
        else if (action[0] == '/')
        {
            var divisor = Convert.ToInt32(action.Substring(1));
            numInt32 /= divisor;
        }
        else if (action.Contains("->"))
        {
            var replace = action.Split("->");
            numInt32 = Convert.ToInt32(number.ToString().Replace(replace[0], replace[1]));
        }
        else if (action == "oct")
        {
            numInt32 = Convert.ToInt32(Convert.ToString(number, 8));
        }
        else if (action == "bksp")
        {
            numInt32 /= 10;
        }
        else
            throw new NotImplementedException($"Action {action} not implemented!");

        if (numInt32 > 9999 || numInt32 == numberAtStart)
        {
            hitLimit = true;
            return numberAtStart;
        }

        return (short) numInt32;
    }
}


