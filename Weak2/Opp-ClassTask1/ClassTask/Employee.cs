using System;

namespace Task2;

public class Employee
{
    public string FirstName = "";
    public string Lastname = "";
    public int Age;
    public string Position = "";
    public decimal Salary;


    public void SetSalary(decimal salary)
    {
        Salary = salary;
    }

    public decimal GetSalary()
    {
        return Salary;
    }

    public void GetInfo()
    {
        Console.WriteLine($"FirstName : {FirstName}");
        Console.WriteLine($"LastName : {Lastname}");
        Console.WriteLine($"Age : {Age}");
        Console.WriteLine($"Position : {Position}");
        Console.WriteLine($"Salary : {Salary}");
    }
}
