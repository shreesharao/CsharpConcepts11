using System.Net;

namespace CsharpConcepts11;

public static class Topic5
{
    public static void Entry()
    {
        Console.WriteLine("Topic5: List patterns");
        Console.WriteLine(new[] { 1, 2, 3, 4, 5 } is [> 0, > 0, ..]);  // True
        Console.WriteLine(new[] { 1, 1 } is [_, _, ..]);  // True
        Console.WriteLine(new[] { 0, 1, 2, 3, 4 } is [> 0, > 0, ..]);  // False
        Console.WriteLine(new[] { 1 } is [1, 2, ..]);  // False

        Console.WriteLine(new[] { 1, 2, 3, 4 } is [.., > 0, > 0]);  // True
        Console.WriteLine(new[] { 2, 4 } is [.., > 0, 2, 4]);  // False
        Console.WriteLine(new[] { 2, 4 } is [.., 2, 4]);  // True

        Console.WriteLine(new[] { 1, 2, 3, 4 } is [>= 0, .., 2 or 4]);  // True
        Console.WriteLine(new[] { 1, 0, 0, 1 } is [1, 0, .., 0, 1]);  // True
        Console.WriteLine(new[] { 1, 0, 1 } is [1, 0, .., 0, 1]);  // False

        MatchMessage("abcde");
        MatchMessage("a12345a");
    }

    public static void MatchMessage(string message)
    {
        var result = message is ['a' or 'A', .. var s, 'a' or 'A']
            ? $"Message {message} matches; inner part is {s}."
            : $"Message {message} doesn't match.";
        Console.WriteLine(result);
    }
}
