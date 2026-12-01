namespace AdventOfCode2026;

public class day1
{
    
    private static void Solve1()
    {
        string[] lines = File.ReadAllLines("input/input_day1.txt");
        Dictionary<int, int> numCount = new();

        foreach(string line in lines)
        {
            int num = int.Parse(line);
        
            if(!numCount.ContainsKey(num)) numCount.Add(num, 1);
            else numCount[num] += 1;
        }

        var orderedCount = numCount.OrderBy(x => x.Value).TakeLast(3);

        var product = orderedCount.Aggregate(1, (acc, x) => acc * x.Key);

        Console.WriteLine(product);
    }

    private static void Solve2()
    {
        string[] lines = File.ReadAllLines("input/input_day1.txt");
        Dictionary<int, int> numCount = new();

        foreach(string line in lines)
        {
            int num = int.Parse(line);
        
            if(!numCount.ContainsKey(num)) numCount.Add(num, 1);
            else numCount[num] += 1;
        }

        var orderedCount = numCount.OrderBy(x => x.Value).Take(3);

        var product = orderedCount.Aggregate(1, (acc, x) => acc * x.Key);

        Console.WriteLine(product);
    }

    public static void Solve()
    {
        Solve1();
        Solve2();
    }

}