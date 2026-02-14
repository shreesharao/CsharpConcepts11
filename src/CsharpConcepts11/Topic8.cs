namespace CsharpConcepts11;

public static class Topic8
{
    public static void Entry()
    {
        var measurement = new Measurement(25.5, "Celsius");
        Console.WriteLine($"Measurement:{measurement}");

        var measurement2 = default(Measurement);
        Console.WriteLine($"Default Measurement:{measurement2}");
    }
}

struct Measurement
{
    public Measurement(double value, string unit)
    {
        Value = value;
        Unit = unit;
    }
    public double Value { get; init; }
    public string Unit { get; init; }
    public override string ToString() => $"{Value} ({Unit})";
}
