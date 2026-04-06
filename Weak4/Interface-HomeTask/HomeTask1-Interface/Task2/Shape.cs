namespace Task2;

public class Shape
{
    public Location _c;

    public Shape(Location c)
    {
        _c = c;
    }

    public virtual double Area()
    {
        return 0;
    }

    public virtual double Perimeter()
    {
        return 0;
    }

    public override string ToString()
    {
        return $"They are Shape";
    }
}
