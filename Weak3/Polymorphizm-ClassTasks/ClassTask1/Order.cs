namespace ClassTask1;

public abstract class Order
{
    public int OrderNumber { get; set; }

    public decimal Total { get; set; }

    public List<Product> products {get; set;} = [];

    public abstract decimal CalculateTotal();


    public virtual decimal ApplyDiscount(decimal total)
    {
        if (total >= 100)
        {
            return total * 0.9m;
        }

        else
        {
            return total;
        }
    }

    public void PrintOrderInfo()
    {
        Console.WriteLine($"{OrderNumber} {Total}");
    }
}
