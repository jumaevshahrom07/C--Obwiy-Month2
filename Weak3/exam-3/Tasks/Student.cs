namespace Tasks;

public class Student : Person
{
    private string _program = "";
    private int _year;
    private double _fee;


    public Student(string name, string address, string program, int year, double fee) : base (name, address)
    {
        _program = program;
        _year = year;
        _fee = fee;
    }

    public string GetProgram()
    {
        return _program;
    }

    public void SetProgram(string program)
    {
        _program = program;
    }

    public void GetYear()
    {
        Console.WriteLine($"Year: {_year}");
    }

    public void SetYear(int year)
    {
        _year = year;
    }

    public void GetFee()
    {
        Console.WriteLine($"Fee: {_fee}");
    }

    public void SetFee( double fee)
    {
        _fee = fee;
    }
    public override string ToString()
    {
        return $"Student name = {GetName}, address = {GetAddress} program = {GetProgram}, year = {GetYear}, fee = {GetFee}";
    }
}