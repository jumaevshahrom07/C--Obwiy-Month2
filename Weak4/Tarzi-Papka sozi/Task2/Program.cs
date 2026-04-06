// FileInfo fileInfo = new FileInfo("test.txt");
// if (!fileInfo.Exists)
// {
//     Console.ForegroundColor = ConsoleColor.DarkGreen;
//     fileInfo.Create().Close();
//     Console.WriteLine("Имя: " + fileInfo.Name);
//     Console.WriteLine("Полный путь: " + fileInfo.FullName);
//     Console.WriteLine("Размер: " + fileInfo.Length);
//     Console.WriteLine("Расширение: " + fileInfo.Extension);
//     Console.ResetColor();
//     Console.WriteLine("dhwdwuwdub2");
// }

FileInfo fileInfo = new FileInfo("test.txt");
if (!fileInfo.Exists)
{
    Console.ForegroundColor = ConsoleColor.Magenta;
    fileInfo.Create().Close();
    Console.WriteLine("Imya: " + fileInfo.Name);
    Console.WriteLine("Polniy variyant: " + fileInfo.FullName);
    Console.WriteLine("Razmer: " + fileInfo.Length);
    Console.WriteLine("Raswirenie: " + fileInfo.Extension);
    Console.ResetColor();
    Console.WriteLine("Creates text file");
}