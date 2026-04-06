namespace ClassTask;

public class Circle : Shape
{
    public double _radius { get; set; } = 1.0;
    public Circle() { }

    public Circle(double radius)
    {
        _radius = radius;
    }

    public Circle(double radius, string color, bool filled) : base(color, filled)
    {
        _radius = radius;
    }

    public double GetRadius()
    {
        return _radius;
    }

    public void SetRadius(double radius)
    {
        _radius = radius;
    }

    public override double GetArea()
    {
        return Math.PI * _radius * _radius;
    }

    public override double GetPerimeter()
    {
        return Math.PI * 2 * _radius;
    }

    public override string ToString()
    {
        return $"Circle [Shape[color {Color}, Radius = {_radius}]";
    }
}