// FileInfo file = new FileInfo("students.txt");

// if (!file.Exists)
// {
//     file.Create();
// }

// File.AppendAllText(file.FullName, "1|Alijon|20\n");
// File.AppendAllText(file.FullName, "2|Shahrom|22\n");

// Console.WriteLine("После CREATE:");
// Show(file.FullName);

// var lines = File.ReadAllLines(file.FullName);

// var updated = lines.Select(line =>
// {
//     if (line.StartsWith("1|"))
//     {
//         return "1|AliUpdated|25";
//     }
//     return line;
// });

// File.WriteAllLines(file.FullName, updated);

// Console.WriteLine("После UPDATE:");
// Show(file.FullName);

// void Show(string path)
// {
//     var lines = File.ReadAllLines(path);

//     foreach (var line in lines)
//     {
//         Console.WriteLine(line);
//     }

//     Console.WriteLine("-----");
// }

// bolo ay poyon farq mekna baroi poyon zapusk kardan bolo kommentirovatw kn!

using Task3;

User user = new User()
{
    Id = 1,
    FullName = "Shahrom"
};
User user1 = new User()
{
    Id = 2,
    FullName = "Akbar"
};
user.AddUser(user);
user.AddUser(user1);