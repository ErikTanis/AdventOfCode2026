namespace AdventOfCode2026;

public class day4
{
    
    private static string stripQ(string text)
    {
        if(text.Length < 1) return text;
        if(text[0] == '?') return stripQ(text[1..]);
        return text;
    }

    private static string replaceQ(string pattern, int patternPos, char replacement)
    {
        int index = patternPos % pattern.Length;
        char[] letters = pattern.ToCharArray();
        letters[index] = replacement;
        string result = new string(letters);
        return result;
    }

    private static Dictionary<int, char> patternToDict(string pattern, int repeats)
    {
        return Enumerable.Repeat(pattern, repeats)
                .SelectMany(x => x)
                .Select((value, index) => new { index, value })
                .ToDictionary(x => x.index, x => x.value);
    }

    private static bool patternFits(string pattern, string instructions)
    {
        int maxRepeats = (instructions.Length + pattern.Length - 1) / pattern.Length;
        
        // Check for each shift of pattern
        for(int i = 0; i < pattern.Length; i++)
        {
            var shiftedPattern = new string([.. pattern.ToCharArray().Skip(i), .. pattern.ToCharArray().Take(i)]);
            
            Dictionary<int, char> repeatedPattern = patternToDict(shiftedPattern, maxRepeats);
            bool fits = true;

            // Check if pattern matches
            for(int y = 0; y < instructions.Length; y++)
            {
                // If ? in pattern, take over letter from instruction
                if(repeatedPattern[y] == '?' && instructions[y] != '?')
                {
                    shiftedPattern = replaceQ(shiftedPattern, y, instructions[y]);
                    repeatedPattern = patternToDict(shiftedPattern, maxRepeats);
                    // Recalculate this pattern
                    y--;
                    continue;
                }
                if(repeatedPattern[y] != instructions[y] && instructions[y] != '?')
                {
                    fits = false;
                }
            }
            if(fits) return true;
        }

        return false;
    }

    private static void Solve1()
    {
        string[] lines = File.ReadAllLines("input/input_day4.txt");
        var reversedLines = lines.Select(x => stripQ(new string(x.Reverse().ToArray())));

        int count = 0;

        foreach(var line in reversedLines)
        {
            if(line.Replace("?", "").Length == 0)
            {
                count++;
                continue;
            }
            for(int i = 1; i <= line.Length; i++)
            {
                var proposedPattern = new string([..line.ToCharArray().Take(i)]);
                if(patternFits(proposedPattern, line))
                {
                    count += proposedPattern.Length;
                    break;
                }
            }
        }
        Console.WriteLine(count);
    }

    private static void Solve2()
    {
        
    }

    public static void Solve()
    {
        Solve1();
    }

}