namespace Task3;

public class Library
{
    List<Book> _books = new List<Book>();

    public void AddBook(Book book)
    {
        _books.Add(book);
    }

    public void DisplayBooks()
    {
        foreach (var book in _books)
        {
            Console.WriteLine($"Id: {book.Id} | Title: {book.Title} | Author: {book.Author}");
        }
    }

    public bool UpdateBook(Book book)
    {
        foreach (var item in _books)
        {
            if (item.Id == book.Id)
            {
                item.Title = book.Title;
                item.Author = book.Author;
                return true;
            }
        }
        return false;
    }

    public bool DeleteBook(int id)
    {
        if (_books.Count == 0)
        {
            Console.WriteLine("Kitob nest kholiya!");
        }

        foreach (var item in _books)
        {
            if (item.Id == id)
            {
                _books.Remove(item);
                return true;
            }
        }
        return false;
    }

    public Book? SearchByTitle(string name)
    {
        foreach (var item in _books)
        {
            if (item.Title == name)
            {
                return item;
            }
        }
        return null;
    }

    public List<Book> SearchByAuthor(string author)
    {
        List<Book> newAuthor = new List<Book>();
        foreach (var item in _books)
        {
            if (item.Author == author)
            {
                newAuthor.Add(item);
            }
        }
        return newAuthor;
    }
}