namespace Task2;

public class Person
{
    public string FirstName = "";
    public string LastName = "";
    public int Age;


    public string GetInfo()
    {
        return ($"{FirstName} {LastName} {Age}");
    }
}


