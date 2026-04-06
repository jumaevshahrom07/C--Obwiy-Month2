namespace Task2;

public class Rectangle : Shape
{
    public double _height {get; set;}
    public double _width {get; set;}

    public Rectangle( double height, double width)
    {
        _height = height;
        _width = width;
    }

    public override double CalculateArea()
    {
        return _width * _height;
    }

    public override double CalculateVolume()
    {
        return 0;
    }
}
