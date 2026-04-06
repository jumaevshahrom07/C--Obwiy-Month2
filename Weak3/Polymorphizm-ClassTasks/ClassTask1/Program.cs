using ClassTask1;

OnlineOrder onlineOrder = new OnlineOrder();
onlineOrder.OrderNumber = 1;
onlineOrder.products = new List<Product>()
{
    new (50, 3),
    new (109, 2),
    new (55, 1)
};
onlineOrder.CalculateTotal();
onlineOrder.PrintOrderInfo();
StoreOrder storeOrder = new StoreOrder();
storeOrder.OrderNumber = 2;
storeOrder.products = new List<Product>()//423
{
    new(50, 3),
    new(109, 2),
    new(90, 6)  
};

storeOrder.CalculateTotal();
storeOrder.PrintOrderInfo();