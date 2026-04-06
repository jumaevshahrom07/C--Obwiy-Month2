using Task3;

Book book1 = new Book()
{
    Id = 1,
    Title = "HTML",
    Author = "Shahrom"
};

Book book2 = new Book()
{
    Id = 2,
    Title = "C#",
    Author = "Alijon"
};

Book book3 = new Book()
{
    Id = 3,
    Title = "C++",
    Author = "Muhammad"
};

Library library = new Library();
library.AddBook(book1);
library.AddBook(book2);
library.AddBook(book3);

Console.WriteLine("All Books: ");
library.DisplayBooks();

Console.WriteLine();
Console.WriteLine("----------------");
Console.WriteLine();

Book updateBook  = new Book()
{
    Id = 3,
    Title = "JAVA",
    Author = "Ardawer"
};

Console.WriteLine("After Update:");

library.UpdateBook(updateBook);
library.DisplayBooks();

Console.WriteLine();
Console.WriteLine("----------------");
Console.WriteLine();

library.DeleteBook(3);
library.DisplayBooks();

Console.WriteLine();
Console.WriteLine("----------------");
Console.WriteLine();

var search1 = library.SearchByTitle("C#");

if (search1 == null)
{
    Console.WriteLine("Yoft nawud!");
}
else
{
    Console.WriteLine(search1.Title);
}

Console.WriteLine();
Console.WriteLine("----------------");
Console.WriteLine();

var search2 = library.SearchByAuthor("Alijon");
if (search2.Count == 0)
{
    Console.WriteLine("In namud vujud nadorad!");
}
else
{
    foreach (var item in search2)
    {
        Console.WriteLine("Title: " + item.Title + " | " + "Author: " + item.Author);
    }
}
