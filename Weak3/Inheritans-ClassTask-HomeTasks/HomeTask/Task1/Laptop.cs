
namespace Task1;

public class Laptop : Computer
{
    public int Weight { get; set; }
    public int Battery { get; set; }

    public Laptop( int ram, int storage, string keyboard, int weight, int battery ) : base( ram, storage, keyboard)
    {
        Weight = weight;
        Battery = battery;
    }

    public void ChargeBattery()
    {
        Battery++;
        Console.WriteLine("Telephone zaryazheno!");
    }

    public void AddWeight()
    {
        Weight++;
        Console.WriteLine($"Laptop weight is {Weight}");
    }

    public void Infolaptop()
    {
        Console.WriteLine($"RAM: {Ram}GB\nStorage: {Storage}GB\nKeyboard: {Keyboard}\nWeight: {Weight}\nBattery: {Battery}");
    }
}
