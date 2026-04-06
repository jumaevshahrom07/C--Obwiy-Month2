namespace ClassTask1;

public class StoreOrder : Order
{
    public override decimal CalculateTotal()
    {
        decimal total = 0;
        foreach (var item in products)
        {
            total += item.Price * item.Quantity;
        }

        var applyDiscount = ApplyDiscount(total);
        Total = applyDiscount;
        return applyDiscount;
    }
}
