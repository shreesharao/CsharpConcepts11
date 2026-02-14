namespace CsharpConcepts11;

public static class Topic11
{
    public static void Entry()
    {
        Console.WriteLine("Topic11: Improved method group conversion to delegate.");

        static string HandleString(object input) => $"Received: {input}";
        Func<string, string> del = HandleString;
        Console.WriteLine(del("Hello"));

    }
}
