
namespace AdventOfCode2026.Days;

internal sealed class Day04 : IPuzzle
{
    private static int OptimimzeInstructions(string s)
    {
        for (int length = 1; length <= s.Length; length++)
        {
            char[] instructions = new char[length];
            Array.Fill(instructions, '?');
            bool fits = true;

            foreach (char[] segment in s.Chunk(length))
            {
                for (int j = 0; j < segment.Length; j++)
                {
                    char color = segment[j];

                    if (color == '?')
                        continue;

                    if (instructions[j] == '?')
                    {
                        instructions[j] = color;
                    }
                    else if (instructions[j] != color)
                    {
                        fits = false;
                        break;
                    }
                }

                if (!fits)
                    break;
            }

            if (fits)
                return length;
        }

        return 0; // Empty input.
    }

    public object Part1(string input) {
        List<string> barcodes = Utils.SplitLines(input);

        int instructions = 0;
        foreach (string b in barcodes)
        {
            instructions += OptimimzeInstructions(b);
        }
        return instructions;
    }

    public object Part2(string input)
    {
        List<string> barcodes = Utils.SplitLines(input);
        string longBarcode = string.Concat(barcodes); 

        int instructions = OptimimzeInstructions(longBarcode);

        return instructions;
    }
}
