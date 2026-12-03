namespace AdventOfCode2026;

public class day3
{
    private record Coordinate(int x, int y);

    private static IEnumerable<int> AllIndexesOf(string text, char target)
    {
        int index = text.IndexOf(target);
        while (index != -1)
        {
            yield return index;
            index = text.IndexOf(target, index + 1);
        }
    }

    private static void Solve1()
    {
        string[] lines = File.ReadAllLines("input/input_day3.txt");

        List<(Coordinate, Coordinate, Coordinate, Coordinate)> squares = new();

        for(int i = 0; i < lines.Length; i++)
        {
            int[] trees = AllIndexesOf(lines[i], '#').ToArray();
         
            // Get every pair of trees in current line
            List<(int, int)> pairs = trees
                .SelectMany((first, index) => trees
                    .Skip(index + 1)
                    .Select(second => (first, second)))
                .ToList();
            
            // Check for each pair if other corners are trees as well
            foreach(var pair in pairs)
            {
                int distance = Math.Abs(pair.Item2 - pair.Item1);
                if(lines.Length > i + distance)
                {
                    if(lines[i + distance][pair.Item1] == '#' && lines[i + distance][pair.Item2] == '#')
                    {
                        Coordinate a = new(i, pair.Item1);
                        Coordinate b = new(i, pair.Item2);
                        Coordinate c = new(i + distance, pair.Item1);
                        Coordinate d = new(i + distance, pair.Item2);
                        squares.Add((a, b, c, d));
                    }
                }
            }

        }

        Console.WriteLine(squares.Count);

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