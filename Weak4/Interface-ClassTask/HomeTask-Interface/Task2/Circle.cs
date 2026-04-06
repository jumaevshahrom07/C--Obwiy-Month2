namespace Task2;

public class Circle
{
    public static void CalculateArea(double radius)
    {
        Console.WriteLine($"{Math.PI * radius * 2}");
    }

    public static void CalculatePerimeter(double radius)
    {
        Console.WriteLine($"{Math.PI * 2 * radius}");
    }
}
