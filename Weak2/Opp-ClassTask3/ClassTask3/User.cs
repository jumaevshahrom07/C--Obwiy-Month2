using System;

namespace ClassTask3;

public class User
{
    public string _firstName = "";
    public string _lastName = "";
    public string _userName = "";
    public string _password = "";

    public User(string firstname, string lastname, string username, string password)
    {
        _firstName = firstname;
        _lastName = lastname;
        _userName = username;
        _password = password;
    }

    public void Login(string userName, string password)
    {
        if (userName == _userName && password == _password)
        {
            Console.WriteLine("You are succesfull.");
        }

        else
        {
            Console.WriteLine("Username or password are incorrect.");
        }
    }

    public void GetInfo()
    {
        Console.WriteLine($"FirstName : {_firstName}");
        Console.WriteLine($"LastName : {_lastName}");
        Console.WriteLine($"UserName : {_userName}");
        Console.WriteLine($"Password : {_password}");
    }
}
