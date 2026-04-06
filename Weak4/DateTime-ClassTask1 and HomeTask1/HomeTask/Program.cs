// Task1

// DateTime now = DateTime.Now;
// Console.WriteLine("Year: " + now.Year);
// Console.WriteLine();

// Console.WriteLine("Month: " + now.Month);
// Console.WriteLine();

// Console.WriteLine("Day: " + now.Day);
// Console.WriteLine();

// Console.WriteLine("Hour: " + now.Hour);
// Console.WriteLine();

// Console.WriteLine("Minute: " + now.Minute);
// Console.WriteLine();

// Console.WriteLine("Second: " + now.Second);
// Console.WriteLine();

// Console.WriteLine("Millisecond: " + now.Millisecond);
// Console.WriteLine();

// Task2

// int count = 0;
// Console.WriteLine("Enter texts: ");
// for (; ; )
// {
//     string text = Console.ReadLine();
//     if (text == "end")
//     {
//         break;
//     }
//     count++;
// }
// Console.WriteLine("Count text: " + count);

// Task3

// using HomeTask;

// Gauge gauge = new Gauge();

// gauge.Enhance();
// gauge.Decrease();
// Console.WriteLine(gauge.Value);
// Console.WriteLine(gauge.Full());

// Task4

using HomeTask;

Counter counter1 = new Counter();
Counter counter2 = new Counter(10);
counter1.Increase(10);
counter1.Decrease(8);
counter2.Increase();
counter2.Decrease();
Console.WriteLine(counter1.Value);
Console.WriteLine(counter2.Value);

// Task5
// using HomeTask;

// PaymentTerminal terminal = new PaymentTerminal();
// PaymentCard card = new PaymentCard(20);

// terminal.EatLunch(card);
// Console.WriteLine(card.Balance); 

// double izmeneniya = terminal.DrinkCoffee(10);
// Console.WriteLine(izmeneniya); 

// terminal.AddMoneyToCard(card, 50);
// Console.WriteLine(card.Balance); 