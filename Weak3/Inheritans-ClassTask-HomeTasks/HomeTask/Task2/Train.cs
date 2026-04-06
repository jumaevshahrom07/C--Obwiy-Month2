namespace Task2;
public class Train : Transport
{
    public int Wagons { get; set; }

    public Train(string name, int speed, double weight, int wagons)
        : base(name, speed, weight)
    {
        Wagons = wagons;
    }

    public void ShowInfo()
    {
        TransportInfo();
        Console.WriteLine($"Wagons: {Wagons}");
    }
}