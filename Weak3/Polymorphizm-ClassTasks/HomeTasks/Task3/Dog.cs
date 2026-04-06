namespace Task3;

public class Dog : Animal
{
    public Dog( string name ) : base( name ){}

    public override void Eat()
    {
        Console.WriteLine($"{Name}");
        Console.WriteLine($"Eating");
    }

}
