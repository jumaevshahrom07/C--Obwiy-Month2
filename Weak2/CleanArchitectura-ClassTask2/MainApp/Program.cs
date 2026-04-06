using Domain;
using Domain.Model;
using Infrastructure;
using Infrastructure.Service;

StudentServices studentServices = new StudentServices();
Console.WriteLine("Student1 : ");
Console.Write("Name: ");
string name1 = Console.ReadLine();
Console.Write("Age: ");
int age1 = Convert.ToInt32(Console.ReadLine());
Student student1 = new Student()
{
    Id = 1,
    Name = name1,
    Age = age1
};


Console.WriteLine("Student2 : ");
Console.Write("Name: ");
string name2 = Console.ReadLine();
Console.Write("Age: ");
int age2 = Convert.ToInt32(Console.ReadLine());
Student student2 = new Student()
{
    Id = 2,
    Name = name2,
    Age = age2
};


Console.WriteLine("Student3 : ");
Console.Write("Name: ");
string name3 = Console.ReadLine();
Console.Write("Age: ");
int age3 = Convert.ToInt32(Console.ReadLine());
Student student3 = new Student()
{
    Id = 3,
    Name = name3,
    Age = age3
};

studentServices.CreateStudent(student1);
Console.WriteLine();
studentServices.CreateStudent(student2);
Console.WriteLine();
studentServices.CreateStudent(student3);

foreach (var item in studentServices.GetStudents())
{
    Console.WriteLine($"{item.Id}  {item.Name}  {item.Age}");
}


Console.WriteLine();
Console.WriteLine();

Console.WriteLine("Change Student: ");
Console.Write("Id: ");
int id4 = Convert.ToInt32(Console.ReadLine());

Console.Write("Name: ");
string name4 = Console.ReadLine();

Console.Write("Age: ");
int age4 = Convert.ToInt32(Console.ReadLine());

studentServices.UpdateStudent(id4, name4, age4);
foreach (var item in studentServices.GetStudents())
{
    Console.WriteLine();
    Console.WriteLine($"{item.Id}  {item.Name}  {item.Age}");
}

Console.WriteLine();
Console.WriteLine();

Console.WriteLine("Delete student: ");
Console.Write("Id: ");
int id = Convert.ToInt32(Console.ReadLine());
studentServices.DeleteStudent(id);
foreach (var item in studentServices.GetStudents())
{
    Console.WriteLine($"{item.Id}  {item.Name}  {item.Age}");
}