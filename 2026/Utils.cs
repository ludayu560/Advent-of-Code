namespace AdventOfCode2026;

internal static class Utils
{
    public static List<string> SplitLines(string input)
    {
        using var reader = new StringReader(input);
        var lines = new List<string>();

        while (reader.ReadLine() is { } line)
            lines.Add(line);

        return lines;
    }

    public static (int, int, int) FindThreeLargest(int[] arr)
    {
        int first = int.MinValue;
        int second = int.MinValue;
        int third = int.MinValue;

        if (arr == null || arr.Length < 3)
        {
            Console.WriteLine("Array must contain at least three elements.");
            return (first, second, third);
        }

        foreach (int num in arr)
        {
            if (num > first)
            {
                third = second;
                second = first;
                first = num;
            }
            else if (num > second)
            {
                third = second;
                second = num;
            }
            else if (num > third)
            {
                third = num;
            }
        }
        return (first, second, third);
    }
}
