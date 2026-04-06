namespace Task2;

public class Cylinder : Shape
{
    public double PI { get; set; } = 3.14;
    public double _radius { get; set; }
    public double _height { get; set; }

    public Cylinder(double radius, double height)
    {
        _radius = radius;
        _height = height;
    }

    public override double CalculateArea()
    {
        return 2 * PI * _radius * _height;
    }

    public override double CalculateVolume()
    {
        return Math.Pow(_radius, 2) * PI * _height;
    }
}
