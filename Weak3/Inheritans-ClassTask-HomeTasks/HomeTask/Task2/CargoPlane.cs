namespace Task2;

public class CargoPlane : Airplane
{
    public double CargoCapacity { get; set; }

    public CargoPlane(string name, int speed, double weight, double wingSpan, double cargoCapacity)
        : base(name, speed, weight, wingSpan)
    {
        CargoCapacity = cargoCapacity;
    }

    public void ShowCargoPlaneInfo()
    {
        ShowInfo();
        Console.WriteLine($"Cargo capacity: {CargoCapacity} kg");
    }
}