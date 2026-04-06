namespace Task2;

public class Cicrle : Shape
{
    private double PI {get; set;} = 3.14;
    public double _radius {get; set;}

    public Cicrle( double radius)
    {
        _radius = radius;
    }

    public override double CalculateArea()
    {
        // return Math.Pow(radius,2) * PI;
        return PI * _radius * _radius;
    }

    public override double CalculateVolume()
    {
        return 4 / 3 * PI * _radius * _radius * _radius;
    }
}
