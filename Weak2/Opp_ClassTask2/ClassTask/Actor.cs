using System;

namespace ClassTask;

public class Actor
{
    string _fullName = "";
    int _age;
    string _gender = "";
    List<string> moviesPlayed = new List<string>();

    public Actor (){}

    public Actor(string fullname, int age, string gender)
    {
        _fullName = fullname;
        _age = age;
        _gender = gender;
    }

    public void AddMove(string moveTitle)
    {
        moviesPlayed.Add(moveTitle);
    }

    public List<string> GetMoviesPlayed()
    {
        return moviesPlayed;
    }

    public void SetFullName(string fullname)
    {
        _fullName = fullname;
    }

    public string GetFullName()
    {
        return _fullName;
    }

    public void SetAge(int age)
    {
        _age = age;
    }

    public int GetAge()
    {
        return _age;
    }

    public void SetGender(string gender)
    {
        _gender = gender;
    }

    public string GetGender()
    {
        return _gender;
    }
}
