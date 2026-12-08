using System.Data;
using Microsoft.Win32;

namespace AdventOfCode2026.Days;

internal sealed class Day02 : IPuzzle
{
    private class Node
    {
        public char Value { get; set; }
        public Node? Next { get; set; }
        public Node(char value)
        {
            Value = value;
            Next = null;
        } 
    }

    // makes a closed cycle using elements of input
    private static Node? GraphInit(string input)
    {
        Node? head = null;
        Node? prev = null;

        foreach (char c in input)
        {
            var curr = new Node(c);

            if (prev is null)
            {
                head = curr;
            }
            else
            {
                prev.Next = curr;
            }

            prev = curr;
        }

        if (prev is not null)
            prev.Next = head;

        return head;
    } 
    public object Part1(string input)
    {
        Node graph = GraphInit("roygbv");
    
        int distance = 0;
        foreach (char c in input)
        {
            // check next move
            while (graph.Next.Value != c)
            {
                distance++;
                graph = graph.Next;
            }
            // move robot to correct tile
            distance++;
            graph = graph.Next;
        }
        
        return distance;
    }

    public object Part2(string input)
    {
        var weights = new Dictionary<char, int>
        {
            { 'o', 1 },
            { 'y', 2 },
            { 'g', 3 },
            { 'b', 4 },
            { 'v', 5 },
            { 'r', 6 },

        };

        string sorted = string.Concat(
            input.OrderByDescending(c => weights.GetValueOrDefault(c, int.MaxValue))
        );
        
        return Part1(sorted);
    }
}
