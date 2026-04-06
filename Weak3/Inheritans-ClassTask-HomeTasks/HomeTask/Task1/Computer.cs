namespace Task1;

public class Computer
{
    public int Ram { get; set; }
    public int Storage { get; set; }
    public string Keyboard { get; set; } = string.Empty;

    public Computer(int ram, int storage, string keyboard)
    {
        Ram = ram;
        Storage = storage;
        Keyboard = keyboard;
    }

    public void AddRam()
    {
        Ram++;
        Console.WriteLine($"Ram ziyod wid {Ram}. 1 Marotiba afzud");
    }

    public void AddStorage()
    {
        Storage++;
        Console.WriteLine($"Pamyat ziyod wid {Storage}. 1 Marotiba tayghir afzud");
    }

    public void InfoComputer()
    {
        Console.WriteLine($"RAM: {Ram}GB\nStorage: {Storage}GB\nKeyboard: {Keyboard}");
    }
}
