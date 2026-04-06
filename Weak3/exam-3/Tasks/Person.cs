namespace Tasks;

public class Person
{
    private string _name = "";
    private string _address = "";


    public Person(string name, string address)
    {
        _name = name;
        _address = address;
    }

    public void GetName()
    {
        Console.WriteLine($"Name: {_name}");
    }

    public void SetName(string name)
    {
        _name = name;
    }

    public void GetAddress()
    {
        Console.WriteLine($"Address: {_address}");
    }

    public void SetAddress(string address)
    {
        _address = address;
    }

    public virtual string ToString()
    {
        return $"Person name = {GetName}, address = {GetAddress}";
    }
}
