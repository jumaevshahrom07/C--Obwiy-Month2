using System;

namespace HomeTask3;

public class Date
{
    int _day;
    int _month;
    int _year;

    public Date(){}
    
    public Date(int day)
    {
        _day = day;
    }

    public Date(int day, int month)
    {
        _day = day;
        _month = month;
    }

    public Date(int day, int month, int year)
    {
        _day = day;
        _month = month;
        _year = year;
    }

    public void SetDate(int day, int month, int year)
    {
        _day = day;
        _month = month;
        _year = year;
    }

    public int GetDay()
    {
        return _day;
    }

    public int GetMonth()
    {
        return _month;
    }

    public int GetYear()
    {
        return _year;
    }

    public string DateToString()
    {
        return $"{_day}/{_month}/{_year}";
    }
}
