namespace Task1;

public class Teacher : Person
{
    public Teacher( string name ) : base( name ){}

    public void Explain()
    {
        Console.WriteLine($"The {Name} is explaining");
    }
}
