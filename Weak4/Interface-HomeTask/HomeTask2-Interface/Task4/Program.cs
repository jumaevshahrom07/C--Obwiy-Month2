using Task4;

Library library = new Library("");

Book book1 = new Book("C#", "Jumaev Akbar", 2024);
Book book2 = new Book("C#-New", "Shahrom Jumaev", 2025);
Book book3 = new Book("C#-best", "Alijon Zabiri", 2026);

library.AddBook(book1);
library.AddBook(book2);
library.AddBook(book3);

library.PrintAllBooks();

library.SearchBook("C#");

library.RemoveBook(book2);

library.PrintAllBooks();

library.SearchBook("C#-New");

library.PrintAllBooks();