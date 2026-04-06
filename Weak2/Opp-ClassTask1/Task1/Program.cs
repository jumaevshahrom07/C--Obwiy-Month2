using ClassDemo;

Order order1 = new Order();
order1.ProductName = "Iphone";
order1.Quantity = 2;
order1.TotalPrice = 25000.0m;

order1.ApplyDiscount(30);


Order order2 = new Order()
{
    ProductName = "Mackbook",
    Quantity = 1,
    TotalPrice = 8000.0m
};

order2.ApplyDiscount(30);

Console.WriteLine($"{order1.ProductName} {order1.TotalPrice}");
Console.WriteLine($"{order2.ProductName} {order2.TotalPrice}");