using HomeTask;

Cicrle cicrle = new Cicrle(5);
Console.WriteLine("CirclePerimeter: " + cicrle.GetPerimeter());
Console.WriteLine("CircleArea: " + cicrle.GetArea());
Console.WriteLine(cicrle.ToString());

Console.WriteLine();
Console.WriteLine("-----------------");
Console.WriteLine();

ResizableCicrle resizableCicrle = new ResizableCicrle(4);
Console.WriteLine("ResizableCirclePerimeter: " + resizableCicrle.GetPerimeter());
Console.WriteLine("ResizableCircleArea: " + resizableCicrle.GetArea());
Console.WriteLine(resizableCicrle.ToString());