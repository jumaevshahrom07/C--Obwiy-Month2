// Task1

// try
// {
//     double num1 = Convert.ToDouble(Console.ReadLine());
//     double num2 = Convert.ToDouble(Console.ReadLine());
//     double result = num1 / num2;
//     Console.WriteLine($"Result: {result}");
// }
// catch (DivideByZeroException ex)
// {
//     Console.WriteLine($"Ba nol taqsim namewavad: {ex.Message}");
// }
// catch(FormatException ex)
// {
//     Console.WriteLine($"Boyad harf bowad raqam doxil kuned! {ex.Message}");
// }
// finally
// {
//     Console.WriteLine("Operation complated");
// }


// Task2

// DateTime dateTime = DateTime.Now;
// Console.WriteLine(dateTime.ToString("yyyy-MM-dd")); 
// Console.WriteLine(dateTime.ToString("hh:mm:ss")); 
// Console.WriteLine(dateTime.ToString("HH:mm:ss")); 


// Task3

// DateTime dateTime1 = new DateTime(2026, 03, 29);
// DateTime dateTime2 = DateTime.Now;
// TimeSpan raznica = dateTime2 - dateTime1;
// Console.WriteLine(raznica);


// Task4

// Console.WriteLine("Adadhoi az 1 to 12 vorid kuned: ");
// int raqam = Convert.ToInt32(Console.ReadLine());
// if (raqam >= 1 && raqam <= 12)
// {
//     Month month = (Month) raqam;
//     Console.WriteLine($"Month: {month}");
// }
// else
// {
//     Console.WriteLine("Owibka! boyad adad doxil kuned az 1 to 12.");
// }

// enum Month
// {
//     January = 1,
//     February,
//     March,
//     April,
//     May,
//     June,
//     July,
//     August,
//     September,
//     October,
//     November,
//     December
// }


// Task4

// Console.WriteLine("Yagon nomi mohro vorid kuned: ");
// string ?input = Console.ReadLine();
// if (Enum.TryParse(input, out Month month))
// {
//     Console.WriteLine($"Month: {month}");
// }
// else
// {
//     Console.WriteLine("Nomi mohro khato naviwted!");
// }



// enum Month
// {
//     January = 1,
//     February,
//     March,
//     April,
//     May,
//     June,
//     July,
//     August,
//     September,
//     October,
//     November,
//     December
// }

// Task5

// Console.Write("Namudi rangro doxil kuned: (red, green, blue): ");
// string color1 = Console.ReadLine().ToLower();

// if (Enum.TryParse(color1, true, out Color color))
// {
//     switch (color)
//     {
//         case Color.Red:
//             Console.WriteLine("RGB: (255, 0, 0)");
//             break;

//         case Color.Green:
//             Console.WriteLine("RGB: (0, 255, 0)");
//             break;

//         case Color.Blue:
//             Console.WriteLine("RGB: (0, 0, 255)");
//             break;
        
//         default:
//         Console.WriteLine("In rang vujud nadorad!");
//         break;
//     }
// }
// else
// {
//     Console.WriteLine("In rang vujud nadorad!");
// }

// enum Color
// {
//     Red,
//     Green,
//     Blue
// }


// Task6

// DateTime now = DateTime.Now;
// Console.WriteLine("Now: " + now);

// Console.WriteLine();
// Console.WriteLine("--------------------");
// Console.WriteLine();

// DateTime utcNow = DateTime.UtcNow;
// Console.WriteLine("UtcNow: " + utcNow); // raznica 7 soat;

// Console.WriteLine();
// Console.WriteLine("--------------------");
// Console.WriteLine();

// DateTime addTicks = now.AddTicks(1);
// Console.WriteLine("AddTicks: " + addTicks);

// Console.WriteLine();
// Console.WriteLine("--------------------");
// Console.WriteLine();

// DateTime addMicrosecunds = now.AddMicroseconds(1);
// Console.WriteLine("AddMicrosecunds: " + addMicrosecunds);

// Console.WriteLine();
// Console.WriteLine("--------------------");
// Console.WriteLine();

// DateTime addMilliseconds = now.AddMilliseconds(1);
// Console.WriteLine("AddMilliseconds: " + addMilliseconds);

// Console.WriteLine();
// Console.WriteLine("--------------------");
// Console.WriteLine();

// DateTime addSeconds = now.AddSeconds(1);
// Console.WriteLine("AddSeconds: " + addSeconds);

// Console.WriteLine();
// Console.WriteLine("--------------------");
// Console.WriteLine();

// DateTime addMinut = now.AddMinutes(1);
// Console.WriteLine("AddMinut: " + addMinut);

// Console.WriteLine();
// Console.WriteLine("--------------------");
// Console.WriteLine();

// DateTime addHour = now.AddHours(1);
// Console.WriteLine("AddHour: " + addHour);

// Console.WriteLine();
// Console.WriteLine("--------------------");
// Console.WriteLine();

// DateTime tomorrow = now.AddDays(1);
// Console.WriteLine("Tomorrow: " + tomorrow);

// Console.WriteLine();
// Console.WriteLine("--------------------");
// Console.WriteLine();

// DateTime addMonth = now.AddMonths(1);
// Console.WriteLine("AddMonth: " + addMonth);

// Console.WriteLine();
// Console.WriteLine("--------------------");
// Console.WriteLine();

// DateTime addYears = now.AddYears(1);
// Console.WriteLine("AddYears: " + addYears);

// Task7

// DateTime dateTime1 = new DateTime(2026, 3, 30, 11, 55, 15, 25);


// Console.WriteLine("Ticks: " + dateTime1.Ticks);
// Console.WriteLine();
// Console.WriteLine("===================");
// Console.WriteLine();

// Console.WriteLine("Microsecond: " + dateTime1.Microsecond);
// Console.WriteLine();
// Console.WriteLine("===================");
// Console.WriteLine();

// Console.WriteLine("Millisecond: " + dateTime1.Millisecond);
// Console.WriteLine();
// Console.WriteLine("===================");
// Console.WriteLine();

// Console.WriteLine("Minute: " + dateTime1.Minute);
// Console.WriteLine();
// Console.WriteLine("===================");
// Console.WriteLine();

// Console.WriteLine("Hour: " + dateTime1.Hour);
// Console.WriteLine();
// Console.WriteLine("===================");
// Console.WriteLine();

// Console.WriteLine("Day: " + dateTime1.Day);
// Console.WriteLine();
// Console.WriteLine("===================");
// Console.WriteLine();

// Console.WriteLine("Month: " + dateTime1.Month);
// Console.WriteLine();
// Console.WriteLine("===================");
// Console.WriteLine();

// Console.WriteLine("Year: " + dateTime1.Year);
// Console.WriteLine();
// Console.WriteLine("===================");
// Console.WriteLine();

// Console.WriteLine("DayOfWeek: " + dateTime1.DayOfWeek);
// Console.WriteLine();
// Console.WriteLine("===================");
// Console.WriteLine();

// Console.WriteLine("DayOfYear: " + dateTime1.DayOfYear);
// Console.WriteLine();
// Console.WriteLine("===================");
// Console.WriteLine();

// Console.WriteLine("TimeOfDay: " + dateTime1.TimeOfDay);
// Console.WriteLine();
// Console.WriteLine("===================");
// Console.WriteLine();