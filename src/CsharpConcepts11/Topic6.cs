namespace CsharpConcepts11;

public class Topic6: ITopic6
{
    public static void Entry()
    {
        new Topic6().Method();
    }
    public void Method()
    {
        Console.WriteLine("Topic6: File modifiers");
    }
}

file interface ITopic6
{
    void Method();
}
