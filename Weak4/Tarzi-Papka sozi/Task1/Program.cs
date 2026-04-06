string path = "test.txt";

File.WriteAllText(path, "Привет, это мой файл!");

if (File.Exists(path))
{
    Console.WriteLine("Файл существует");

    FileInfo file = new FileInfo(path);

    Console.WriteLine($"Имя: {file.Name}");
    Console.WriteLine($"Размер: {file.Length} байт");
    Console.WriteLine($"Путь: {file.FullName}");
    
    Console.WriteLine($"Дата создания: {file.CreationTime}");
    Console.WriteLine($"Дата изменения: {file.LastWriteTime}");
    Console.WriteLine($"Дата доступа: {file.LastAccessTime}");
}

File.Copy(path, "copy.txt", true);
Console.WriteLine("Скопировали файл");
Console.ReadLine();

File.Move("copy.txt", "moved.txt", true);
Console.WriteLine("Переместили файл");
Console.ReadLine();

File.Delete("moved.txt");
Console.WriteLine("Удалили файл");
Console.ReadLine();

Console.WriteLine($"Текущая папка: {Directory.GetCurrentDirectory()}");