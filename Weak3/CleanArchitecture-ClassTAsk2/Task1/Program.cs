using Task1;

Person[] person = new Person[3];
Console.WriteLine("Person1 : ");
Console.Write("Name : ");
var name1 = Console.ReadLine();
Console.Write("Surname : ");
var surname1 = Console.ReadLine();
Console.Write("Age : ");
var age1 = Convert.ToInt32(Console.ReadLine());
person[0] = new Person()
{
    Id = 1,
    Name = name1,
    Surname = surname1,
    Age = age1
};

Console.WriteLine();
Console.WriteLine("----------------");
Console.WriteLine();

Console.Write("Person2 : ");
Console.Write("Name : ");
var name2 = Console.ReadLine();
Console.Write("Surname : ");
var surname2 = Console.ReadLine();
Console.Write("Age : ");
var age2 = Convert.ToInt32(Console.ReadLine());
person[1] = new Person()
{
    Id = 2,
    Name = name2,
    Surname = surname2,
    Age = age2
};

Console.WriteLine();
Console.WriteLine("------------------");
Console.WriteLine();

Console.WriteLine("Person3 : ");
Console.Write("Name : ");
var name3 = Console.ReadLine();
Console.Write("Surname : ");
var surname3 = Console.ReadLine();
Console.Write("Age : ");
var age3 = Convert.ToInt32(Console.ReadLine());
person[2] = new Person()
{
    Id = 3,
    Name = name3,
    Surname = surname3,
    Age = age3
};

Console.WriteLine();
Console.WriteLine("------------------");
Console.WriteLine();

Console.WriteLine("Person4 : ");
Console.Write("Name : ");
var name4 = Console.ReadLine();
Console.Write("Surname : ");
var surname4 = Console.ReadLine();
Console.Write("Age : ");
var age4 = Convert.ToInt32(Console.ReadLine());
person[3] = new Person()
{
    Id = 4,
    Name = name4,
    Surname = surname4,
    Age = age3
};

for (int i = 0; i < 3; i++)
{
    person[i].GetPeople();
}
