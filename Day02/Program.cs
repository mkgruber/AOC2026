//Part 1

var instructions = File.ReadAllLines("/home/capy/DEV/AOC2026/day02.input").First();

var waypoints = "roygbv";
var waypointIndex = 0;
var totalDistance = 0;

foreach (var instruction in instructions)
{
    var found = false;
    while (!found)
    {
        var index = waypoints.IndexOf(instruction, waypointIndex + 1);

        if (index == -1)
        {
            totalDistance += waypoints.Length - waypointIndex - 1;
            waypointIndex = -1;
        }
        else
        {
            totalDistance += index - waypointIndex;
            waypointIndex = index;
            found = true;
        }
    }
}

System.Console.WriteLine($"Part 1: {totalDistance}");


//Part 2
var groups = instructions.GroupBy(y => y);
groups = groups.OrderBy(x => x.Key == 'r' ? 1 :
                             x.Key == 'v' ? 2 :
                             x.Key == 'b' ? 3 :
                             x.Key == 'g' ? 4 :
                             x.Key == 'y' ? 5 :
                             x.Key == 'o' ? 6 : 7);

totalDistance = 0;
var prevIndex = 0;
foreach (var group in groups)
{
    var currIndex = waypoints.IndexOf(group.Key);
    totalDistance += prevIndex == currIndex ? 6 : prevIndex > currIndex ? 6 - prevIndex + currIndex : currIndex - prevIndex;
    prevIndex = currIndex;
    totalDistance += (group.Count() - 1) * 6;
}


System.Console.WriteLine($"Part 2: {totalDistance}");
