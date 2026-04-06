// using HomeTask3;

// Book book = new Book("SuperCar", "Shahrom", 2026);
// book.GetInfo();
// Console.WriteLine(book.IsPublishedRecently());


// using HomeTask3;
// Console.WriteLine("Yakum adada doxil kuned : ");
// double num1 = Convert.ToDouble(Console.ReadLine());
// Cicrle cicrle = new Cicrle(num1);
// Console.WriteLine($"Area = {cicrle.GetArea()}");
// Console.WriteLine($"Diameter = {cicrle.GetDiameter()}");
// Console.WriteLine($"Circumference = {cicrle.GetCircumference()}");


// using HomeTask3;

// Console.WriteLine("Ruzro doxil kuned : ");
// int day = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("Mohro doxil kuned : ");
// int month = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine("Solro dozil kuned : ");
// int year = Convert.ToInt32(Console.ReadLine());
// Date date = new Date(day, month, year);
// Console.WriteLine(date.GetDay());
// Console.WriteLine(date.GetMonth());
// Console.WriteLine(date.GetYear());
// Console.WriteLine(date.DateToString());

using HomeTask3;

BankAccount bankAccount = new BankAccount(1, 5000.00m, "Jumaev Shahrom");
bankAccount.Deposit(1000.00m);
bankAccount.WithDraw(200.00m);
bankAccount.FreezeAccount();
bankAccount.UnfreezeAccount();