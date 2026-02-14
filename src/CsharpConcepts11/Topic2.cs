namespace CsharpConcepts11;

public class Topic2 : ITopic2<Topic2>
{
    public static void Entry()
    {
        StaticAbstractMethod();

        Topic2 topic2_1 = new Topic2();
        Topic2 topic2_2 = new Topic2();
        if (topic2_1 * topic2_2)
        {
            Console.WriteLine("Operator * returned true");
        }
        else
        {
            Console.WriteLine("Operator * returned false");
        }

        Console.WriteLine(PrintName<Topic2>());
    }

    public static void StaticAbstractMethod()
    {
        Console.WriteLine("Static abstract method implemented in Topic2");
    }

    public static bool operator *(Topic2 a, Topic2 b)
    {
        Console.WriteLine("Operator * overloaded in Topic2");
        return false;
    }
    public static string GetName() => typeof(Topic2).Name;
    public static string PrintName<T>() where T : ITopic2<T>
    {
        return T.GetName();  // Polymorphic dispatch
    }
}
public interface ITopic2<TSelf> where TSelf : ITopic2<TSelf>
{
    //This must be implemented
    static abstract void StaticAbstractMethod();

    //provides an option to abstract operators
    static abstract bool operator *(TSelf a, TSelf b);

    //Default implementation, override allowed
    //Without virtual, Not part of the “contract” for implementers
    static virtual string GetName() => typeof(TSelf).Name;
}
