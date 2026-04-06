namespace ClassTask1;

public class OnlineOrder : Order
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

    public override decimal ApplyDiscount(decimal total)
    {
        if (total >= 100)
        {
            var natija = total - (total * 0.15m);
            natija += 5;
            return natija;
        }
        else
        {
            return total;
        }
    }
}
