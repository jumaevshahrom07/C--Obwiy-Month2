namespace Task1;

public class Person
{
    protected int _age { get; set; }

    public void Greet()
    {
        Console.WriteLine("Hello!");
    }

    public void SetAge(int age)
    {
        _age = age;
    }
}
