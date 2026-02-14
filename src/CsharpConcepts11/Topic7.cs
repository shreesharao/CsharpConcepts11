using System.Diagnostics.CodeAnalysis;

namespace CsharpConcepts11;

public static class Topic7
{
 public static void Entry()
    {
        Console.WriteLine("Topic7: Required properties");
        Person person = new Person("Alice", 30);
        Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
    }
}

public class Person
{
    [SetsRequiredMembers]
    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }
    public required string Name { get; init; }
    public required int Age { get; init; }
}