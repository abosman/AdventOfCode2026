var input = File.ReadAllLines(@"Input.txt");
var dict = new Dictionary<int, int>();
foreach (var s in input)
{
    var value = int.Parse(s);
    var count = dict.GetValueOrDefault(value, 0);
    dict[value] = count + 1;
}

Part1();
Part2();
void Part1()
{
    
    // get the 3 most common numbers
    var mostCommon = dict.OrderByDescending(kvp => kvp.Value).Take(3).ToList();
    CalculateResult(mostCommon); // 16309368
}

void Part2()
{
    // get the 3 least common numbers
    var leastCommon = dict.OrderBy(kvp => kvp.Value).Take(3).ToList();
    CalculateResult(leastCommon); // 60294190
}

void CalculateResult(List<KeyValuePair<int, int>> list)
{
    // print the numbers and their counts
    foreach (var kvp in list)
    {
        Console.WriteLine($"Number: {kvp.Key}, Count: {kvp.Value}");
    }
    var result = list[0].Key * list[1].Key * list[2].Key;
    Console.WriteLine($"Result: {result}");
}
