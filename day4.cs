namespace AdventOfCode2026;

public class day4
{
    
    private static string stripQ(string text)
    {
        if(text.Length < 1) return text;
        if(text[0] == '?') return stripQ(text[1..]);
        return text;
    }

    private static bool patternFits(string pattern, string instructions)
    {
        char[] letters = pattern.ToCharArray();
        int length = letters.Length;

        // Check if pattern matches
        for(int y = 0; y < instructions.Length; y++)
        {
            char instruction = instructions[y];
            if(instruction == '?') continue;

            int slot = y % length;

            // If ? in pattern: take over letter from instruction
            if(letters[slot] == '?')
            {
                letters[slot] = instruction;
                continue;
            }
            if(letters[slot] != instruction) return false;
        }

        return true;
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
        string barcode = File.ReadAllText("input/input_day4.txt").Replace("\n", "");
        string reversedCode = new string([..barcode.Reverse().ToArray()]);

        for(int i = 1; i <= reversedCode.Length; i++)
        {
            var proposedPattern = new string([..reversedCode.ToCharArray().Take(i)]);
            if(patternFits(proposedPattern, reversedCode))
            {
                Console.WriteLine(proposedPattern.Length);
                break;
            }
        }
    }

    public static void Solve()
    {
        Solve1();
        Solve2();
    }

}