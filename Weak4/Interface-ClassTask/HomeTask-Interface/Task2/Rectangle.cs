namespace Task2;

public class Rectangle
{
    public static void CalculateRectangleArea(double length, double width)
    {
        Console.WriteLine($"{length * width}");
    }

    public static void CalculateRectanglePerimeter(double length, double width)
    {
        Console.WriteLine($"{2 * width * length}");
    }
}
