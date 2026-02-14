using System;

namespace CsharpConcepts11;

public static class Topic9
{
    public static void Entry()
    {
        Console.WriteLine("Topic9: ReadOnlySpan<char> string pattern matching");

        ReadOnlySpan<char> command = "Start";
        
        Console.WriteLine($"Command: {command}");

        var result = command switch
        {
            "Start" => "Starting...",
            "Stop" => "Stopping...",
            "Pause" => "Pausing...",
            _ => "Unknown command"
        };

        Console.WriteLine(result);

        Console.WriteLine($"Is Start or Stop: {command is "Start" or "Stop"}");
    }
}
