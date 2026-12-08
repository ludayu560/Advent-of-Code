using System.Data;

namespace AdventOfCode2026.Days;

internal sealed class Day03 : IPuzzle
{

    // check a map for all possible squares given the top left corner 
    private int CheckSquares(List<string> map, int x, int y)
    {
        int found = 0;
        for (int i = x+1; i < map[0].Length; i++)
        {
            if (map[y][i] == '#')
            {
                // calculate distance between x,y and i,y
                int len = i - x;

                // Console.WriteLine($"{x},{y}, len: {len}");
                if ((y + len) >= map.Count || (x + len) >= map[0].Length)
                {
                    continue;
                }
                // Console.WriteLine($" checking: ({i},{x}): {map[i][x]} , ({x},{y + len}): {map[y + len][x]}, ({x + len},{y + len}): {map[y + len][x + len]}");
                if (map[y + len][x] == '#' && map[y + len][x + len] == '#') found++;

            }
        }
        return found;
    }
    public object Part1(string input)
    {
        List<string> map = Utils.SplitLines(input);

        int found = 0;

        for (int y = 0; y < map.Count; y++)
        {
            for (int x = 0; x < map[0].Length; x++)
            {
                if (map[y][x] == '#')
                {
                    found += CheckSquares(map, x, y);
                }
            }
        }

        return found;
    }
    // check a map for all rotated squares given the top left corner 
    private int CheckRotatedSquares(List<string> map, int x, int y)
    {
        int found = 0;
        // the search space for the second point is strictly > than the x value of the initial corner
        for (int i = x + 1; i < map[0].Length; i++)
        {
            // can be on the same line
            for (int j = y; j < map.Count; j++)
            {
                if (map[j][i] == '#')
                {
                    // calculate distance between x,y and i,j
                    int lenx = i - x;
                    int leny = j - y;

                    (int, int) p1 = (i, j);
                    (int, int) p2 = (x - leny, y + lenx);
                    // the opposite edge of the square is parallel to the currently known edge
                    (int, int) p3 = (x - leny + lenx, y + lenx + leny);

                    // Console.WriteLine(
                    //     $"p1 ({p1.Item1}, {p1.Item2})" +
                    //     $"p2 ({p2.Item1}, {p2.Item2})" +
                    //     $"p3 ({p3.Item1}, {p3.Item2})");

                    if (p2.Item1 < 0 || p2.Item1 >= map[0].Length) continue;
                    if (p2.Item2 < 0 || p2.Item2 >= map.Count) continue;

                    if (p3.Item1 < 0 || p3.Item1 >= map[0].Length) continue;
                    if (p3.Item2 < 0 || p3.Item2 >= map.Count) continue;

                    // Console.WriteLine(
                    //     $"p1 {map[p1.Item2][p1.Item1]}, " +
                    //     $"p2 {map[p2.Item2][p2.Item1]}, " +
                    //     $"p3 {map[p3.Item2][p3.Item1]}");


                    if (map[p2.Item2][p2.Item1] == '#' && map[p3.Item2][p3.Item1] == '#') found++;
                }
            }
        }
        return found;
    }
    public object Part2(string input)
    {
        List<string> map = Utils.SplitLines(input);

        int found = 0;

        for (int y = 0; y < map.Count; y++)
        {
            for (int x = 0; x < map[0].Length; x++)
            {
                if (map[y][x] == '#')
                {
                    found += CheckRotatedSquares(map, x, y);
                }
            }
        }

        return found;
    }
}
