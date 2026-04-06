namespace Task2;

public class Car : Transport
{
    public int Wheels { get; set; }

    public Car(string name, int speed, double weight, int wheels)
        : base(name, speed, weight) 
    {
        Wheels = wheels;
    }

    public void ShowInfo()
    {
        TransportInfo();
        Console.WriteLine($"Wheels: {Wheels}");
    }
}