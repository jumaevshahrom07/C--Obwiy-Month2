namespace Task2;

public class Transport
{
    public string Name { get; set; } = "";
    public int Speed { get; set; }
    public double Weight { get; set; }


    public Transport(string name, int speed, double weight)
    {
        Name = name;
        Speed = speed;
        Weight = weight;
    }

    public void TransportInfo()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Speed: {Speed} km/h");
        Console.WriteLine($"Weight: {Weight} kg");
    }

}