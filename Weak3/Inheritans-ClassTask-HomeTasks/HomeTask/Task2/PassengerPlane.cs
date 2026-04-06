namespace Task2;

public class PassengerPlane : Airplane
{
    public int PassengerCapacity { get; set; }

    public PassengerPlane(string name, int speed, double weight, double wingSpan, int passengerCapacity)
        : base(name, speed, weight, wingSpan)
    {
        PassengerCapacity = passengerCapacity;
    }

    public void ShowPassengerPlaneInfo()
    {
        ShowInfo();  
        Console.WriteLine($"Passenger capacity: {PassengerCapacity}");
    }
}