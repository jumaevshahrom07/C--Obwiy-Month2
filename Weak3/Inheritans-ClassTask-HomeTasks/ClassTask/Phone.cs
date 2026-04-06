namespace ClassTask;

public class Phone : Product
{
    public string Model { get; set; } = "";
    public int Memory { get; set; }

    public Phone( int id, string name, int price, string model, int memory ) : base( id, name, price )
    {
        Model = model;
        Memory = memory;
    }
}
