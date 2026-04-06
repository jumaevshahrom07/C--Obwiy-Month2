namespace Task2;

public class CargoCar : Car
{
    public double CargoCapacity { get; set; } //(gruzapodyom) - maks ves

    public CargoCar(string name, int speed, double weight, int wheels, double cargoCapacity)
        : base(name, speed, weight, wheels)
    {
        CargoCapacity = cargoCapacity;
    }

    public void ShowCargoInfo()
    {
        ShowInfo();
        Console.WriteLine($"Cargo capacity: {CargoCapacity} kg");
    }
}