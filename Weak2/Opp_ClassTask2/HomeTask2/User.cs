using System;

namespace HomeTask2;

public class User
{
    public string firstName = "";
    public string lastName = "";
    public string userName = "";
    public string userPassword = "";
    public bool IsLoggedIn;

    public void Login(string username, string password)
    {
        if  (userName == username && userPassword == password && userName.Length > 3 && userPassword.Length > 3 )
        {
            Console.WriteLine("User logged in successfully");
            IsLoggedIn = true;
        }

        else
        {
            Console.WriteLine("Your password and username is incorrect or small than 3.");
        }
    }

    public void Logout()
    {
        IsLoggedIn = false;
        Console.WriteLine("User logged out");
    }

    public string GetFullInfo()
    {
        return $"{firstName} {lastName} - {IsLoggedIn}";
    }
}
