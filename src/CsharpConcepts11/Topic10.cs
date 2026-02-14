using System.Diagnostics.CodeAnalysis;

namespace CsharpConcepts11;

public static class Topic10
{
    public static void Entry()
    {
        Console.WriteLine("Topic10: Enhanced scope for nameof operator");
        Console.WriteLine(GetExtension(@$"{Path.GetTempPath()}\file.txt"));
    }

    // C# 11 allows nameof(path) to be used here in the attribute declaration
    [return: NotNullIfNotNull(nameof(path))]
    public static string? GetExtension(string? path)
    {
        return Path.GetExtension(path);
    }
}
