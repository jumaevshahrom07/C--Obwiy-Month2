namespace Task1;

public class Person
{
    public string Name { get; set; } = "";

    public Person( string name)
    {
        Name = name;
    }

    public override string ToString()
    {
        return $"My name is {Name}";
    }
}
