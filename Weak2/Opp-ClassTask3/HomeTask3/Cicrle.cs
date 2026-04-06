using System;

namespace HomeTask3;

public class Cicrle
{
    double  _radius;
    double  _pi = 3.14;

    public Cicrle(){}

    public Cicrle(double radius)
    {
        _radius = radius; 
    }

    public void SetRadius(double radius)
    {
        _radius = radius;
    }

    public double GetRadius()
    {
        return _radius;
    }

    public double GetArea()
    {
        return _pi * _radius * _radius;
    }

    public double GetDiameter()
    {
        return _radius * 2;
    }

    public double GetCircumference()
    {
        return 2 * _pi * _radius;
    }
}
