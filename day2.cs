using System.ComponentModel;

namespace AdventOfCode2026;

public class day2
{
    
    private static int getDistance(char a, char b)
    {
        if(a == b) return 6;
        string pattern = "roygbv";
        int distance = (6 - (pattern.IndexOf(a) - pattern.IndexOf(b))) % 6;
        return distance;
    }

    private static void Solve1()
    {
        char[] instructions = ['r', ..File.ReadAllText("input/input_day2.txt").ToCharArray()];
        var totalDistance = instructions
            .Zip(instructions.Skip(1), getDistance)
            .Sum();
        Console.WriteLine(totalDistance);
    }

    private static void Solve2()
    {
        
    }

    public static void Solve()
    {
        Solve1();
        Solve2();
    }

}