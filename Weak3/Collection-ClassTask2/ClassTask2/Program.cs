var employees = new List<Employee>()
{
    new Employee()
    {
        Id = 1,
        FirstName = "Alijon",
        LastName = "Zabirov",
        Age = 24,
        PhoneNumber = "881667007",
        Salary = 4000
    },
    new Employee()
    {
        Id = 2,
        FirstName = "Nurullo",
        LastName = "Sulaymonov",
        Age = 30,
        PhoneNumber = "908765432",
        Salary = 8000
    },
    new Employee()
    {
        Id = 3,
        FirstName = "Shodmon",
        LastName = "Inoyatzoda",
        Age = 26,
        PhoneNumber = "987009988",
        Salary = 7800
    },
};

//  Section-3
var newEmployees = new List<Employee>
{
    new Employee
    {
        Id = 4,
        FirstName = "Shahrom",
        LastName = "Jumaev",
        Age = 19,
        PhoneNumber = "077616336",
        Salary = 77777
    },
    new Employee
    {
        Id = 5,
        FirstName = "Abdurahmon",
        LastName = "Jumaev",
        Age = 33,
        PhoneNumber = "048400400",
        Salary = 9999
    }
};

employees.AddRange(newEmployees);
foreach (var employee in employees)
{
    Console.WriteLine($"FirstName: {employee.FirstName} | LastName: {employee.LastName} | Age: {employee.Age}");
}

Console.WriteLine();
Console.WriteLine("---------------------");
Console.WriteLine();

//  Section-4

var povozrastanie = employees.OrderBy(employee => employee.Salary);
foreach (var employee in povozrastanie)
{
    Console.WriteLine($"FirstName: {employee.FirstName} | LastName: {employee.LastName} | Age: {employee.Age} | Salary: {employee.Salary}");
}

Console.WriteLine();
Console.WriteLine("+++++++++++++++++++++++");
Console.WriteLine();

//  Section-5

var udalit = employees.RemoveAll(employee => employee.Age < 25);
foreach (var employee in employees)
{
    Console.WriteLine($"FirstName: {employee.FirstName} | LastName: {employee.LastName} | Age: {employee.Age}");
}
Console.WriteLine();
Console.WriteLine("************************");
Console.WriteLine();

//  Section-6

var find1 = employees.FindAll(employee => employee.Salary > 5000);
foreach (var employee in employees)
{
    Console.WriteLine($"FirstName: {employee.FirstName} | LastName: {employee.LastName} | Age: {employee.Age} | Salary: {employee.Salary}");
}
Console.WriteLine();
Console.WriteLine("||||||||||||||||||||||||||");
Console.WriteLine();

//  Section 7

var find2 = employees.FirstOrDefault(employee => employee.Id == 3);
if (find2 != null)
{
    employees.Remove(find2);
    Console.WriteLine($"Udalit wid: {find2.LastName} | {find2.LastName}");
}

else
{
    Console.WriteLine("Nabday i kheli korgar");
}
Console.WriteLine();
Console.WriteLine("Boqimonda: ");
Console.WriteLine();
foreach (var employee in employees)
{
    Console.WriteLine($"FirstName: {employee.FirstName} | LastName: {employee.LastName} | Age: {employee.Age} | Salary: {employee.Salary}");
}
Console.WriteLine();
Console.WriteLine("-----------------------");
Console.WriteLine();

//  Section-8

var exist = employees.Exists( employee => employee.FirstName == "Jura");
if (!exist)
{
    employees.Insert(0, new Employee{FirstName = "Jura"});
    Console.WriteLine("Jurara dar avval dobavit kardem.");
}

else
{
    Console.WriteLine("Jura ezhe hast");
}
Console.WriteLine();
Console.WriteLine("All of them: ");
Console.WriteLine();
foreach (var employee in employees)
{
    Console.WriteLine($"FirstName: {employee.FirstName} | LastName: {employee.LastName} | Age: {employee.Age} | Salary: {employee.Salary}");
}
Console.WriteLine();
Console.WriteLine("+++++++++++++++++++++");
Console.WriteLine();

//  Section-9

var newEmployeess = new List<Employee>
{
    new Employee
    {
        Id = 4,
        FirstName = "Akbar",
        LastName = "Jumaev",
        Age = 30,
        PhoneNumber = "123456789",
        Salary = 10000
    },
    new Employee
    {
        Id = 5,
        FirstName = "Abdulloh",
        LastName = "Jumaev",
        Age = 35,
        PhoneNumber = "987654321",
        Salary = 20000
    },
    new Employee
    {
        Id = 6,
        FirstName = "Hamid",
        LastName = "Jumaev",
        Age = 40,
        PhoneNumber = "777777777",
        Salary = 25000
    }
};

employees.InsertRange(3, newEmployeess);
foreach (var employee in employees)
{
    Console.WriteLine($"FirstName: {employee.FirstName} | LastName: {employee.LastName} | Age: {employee.Age} | Salary: {employee.Salary}");
}
Console.WriteLine();
Console.WriteLine("**********************");
Console.WriteLine();

//  Section-10

var poubivaniu = employees.OrderByDescending( employee => employee.Salary).ToList();
Console.WriteLine("Descending order:");
foreach (var employee in poubivaniu)
{
    Console.WriteLine($"FirstName: {employee.FirstName} | LastName: {employee.LastName} | Age: {employee.Age} | Salary: {employee.Salary}");
}
public class Employee
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public decimal Salary { get; set; }

    public Employee() { }

    public Employee(string name, string surname)
    {
        FirstName = name;
        LastName = surname;
    }

    public int GetBirthYear()
    {
        return DateTime.Now.Year - Age;
    }
}