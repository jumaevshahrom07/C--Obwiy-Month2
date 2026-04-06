namespace ClassTask;

public class Rectangle : Shape
{
    public double _width { get; set; } = 1.0;
    public double _length { get; set; } = 1.0;

    public Rectangle(){}

    public Rectangle (double width, double length)
    {
        _width = width;
        _length = length;
    }

    public Rectangle (double width, double length, string color, bool filled) : base(color, filled)
    {
        _width = width;
        _length = length;
    }

    public double GetWidth()
    {
        return _width;
    }

    public void SetWidth(double width)
    {
        _width = width;
    }

    public double GetLength()
    {
        return _length;
    }

    public void SetLength(double length)
    {
        _length = length;
    }

    public override double GetArea()
    {
        return _width * _length;
    }

    public override double GetPerimeter()
    {
        return 2 * (_width + _length);
    }

    public override string ToString()
    {
        return $"Rectangle[Shape[color{Color} filled = {Filled}], width = {_width}, length = {_length}]";
    }
}