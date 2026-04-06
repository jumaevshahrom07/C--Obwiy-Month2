using Domain;
using Infrastructure;

var groupservices = new GroupServices();
var group1 = new Group()
{
    Id = 1,
    Name = "HTML",
    Description = "This is HTML group."
};

var group2 = new Group()
{
    Id = 2,
    Name = "C#",
    Description = "This is C# group."
};

groupservices.CreateGroup(group1);
groupservices.CreateGroup(group2);

foreach (var group in groupservices.GetGroups())
{
    Console.WriteLine($"{group.Id}\t {group.Name}\t {group.Description}");
}

Console.WriteLine();
groupservices.UpdateGroup(2, "Ardawer", "I am Ardewar");
foreach (var name in groupservices.GetGroups())
{
    Console.WriteLine($"{name.Id}\t {name.Name}\t {name.Description}");
}

Console.WriteLine();
groupservices.DeleteGroup(2);
foreach (var name in groupservices.GetGroups())
{
    Console.WriteLine($"{name.Id}\t {name.Name}\t {name.Description}");
}