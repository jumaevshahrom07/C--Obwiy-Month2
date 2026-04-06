namespace Task1;

public class SmartPhone : Computer
{
    public int NumberOfSelfies { get; set; }
    public int BatteryCapacity { get; set; }

    public SmartPhone(int ram, int storage, int numberOfSelfies, int batteryCapacity)
        : base(ram, storage, "None")
    {
        NumberOfSelfies = numberOfSelfies;
        BatteryCapacity = batteryCapacity;
    }

    public void AddNumberOfSelfies()
    {
        NumberOfSelfies++;
        Console.WriteLine($"Dobavilsya odno  photo. Stalo {NumberOfSelfies}");
    }

    public void InfoBatteryCapacity()
    {
        BatteryCapacity = BatteryCapacity - 50;
        Console.WriteLine($"Amper telephone stalo - {BatteryCapacity}");
    }

    public void InfoSmartPhone()
    {
        Console.WriteLine($"RAM: {Ram}GB\nStorage: {Storage}GB\nNumberOfSelfies: {NumberOfSelfies}\nBatteryCapacity: {BatteryCapacity}");
    }
}
