namespace Task3;

public interface ILibrary
{
    void AddBook();
    void DisplaysBooks();
    bool UpdateBook();
    bool DeleteBook();
    Book SearchByTitle(string title);
    List<Book> SearchByAuthor(string author);
}
