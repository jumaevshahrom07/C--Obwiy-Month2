namespace Task4;

class Library
{
    public string Name { get; set; }
    public List<Book> Books { get; set; }

    public Library()
    {
        Books = new List<Book>();
    }

    public Library(string name)
    {
        Name = name;
        Books = new List<Book>();
    }

    public void AddBook(Book book)
    {
        Books.Add(book);
        Console.WriteLine("Pilus 1 kitob: " + book);
    }

    public void RemoveBook(Book book)
    {
        Books.Remove(book);
        Console.WriteLine("Kitoba udalit kardem: " + book);
    }

    public Book SearchBook(string title)
    {
        foreach (Book book in Books)
        {
            if (book.Title == title)
            {
                return book;
            }
        }
        Console.WriteLine("Kitob yoft nawud: " + title);
        return null;
    }

    public void PrintAllBooks()
    {
        Console.WriteLine("Biblioteka: " + Name);
        foreach (Book book in Books)
        {
            Console.WriteLine(book);
        }
    }
}
