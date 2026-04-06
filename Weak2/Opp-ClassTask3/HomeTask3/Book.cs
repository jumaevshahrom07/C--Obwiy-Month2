using System;

namespace HomeTask3;

public class Book
{
    public string _title = "";
    public string _author = "";
    public int _year;

    public Book(string title, string author, int year)
    {
        _title = title;
        _author = author;
        _year = year;
    }

    public void GetInfo()
    {
        Console.WriteLine($"{_title} : Агар ҷавонӣ медонист…, {_author}: Башир Усмон, Соли нашр: {_year}");
    }

    public bool IsPublishedRecently()
    {
        if (_year > 2010)
        {
            return true;
        }

        else
        {
            return false;
        }
    }
}
