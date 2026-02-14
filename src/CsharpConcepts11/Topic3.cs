using System;
using System.Buffers.Text;
using System.Text;
using Microsoft.VisualBasic;

namespace CsharpConcepts11;

public static class Topic3
{
    public static void Entry()
    {
        Console.WriteLine("Topic3: Generic Attributes");

        var classA = new ClassA();
        classA.GetType().GetCustomAttributes(false);

        var customAttribute = Attribute.GetCustomAttribute(typeof(ClassA), typeof(CustomAttribute));
        if (customAttribute is CustomAttribute custom)
        {
            Console.WriteLine($"Custom attribute info: {custom.info}");
        }
    }
}

[AttributeUsage(AttributeTargets.Class)]
class CustomAttribute : Attribute
{
    public object? info;
}

/// <summary>
/// Unbound generic type
/// </summary>
/// <typeparam name="T"></typeparam>
public class GenericClass1<T> { }

/// <summary>
/// closed constructed generic type
/// </summary>
/// <typeparam name="T"></typeparam>
/// <typeparam name="U"></typeparam>
public class GenericClass2<T, U, V> { }


[Custom(info = typeof(GenericClass1<>))]
class ClassA { }

[Custom(info = typeof(GenericClass2<string, int, double>))]
class ClassB { }

//[Custom(info = typeof(GenericClass2<string, int, V>))] //
//CsharpConcepts11.GenericClass2<string, int, V>': an attribute argument cannot use type parameters
class ClassC<V> { }

