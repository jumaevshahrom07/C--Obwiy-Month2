namespace HomeTask;

public class Cicrle : GeometricObject
{
    public double _radius { get; set; }

    public Cicrle(double radius)
    {
        _radius = radius;
    }

    public override string ToString()
    {
        return $"Radius: {_radius}";
    }

    public double GetPerimeter()
    {
        return 2 * Math.PI * _radius;
    }

    public double GetArea()
    {
        return Math.PI * Math.Pow(_radius, 2);
    }
}