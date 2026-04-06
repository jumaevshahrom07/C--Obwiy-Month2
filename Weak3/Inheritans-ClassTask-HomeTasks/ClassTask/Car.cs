namespace ClassTask;

public class Car : Product
{
    public string Brand { get; set; } = "";
    public int HorsePower { get; set; }

    public Car( int id, string name, int price, string brand, int horsepower ) : base( id, name, price )
    {
        Brand = brand;
        HorsePower = horsepower;
    }
}
