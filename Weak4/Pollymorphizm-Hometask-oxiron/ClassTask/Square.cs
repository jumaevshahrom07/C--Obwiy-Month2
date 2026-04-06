namespace ClassTask;

public class Square : Rectangle
{
    public Square(){}

    public Square(double side)
    {
        _width = side;
        _length = side;
    }

    public Square(double side, string color, bool filled) : base(side, side, color, filled){}

    public Square(double width, double length, string color, bool filled) : base(width, length, color, filled){}

    public double GetSide()
    {
        return _width;
    }

    public void SetSide(double side)
    {
        _width = side;
        _length = side;
    }

    public void SetWidth(double side)
    {
        _width = side;
    }

    public void SetLength(double side)
    {
        _length = side;
    }

    public override string ToString()
    {
        return $"Square[Square[color{Color} filled = {Filled}], width = {_width}, length = {_length}]";
    }
}