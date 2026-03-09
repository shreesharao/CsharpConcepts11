namespace CsharpConcepts11;

public static class Topic12
{
    public static void Entry()
    {
        Console.WriteLine("Topic 12. ref fields and scoped ref");
        var topic12A = new Topic12A();
        var number = 10;
        var number2 = 10;
        _ = topic12A.Print(ref number, ref number2);
        Console.WriteLine(topic12A.Msg);
        Console.WriteLine(number);
    }
}

public class Topic12A
{
    public int Msg { get; set; }
    public ref int Print(scoped ref int number, ref int number2)
    {
        Console.WriteLine(number +" "+ number2);
        Msg = number; //allowed
        number = 20; //allowed

        //Not allowed
        //return ref number

        return ref number2;
    }
}
