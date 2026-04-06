namespace ClassDemo;

public class Order
{
    public string ProductName = "";
    public decimal TotalPrice;
    public int Quantity;

    public void ApplyDiscount(int discountPercent)
    {
        TotalPrice = TotalPrice - (TotalPrice * discountPercent / 100);
    }
}