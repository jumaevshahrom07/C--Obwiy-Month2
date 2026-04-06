// Task1

// List<int> numbers = new List<int>{ 5, 2, 9, 1, 7 };
// var maxnumber = numbers.Max();
// Console.WriteLine("Maximum: " + maxnumber);      

// Task2

// List<int> numbers = new List<int>{ 5, 2, 9, 1, 7 };
// var minimum = numbers.Min();
// Console.WriteLine("Minimum: " + minimum);

// Task3

// List<int> numbers = new List<int>{1, 6, 8, 3, 10};
// var count = numbers.Count(n => n > 5);
// Console.WriteLine("Count: " + count);

// Task4

// List<int> numbers = new List<int>{ 1, 2, 3, 4 };
// numbers.Reverse();
// Console.WriteLine("Reversed: " + string.Join(", " , numbers));

// Task5

// List<int> numbers = new List<int>{ 1, 2, 3, 4, 5 };
// var udalit = numbers.RemoveAll(n => n < 3);
// Console.WriteLine("Removed count number: " + udalit);
// Console.WriteLine("Ostalnie: " + string.Join(", " , numbers));

// Task6

// Variyanti - 1
// List<string> words = new List<string>{ "hello", "world!" };
// var upperWords = words.Select(w => w.ToUpper());
// Console.WriteLine("ToUppered: " + string.Join(", " , upperWords));

// Variyanti - 2

// List<string> words = new List<string>{ "hello", "world" };
// List<string> upperwords = new List<string>();
// foreach (var word in words)
// {
//     upperwords.Add(word.ToUpper());
// }
// Console.WriteLine("ToUppered: " + string.Join(", " , upperwords));

// Task7

// Variyanti - 1
// List<string> words = new List<string>{ "hi", "programming", "code" };
// var longest = words.MaxBy(w => w.Length);
// Console.WriteLine(longest);

// Variyanti - 2
// List<string> words = new List<string>{ "hi", "programming", "code" };
// string longest = words.OrderByDescending(w => w.Length).First();
// Console.WriteLine(longest);

// Variyanti - 3
// List<string> words = new List<string>{"hi", "programming", "code"};
// string longest = words[0];
// foreach (var word in words)
// {
//     if (word.Length > longest.Length)
//     {
//         longest = word;
//     }
// }
// Console.WriteLine("Longest number: " + string.Join(" ", longest));


// Task8

// List<string> words = new List<string>{ "apple", "banana", "avocado" };
// int count = words.Count(w => w.StartsWith("a"));
// Console.WriteLine("Count: " + count);

// Task9

// List<string> words = new List<string>{ "zebra", "apple", "cat" };
// words.Sort();
// foreach (var item in words)
// {
//     Console.Write(item + ", ");
// }


// Task10

// List<string> words = new List<string>{ "hello", "world" };
// bool exists = words.Contains("hello");
// Console.WriteLine("Exist: " + exists);


// Task11



// Task11

// List<Student> students = new List<Student>
// {
//     new Student { Id = 1, Name = "Shahrom",   Age = 19 },
//     new Student { Id = 2, Name = "Akbar",     Age = 17 },
//     new Student { Id = 3, Name = "Abdulloh",  Age = 14 }
// };

// foreach (var student in students)
// {
//     Console.WriteLine(student.Name);
// }

// public class Student
// {
//     public int Id   { get; set; }
//     public string Name { get; set; }
//     public int Age  { get; set; }
// }

// Task12

// List<Student> students = new List<Student>
// {
//     new Student { Id = 1, Name = "Shahrom",   Age = 19 },
//     new Student { Id = 2, Name = "Akbar",     Age = 17 },
//     new Student { Id = 3, Name = "Abdulloh",  Age = 14 }
// };
// var result = students.Where(w => w.Age > 18);
// foreach (var student in result)
// {
//     Console.WriteLine($"{student.Name} - {student.Age}");
// }

// public class Student
// {
//     public int Id { get; set; }
//     public string? Name { get; set; }
//     public int Age { get; set; }
// }


// Task13

// List<Student> students = new List<Student>
// {
//     new Student { Id = 1, Name = "Shahrom",   Age = 19 },
//     new Student { Id = 2, Name = "Akbar",     Age = 17 },
//     new Student { Id = 3, Name = "Abdulloh",  Age = 14 }
// };
// var oldest = students.MaxBy(w => w.Age);
// Console.WriteLine($"{oldest.Name} {oldest.Age}");

