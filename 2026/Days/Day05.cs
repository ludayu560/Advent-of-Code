namespace AdventOfCode2026.Days;

internal sealed class Day05 : IPuzzle
{
    public object Part1(string input)
    {
        List<string> inputs = [.. input.Split(" ")];
        List<Operation> operations = [];
        foreach (var op in inputs)
        {
            operations.Add(new Operation(op));
        }
        OperationNode root = BuildTree(0, operations, remainingDepth: 3);

        HashSet<int> found = FindUniqueValues(root);

        return found.Sum();
    }

    public object Part2(string input)
    {
        List<string> inputs = [.. input.Split(" ")];
        List<Operation> operations = [];
        foreach (var op in inputs)
        {
            operations.Add(new Operation(op));
        }

        HashSet<int> found = FindReachableValues(operations);

        return found.Sum();
    }
    private sealed class OperationNode(int value, Operation? incomingOperation = null)
    {
        public int Value { get; } = value;
        public Operation? IncomingOperation { get; } = incomingOperation;
        public List<OperationNode> Children { get; } = [];
    }

    private static HashSet<int> FindUniqueValues(OperationNode root)
    {
        var values = new HashSet<int>();
        Visit(root);
        return values;

        void Visit(OperationNode node)
        {
            values.Add(node.Value);

            foreach (OperationNode child in node.Children)
                Visit(child);
        }
    }

    private static HashSet<int> FindReachableValues(IReadOnlyList<Operation> operations)
    {
        var seen = new HashSet<int> { 0 };
        var pending = new Queue<int>();
        pending.Enqueue(0);

        while (pending.TryDequeue(out int current))
        {
            foreach (Operation operation in operations)
            {
                int next = operation.ExecuteCommand(current);

                if (seen.Add(next))
                    pending.Enqueue(next);
            }
        }

        return seen;
    }

    private static OperationNode BuildTree(
        int value,
        IReadOnlyList<Operation> operations,
        int remainingDepth,
        Operation? incomingOperation = null)
    {
        var node = new OperationNode(value, incomingOperation);

        if (remainingDepth == 0)
            return node;

        foreach (Operation operation in operations)
        {
            int childValue = operation.ExecuteCommand(value);
            node.Children.Add(
                BuildTree(childValue, operations, remainingDepth - 1, operation));
        }

        return node;
    }
}

public class Operation
{
    string command;
    int? value1;
    int? value2;

    public int ExecuteCommand(int target)
    {
        long result;

        switch (command)
        {
            case "new" when value1 is int digit:
                result = (long)target * 10 + digit;
                break;

            case "*" when value1 is int multiplier:
                result = (long)target * multiplier;
                break;

            case "/" when value1 is int divisor && divisor != 0:
                result = (long)Math.Floor((double)target / divisor);
                break;

            case "->" when value1 is int from && value2 is int to:
                string digits = target.ToString();
                string replaced = digits.Replace(from.ToString()[0], to.ToString()[0]);
                result = long.Parse(replaced);
                break;

            case "oct":
                long magnitude = Math.Abs((long)target);
                string octal = Convert.ToString(magnitude, 8);
                result = Math.Sign(target) * long.Parse(octal);
                break;

            case "bksp":
                result = (long)Math.Floor((double)target / 10);
                break;

            default:
                return target;
        }

        return result is >= -9999 and <= 9999 ? (int)result : target;
    }

    private List<string> TrySplit(string? input, string? delimiter)
    {
        if (input is null || string.IsNullOrEmpty(delimiter) ||
            !input.Contains(delimiter, StringComparison.Ordinal))
        {
            return [];
        }

        return [.. input.Split(delimiter)];
    }

    public Operation(string input)
    {
        string[] delimiters = ["*", "/", "->", "oct", "bksp"];

        foreach (string delimiter in delimiters)
        {
            List<string> parts = TrySplit(input, delimiter);
            if (parts.Count > 0)
            {
                command = delimiter;

                switch (delimiter)
                {
                    case "*":
                        value1 = int.Parse(parts[1].Split(']')[0]);
                        break;
                    case "/":
                        value1 = int.Parse(parts[1].Split(']')[0]);
                        break;
                    case "->":
                        value1 = int.Parse(parts[0].Split('[')[1]);
                        value2 = int.Parse(parts[1].Split(']')[0]);
                        break;
                    case "oct":
                        break;
                    case "bksp":
                        break;
                    default:
                        break;

                }
            }
        }

        if (command == null)
        {
            command = "new";
            value1 = int.Parse(input.Split('[')[1].Split(']')[0]);
        }

    }
}