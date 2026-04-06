using ClassTask;

Circle circle = new Circle(5, "Black", true);
Console.WriteLine("Area: " + circle.GetArea());
Console.WriteLine("Perimeter: " + circle.GetPerimeter());
Console.WriteLine(circle.ToString());

Console.WriteLine();
Console.WriteLine("================");
Console.WriteLine();

Rectangle rectangle = new Rectangle(3, 4, "Green", true);
Console.WriteLine("Area: " + rectangle.GetPerimeter());
Console.WriteLine("Perimeter: " + rectangle.GetArea());
Console.WriteLine(rectangle.ToString());

Console.WriteLine();
Console.WriteLine("================");
Console.WriteLine();


Square square = new Square(3.0, "yellow", false);
Console.WriteLine("Area: " + square.GetArea());
Console.WriteLine("Perimeter: " + square.GetPerimeter());
Console.WriteLine(square.ToString());