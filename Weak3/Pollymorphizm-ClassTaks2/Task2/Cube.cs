namespace Task2;

public class Cube : Shape
{
    public double _num {get; set;}

    public Cube( double num)
    {
        _num = num;
    }

    public override double CalculateArea()
    {
        // return Math.Pow(num, 2) * 6; 
        return 6 * _num * _num;
    }

    public override double CalculateVolume()
    {
        return Math.Pow(_num, 3);
    }
}
