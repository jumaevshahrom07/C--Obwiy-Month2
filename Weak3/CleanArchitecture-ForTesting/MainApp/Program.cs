using Domain;
using Infrastructure;

GroupServices groupServices = new GroupServices();
Group group1 = new Group()
{
    Id = 1,
    Name = "HTML",
    Description = "This is HTML group"
};
Group group2 = new Group()
{
    Id = 2,
    Name = "C#",
    Description = "This is C# group"
};

groupServices.CreateGroup(group1);
groupServices.CreateGroup(group2);
foreach (var group in groupServices.GetGroups())
{
    Console.WriteLine($"{group.Id}");
}