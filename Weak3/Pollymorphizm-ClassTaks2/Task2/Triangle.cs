namespace Task2;

public class Triangle : Shape
{
    public double DaroziA { get; set; }
    public double DaroziB { get; set; }
    public double DaroziC { get; set; }

    public Triangle ( double daroziA, double daroziB, double daroziC)
    {
        DaroziA = daroziA;
        DaroziB = daroziB;
        DaroziC = daroziC;
    }


    public override double CalculateArea()
    {
        return DaroziA * DaroziB * 1 / 2;
    }

    public override double CalculateVolume()
    {
        return DaroziA * DaroziB * DaroziC * 1 / 2;
    }
}
