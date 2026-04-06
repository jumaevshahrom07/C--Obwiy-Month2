using System.Data;

namespace Tasks;

public class Staff : Person
{
    private string _school = "";
    private double _pay;


    public Staff (string name, string address, string school, double pay) : base (name, address)
    {
        _school = school;
        _pay = pay;
    }

    public void Getschool()
    {
        Console.WriteLine($"School: {_school}");
    }

    public void SetSchool(string school)
    {
        _school = school;
    }

    public void GetPay()
    {
        Console.WriteLine($"Pay: {_pay}");
    }

    public void SetPay(double pay)
    {
        _pay = pay;
    }

    public override string ToString()
    {
        return $"Staff name = {GetName}, address  = {GetAddress} school = {Getschool} pay = {GetPay}";
    }
}