// public class Student
// {
//     public int Id { get; set; }
//     public string? Name { get; set; }
//     public int Age { get; set; }
// }

// Task14

// List<Student> students = new List<Student>
// {
//     new Student { Id = 1, Name = "Shahrom",   Age = 19 },
//     new Student { Id = 2, Name = "Akbar",     Age = 17 },
//     new Student { Id = 3, Name = "Abdulloh",  Age = 14 }
// };
// foreach (var student in students)
// {
//     student.Age++;
// }

// foreach (var student in students)
// {
//     Console.WriteLine($"{student.Name} {student.Age}");
// }

// public class Student
// {
//     public int Id { get; set; }
//     public string? Name { get; set; }
//     public int Age { get; set; }
// }

// Task15

// List<Student> students = new List<Student>
// {
//     new Student { Id = 1, Name = "Shahrom",   Age = 19 },
//     new Student { Id = 2, Name = "Akbar",     Age = 17 },
//     new Student { Id = 3, Name = "Abdulloh",  Age = 14 }
// };
// var udalit = students.RemoveAll(year => year.Age < 16);

// foreach (var student in students)
// {
//     Console.WriteLine($"{student.Name} {student.Age}");
// }

// public class Student
// {
//     public int Id { get; set; }
//     public string? Name { get; set; }
//     public int Age { get; set; }
// }


// Task16

// List<DateTime> dates = new List<DateTime>
// {
//     new DateTime(2025, 01, 31),
//     new DateTime(2025, 5, 16),
//     new DateTime(2026, 7, 22),    
//     new DateTime(2026, 12, 31), 
//     new DateTime(2027, 3, 22)   
// };

// var result = dates.Where(d => d > DateTime.Today);

// foreach (var date in result)
// {
//     Console.WriteLine(date.ToShortDateString());
// }


// Task17

// List<DateTime> dates = new List<DateTime>
// {
//     new DateTime(2025, 01, 31),
//     new DateTime(2025, 5, 16),
//     new DateTime(2026, 7, 22),  
//     new DateTime(2026, 12, 31), 
//     new DateTime(2027, 3, 22)   
// };
// var oldest = dates.Min();
// Console.WriteLine(oldest.ToShortDateString());


// Task18

// List<DateTime> dates = new List<DateTime>
// {
//     new DateTime(2025, 01, 31),
//     new DateTime(2025, 5, 16),
//     new DateTime(2026, 7, 22),  
//     new DateTime(2026, 12, 31), 
//     new DateTime(2027, 3, 22)   
// };

// var result = dates.OrderByDescending(d => d);
    
// foreach (var date in result)
// {
//     Console.WriteLine(date.ToShortDateString());
// }

// Task18 --Ziyodwavi--

// List<DateTime> dates = new List<DateTime>
// {
//     new DateTime(2025, 01, 31),
//     new DateTime(2025, 5, 16),
//     new DateTime(2026, 7, 22),  
//     new DateTime(2026, 12, 31), 
//     new DateTime(2027, 3, 22)   
// };

// var result = dates.OrderBy(d => d);

// foreach (var date in result)
// {
//     Console.WriteLine(date.ToShortDateString());
// }

// Task19

// List<DateTime> dates = new List<DateTime>
// {
//     new DateTime(2026, 3, 16),
//     new DateTime(2026, 3, 18),
//     new DateTime(2026, 3, 20),
//     new DateTime(2026, 3, 22),
//     new DateTime(2026, 2, 01),
// };

// int count = dates.Count(d => d >= DateTime.Now.AddDays(-7));

// Console.WriteLine($"Результат: {count}");

// Task20

// var dates = new List<DateTime>
// {
//     new DateTime(2026, 3, 16),
//     new DateTime(2026, 3, 18),
//     new DateTime(2026, 3, 20),
//     new DateTime(2026, 3, 22),
//     new DateTime(2026, 2, 01),
// };

// List<string> result = dates.Select(d => d.ToString("yyyy-MM-dd")).ToList();

// foreach (var s in result)
// {
//     Console.WriteLine(s);
// }