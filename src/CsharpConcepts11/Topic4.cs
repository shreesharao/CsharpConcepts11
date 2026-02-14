using System.Text;

namespace CsharpConcepts11;

public static class Topic4
{
    public static void Entry()
    {
        const string hello = "Hello";
        ReadOnlySpan<byte> helloU8 = "Hello"u8;

        Rune helloRune = new Rune('H');

        Console.WriteLine(hello);
        Console.WriteLine(Encoding.UTF8.GetString(helloU8));
        Console.WriteLine(Convert.ToBase64String(helloU8));
        Console.WriteLine(helloRune);
    }
}
