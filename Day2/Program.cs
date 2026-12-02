var input = File.ReadAllText(@"Input.txt");
List<char> wayPointPattern =
[
    'r',
    'o',
    'y',
    'g',
    'b',
    'v'
];
Part1();
Part2();
void Part1()
{
    CalculateSteps(input.ToList()); // 3400
}

void Part2()
{
    var inputArray = input.ToList();
    var sortorder = "rvbgyo";

    inputArray.Sort((a, b) =>
    {
        var indexA = sortorder.IndexOf(a);
        var indexB = sortorder.IndexOf(b);
        if (indexA < 0) indexA = int.MaxValue;
        if (indexB < 0) indexB = int.MaxValue;
        return indexA.CompareTo(indexB);
    });
    //Console.WriteLine(string.Join("", inputArray));
    CalculateSteps(inputArray); // 5599
}

void CalculateSteps(List<char> list)
{
    var totalSteps = 0;
    var currentIndex = 0;
    foreach (var waypoint in list)
    {
        var index = wayPointPattern.IndexOf(waypoint);
        var steps = index > currentIndex ? index - currentIndex : wayPointPattern.Count - currentIndex + index;
        totalSteps += steps;
        //Console.WriteLine($"robot travels {steps} steps to next {waypoint} waypoint");
        currentIndex = index;
    }

    Console.WriteLine($"Total steps: {totalSteps}"); 
}