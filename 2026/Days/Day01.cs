namespace AdventOfCode2026.Days;

internal sealed class Day01 : IPuzzle
{
    
    public object Part1(string input) {
        int MAX_ELEMENTS = 1000; 
        List<string> split = Utils.SplitLines(input);
        Dictionary<int, int> dict = Enumerable.Range(0, MAX_ELEMENTS).ToDictionary(i => i, i => 0);

        foreach (string s in split)
        {
            dict[Convert.ToInt32(s)] += 1;
        }

        var topThreeEntries = dict
        .OrderByDescending(kvp => kvp.Value)
        .Take(3)
        .ToList();

        return topThreeEntries[0].Key * topThreeEntries[1].Key * topThreeEntries[2].Key;
    }

    public object Part2(string input)
    {
        int MAX_ELEMENTS = 1000; 
        List<string> split = Utils.SplitLines(input);
        Dictionary<int, int> dict = Enumerable.Range(0, MAX_ELEMENTS).ToDictionary(i => i, i => 0);

        foreach (string s in split)
        {
            dict[Convert.ToInt32(s)] += 1;
        }

        var bottomThreeNonZeroEntries = dict
            .Where(kvp => kvp.Value != 0)
            .OrderBy(kvp => kvp.Value)
            .Take(3)
            .ToList();

        return bottomThreeNonZeroEntries[0].Key * bottomThreeNonZeroEntries[1].Key * bottomThreeNonZeroEntries[2].Key;
    }
}
