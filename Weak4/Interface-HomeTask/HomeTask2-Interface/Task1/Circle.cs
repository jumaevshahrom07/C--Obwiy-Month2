namespace Task1;

public class Circle : Shape
{
    private double _radius { get; set; }

    private double _PI { get; set; } = 3.14;

    public Circle(double radius)
    {
        _radius = radius;
    }

    public override double CalculateArea()
    {
        return Math.Pow((_PI * _radius), 2);
    }

    public override string PrintDescription()
    {
        return $"This is Circle";
    }
}
