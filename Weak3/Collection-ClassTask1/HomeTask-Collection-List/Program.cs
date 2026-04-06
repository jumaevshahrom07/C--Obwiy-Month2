// Task1

// List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
// int sum = numbers.Sum();
// Console.WriteLine("The sum of all the elements in the list is: " + sum);

// Task2

// List<string> words = new List<string> { "Hello", "World", "!" };
// string concat = string.Join(",  ", words);
// Console.WriteLine("The concatenated string is: " + concat);

// Task3

// List<DateTime> dates = new List<DateTime>
// {
//     new DateTime(2020, 10, 1),
//     new DateTime(2022, 8, 15),
//     new DateTime(2021, 4, 28)
// };
// dates.Sort();
// Console.WriteLine("The sorted dates are:");
// foreach (DateTime date in dates)
// {
//     Console.WriteLine(date.ToShortDateString());
// }

// Task4


// Variyanti - 1

// List<double> numbers = new List<double>{ 3.5, 2.7, 6.9, 1.2 };
// double average = numbers.Average();
// Console.WriteLine("The average value of all the elements in the list is: " + average);

// Variyant - 2

// List<double> numbers = new List<double>{ 3.5, 2.7, 6.9, 1.2 };
// double sum = 0;
// foreach (var raqam in numbers)
// {
//     sum += raqam;
// }
// double average = sum / numbers.Count();
// Console.WriteLine("The average value of all the elements in the list is: " + average);

// Task5


// Variyanti - 1

// List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
// List<int> evenNumbers = new List<int>();
// foreach (var number in numbers)
// {
//     if (number % 2 == 0)
//     {
//         evenNumbers.Add(number);
//     }
// }

// Console.Write("The filtered numbers are: ");

// foreach (int number in evenNumbers)
// {
//     Console.Write(number + " ");
// }

// Variyanti - 2

// List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
// List<int> evenNumbers = numbers.Where( n => n % 2 == 0 ).ToList();
// Console.Write("The filtered numbers are: ");
// foreach (int number in evenNumbers)
// {
//     Console.Write("[" + " " + number + " " + "]" + " ");
// }


// Task6

// List<bool> values = new List<bool>{ true, true, true };
// bool allTrue = values.All(t => t == true);
// Console.WriteLine("Are all the values in the list true? " + allTrue);

// Task7

//             Variyanti ba (RemoveAt)
// List<string> names = new List<string>{ "Shahrom", "Akbar", "Abdulloh", "Abdurahmon"};
// string removed = names[0];
// names.RemoveAt(0);
// Console.WriteLine("Removed: " + removed);

//             Variyanti (Remove)
// List<string> names = new List<string>{ "Shahrom", "Akbar", "Abdulloh", "Abdurahmon"};
// var udalit = names.Remove("Shahrom");
// Console.WriteLine("Ostalnie: " + string.Join(", " , names));
// Console.WriteLine("Udalit ?" + udalit);

//             Variyanti (RemoveAll)
// List<string> names = new List<string>{ "Shahrom", "Akbar", "Abdulloh", "Abdurahmon"};
// var udalit = names.RemoveAll(x => x.Length > 5);
// Console.WriteLine("Ostatok: " + string.Join(", " , names));
// Console.WriteLine("Wumorai udakit kardagiyo: " + udalit);

// Task8

//             Variyanti (Contains)
// List<string> names = new List<string>{ "Shahrom", "Akbar", "Abdulloh", "Abdurahmon"};
// var contains = names.Contains("Shahrom");
// Console.WriteLine("True or False:");
// Console.WriteLine(contains);

//             Variyanti (Exist) hast yo nest
// List<string> names = new List<string>{ "Shahrom", "Akbar", "Abdulloh", "Abdurahmon"};
// var exists = names.Exists(l => l.Length == 5);
// Console.WriteLine("Found name with 5 letters:");
// Console.WriteLine(exists);

//             Variyanti (Find) niwon meta hamu noma
// List<string> names = new List<string>{ "Shahrom", "Akbar", "Abdulloh", "Abdurahmon"};
// var find = names.Find(l => l.Length == 5);
// Console.WriteLine("Found name with 5 letters:");
// Console.WriteLine(find);

//             Variyanti (FindLast) hamu noma ay oxiron sar mekna koftanwa bad niwon meta
// List<string> names = new List<string>{ "Shahrom", "Akbar", "Abdulloh", "Abdurahmon"};
// var findlast = names.FindLast(l => l.Length == 10);
// Console.WriteLine("Found name with 10 letters:");
// Console.WriteLine(findlast);

//             Variyanti (FindAll) hamawa mekova agar bowa mebrora
// List<string> names = new List<string>{ "Shahrom", "Akbar", "Abdulloh", "Abdurahmon"};
// var findall = names.FindAll(l => l.Length == 5);
// Console.WriteLine("Found name with 5 letters:");
// Console.WriteLine(string.Join(", " , findall));


// Task9

//              Variyanti (Add)
// List<string> names = new List<string>{ "Shahrom" };
// names.Add("Akbar");
// Console.WriteLine("Dobavlen " + string.Join(", " , names));

//              Variyanti (AddRange)
// List<string> names = new List<string>{ "Shahrom" };
// names.AddRange(new string[] {"Akbar", "Abdulloh"});
// Console.WriteLine("Dobavlen " + string.Join(", " , names));

//              Variyanti (Insert)
// List<string> names = new List<string>{ "Shahrom" };
// names.Insert(0, "Abdurahmon");
// Console.WriteLine("Dobavlen " + string.Join(", " , names));

//              Variyanti(InsertRange)
// List<string> names = new List<string>{ "Shahrom" };
// names.InsertRange(0, new string[] {"Akbar", "Abdulloh", "Abdurahmon"});
// Console.WriteLine("Dobavlen " + string.Join(", " , names));


// Task10

// List<int> numbers = new List<int>();
// Random random = new Random();
// for (int i = 0; i < 5; i++)
// {
//     int randonNumber = random.Next(1, 5);
//     numbers.Add(randonNumber);
// }

// Console.WriteLine("RandomNumber: ");
// foreach (var number in numbers)
// {
//     Console.WriteLine(number);
// }