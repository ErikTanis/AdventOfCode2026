namespace AdventOfCode2026;

public class day1
{
    
    private static void Solve1()
    {
        var product = File.ReadAllLines("input/input_day1.txt")
            .Select(int.Parse)
            .GroupBy(num => num)
            .OrderBy(g => g.Count())
            .TakeLast(3)
            .Aggregate(1, (acc, g) => acc * g.Key);

        Console.WriteLine(product);
    }

    private static void Solve2()
    {
        var product = File.ReadAllLines("input/input_day1.txt")
            .Select(int.Parse)
            .GroupBy(num => num)
            .OrderBy(g => g.Count())
            .Take(3)
            .Aggregate(1, (acc, g) => acc * g.Key);

        Console.WriteLine(product);
    }

    public static void Solve()
    {
        Solve1();
        Solve2();
    }

}