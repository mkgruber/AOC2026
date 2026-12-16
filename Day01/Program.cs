//Part 1

var lines = File.ReadAllLines("/home/capy/DEV/AOC2026/day01.input").Select(y => Convert.ToInt32(y));

var grouped = lines.GroupBy(y => y).OrderByDescending(y => y.Count()).Take(3);

var result = grouped.Select(y => y.Key).Aggregate((x, y) => x * y);

System.Console.WriteLine($"Part 1: {result}");


//Part 2

grouped = lines.GroupBy(y => y).OrderBy(y => y.Count()).Take(3);

result = grouped.Select(y => y.Key).Aggregate((x, y) => x * y);

System.Console.WriteLine($"Part 2: {result}");
