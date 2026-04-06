namespace Task3;

public abstract class Animal
{
    public string Name { get; set; } = "";

    public Animal(string name)
    {
        Name = name;
    }

    public void SetName(string name)
    {
        Name = name;
    }

    public void GetName()
    {
        Console.WriteLine($"{Name}");
    }

    public abstract void Eat();
}
