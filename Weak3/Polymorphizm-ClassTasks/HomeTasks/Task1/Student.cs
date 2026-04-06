namespace Task1;

public class Student : Person
{
    public Student( string name ) : base( name ){}

    public void Study()
    {
        Console.WriteLine($"The {Name} is studying");
    }
}
