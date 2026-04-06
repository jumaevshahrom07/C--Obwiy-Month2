namespace Task2;

public class Airplane : Transport
{
    public double WingSpan { get; set; } // razmikh krilya b metrax

    public Airplane(string name, int speed, double weight, double wingSpan)
        : base(name, speed, weight)
    {
        WingSpan = wingSpan;
    }

    public void ShowInfo()
    {
        TransportInfo();  
        Console.WriteLine($"Wing span: {WingSpan} meters");
    }
}