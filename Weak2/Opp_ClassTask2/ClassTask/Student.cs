using System;

namespace ClassTask;

public class Student
{
    string _fullname = "";
    int _age;
    int _grade;

    public Student(){}

    public Student(string name, int age)
    {
        _fullname = name;
        _age = age;
    }

    public Student(string name, int age, int grade)
    {
        _fullname = name;
        _age = age;
        _grade = grade;
    }

    public void Study()
    {
        Console.WriteLine($"{_fullname} is studying");
    }

    public void SetGrade(int newGrade)
    {
        _grade = newGrade;
    }

    public int GetGrade()
    {
        return _grade;
    }
}
