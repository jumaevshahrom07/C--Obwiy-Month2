namespace Task2;

public class PassengerCar : Car
{
    public int PassengerSeats { get; set; }

    public PassengerCar(string name, int speed, double weight, int wheels, int seats)
        : base(name, speed, weight, wheels)
    {
        PassengerSeats = seats;
    }

    public void ShowPassengerInfo()
    {
        ShowInfo();  
        Console.WriteLine($"Passenger seats: {PassengerSeats}");
    }
}