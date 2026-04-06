namespace Tasks;

public class BigDog : Dog
{
    public BigDog(string name) : base(name) { }

    public override void Greets()
    {
        Console.WriteLine("Woof");
    }

    public override void Greets(Dog another)
    {
        Console.WriteLine("Woooooov");
    }

    public void Greets(BigDog another)
    {
        Console.WriteLine("Woooooooooow");
    }
}
