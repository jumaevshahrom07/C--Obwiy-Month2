namespace Task1;

public abstract class Shape
{
    private string _description { get; set; } = "";

    public abstract double CalculateArea();

    public virtual string PrintDescription()
    {
        return _description;
    }
}
