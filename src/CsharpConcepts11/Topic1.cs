using System;

namespace CsharpConcepts11;

public static class Topic1
{
    public static void Entry()
    {
        var rawStringLiteral = """
        This is about raw string literals. 
        They are defined using three double quotes and can span multiple lines 
        without needing to escape characters. 
        This makes them ideal for writing multi-line strings, such as JSON, XML, or even code snippets, 
        without worrying about escaping special characters.
        """;
        Console.WriteLine(rawStringLiteral);

        //lang=json
        var json = """
        {
            "name": "John Doe",
            "age": 30,
            "isStudent": false
        }
        """;
        Console.WriteLine(json);

        string quotedStringLiteral = "\\\u0066\n F";
        Console.WriteLine(quotedStringLiteral);

        var verbatimStringLiteral = @"This is a verbatim string literal. 
        path can be written as C:\Users\Username\Documents without needing to escape the backslashes.";
        Console.WriteLine(verbatimStringLiteral);
    }
}
