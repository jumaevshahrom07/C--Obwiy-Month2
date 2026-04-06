using Task2;
using Task2.Interface;

Car car1 = new Car("Black", 200, "AUDI");
Console.WriteLine(car1.MoveLeft());
Console.WriteLine(car1.MoveRight());


Bus bus1 = new Bus("Orange", 100, "AUDI");
Console.WriteLine(bus1.MoveLeft());
Console.WriteLine(bus1.MoveRight());