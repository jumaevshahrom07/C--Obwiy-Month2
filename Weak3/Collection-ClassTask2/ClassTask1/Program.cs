var orders = new List<Order>()
{
    new Order
    {
        Id = 1,
        CustomerName = "Alijon",
        TotalAmount = 1200,
        ItemsCount = 3,
        IsDelivered = false,
        CreatedAt = DateTime.Now.AddDays(-2)
    },
    new Order
    {
        Id = 2,
        CustomerName = "Zarina",
        TotalAmount = 4500,
        ItemsCount = 8,
        IsDelivered = true,
        CreatedAt = DateTime.Now.AddDays(-10)
    },
    new Order
    {
        Id = 3,
        CustomerName = "Farrukh",
        TotalAmount = 900,
        ItemsCount = 1,
        IsDelivered = false,
        CreatedAt = DateTime.Now.AddDays(-1)
    },
    new Order
    {
    Id = 4,
    CustomerName = "Shahrom",
    TotalAmount = 7777,
    ItemsCount = 2,
    IsDelivered = false,
    CreatedAt = DateTime.Now.AddDays(-10)
}
};

//  Section3
var deleveredOrders = orders.Where(x => x.IsDelivered == true).ToList();
Console.WriteLine("Delivered: ");
foreach (var order in deleveredOrders)
{
    Console.WriteLine(order.CustomerName);
}
Console.WriteLine();
Console.WriteLine("--------------------");
Console.WriteLine();

var pendingOrders = orders.Where(order => order.IsDelivered == false).ToList();
Console.WriteLine("Pending: ");
foreach (var order in pendingOrders)
{
    Console.WriteLine(order.CustomerName);
}
Console.WriteLine();
Console.WriteLine("++++++++++++++++++++");
Console.WriteLine();

//  Section4
Console.WriteLine("Before: ");
foreach (var item in orders)
{
    Console.WriteLine($"Id: {item.Id} | Customer: {item.CustomerName} | Items: {item.ItemsCount} | Amount: {item.TotalAmount}");
}

Console.WriteLine();
Console.WriteLine("********************");
Console.WriteLine();

foreach (var order in orders)
{
    if (order.TotalAmount > 5)
    {
        order.TotalAmount *= 1.1m;
    }
}

Console.WriteLine("\nAfter");
foreach (var item in orders)
{
    Console.WriteLine($"Id: {item.Id} | Customer: {item.CustomerName} | Items: {item.ItemsCount} | Amount: {item.TotalAmount}");
}

Console.WriteLine();
Console.WriteLine("||||||||||||||||||||");
Console.WriteLine();

//  Section5
Console.WriteLine($"До удаления: {orders.Count} заказов");
var udalit = orders.RemoveAll(order => order.IsDelivered == false && order.GetOrderAgeInDays() > 7);
Console.WriteLine($"Удалено: {udalit} заказов");
Console.WriteLine($"После удаления: {orders.Count} заказов");
foreach (var order in orders)
{
    Console.WriteLine(order.Id + " " + order.CustomerName + " " + order.TotalAmount);
}

Console.WriteLine();
Console.WriteLine("--------------------");
Console.WriteLine();

//  Section6
var maximum = orders.OrderByDescending(order => order.TotalAmount).First();
Console.WriteLine(maximum.Id + " " + maximum.CustomerName + " " + maximum.TotalAmount);

Console.WriteLine();
Console.WriteLine("++++++++++++++++++++");
Console.WriteLine();

//  Section7
var zamena = orders.FindIndex(order => order.Id == 3);
var newOrder = new Order
{
    Id = 3,
    CustomerName = "Abdurahmon",
    TotalAmount = 9999,
    ItemsCount = 7,
    IsDelivered = true,
    CreatedAt = DateTime.Now.AddDays(-2)
};
orders[zamena] = newOrder;

foreach (var order in orders)
{
    Console.WriteLine(order.Id + " " + order.CustomerName + " " + order.TotalAmount);
}

Console.WriteLine();
Console.WriteLine("*****************");
Console.WriteLine();

//  Section8
decimal sum = 0;
foreach (var raqam in orders)
{
    sum += raqam.TotalAmount;
}
decimal average = sum / orders.Count();
Console.WriteLine("The average value of all the elements in the list is: " + average);

Console.WriteLine();
Console.WriteLine("*****************");
Console.WriteLine();

//  Section 8
decimal averagee = orders.Average( order => order.TotalAmount);
Console.WriteLine("Средняя сумма: " + average);

Console.WriteLine();
Console.WriteLine("|||||||||||||||||||");
Console.WriteLine();

//  Section 9
var grouped = orders.GroupBy( order => order.IsDelivered);
foreach (var group in grouped)
{
    Console.WriteLine($"IsDelivered: {group.Key} | Количество: {group.Count()}");
}

Console.WriteLine();
Console.WriteLine("++++++++++++++++++++");
Console.WriteLine();

//  Section 10
var newlist = orders.Select( order => new
{
    order.CustomerName,
    order.TotalAmount
});

foreach (var order in newlist)
{
    Console.WriteLine($"Customer: {order.CustomerName}  Amount: {order.TotalAmount}");
}

public class Order
{
    public int Id;
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int ItemsCount { get; set; }
    public bool IsDelivered { get; set; }
    public DateTime CreatedAt { get; set; }

    public Order() { }

    public Order(string customerName, decimal totalAmount)
    {
        CustomerName = customerName;
        TotalAmount = totalAmount;
    }

    public int GetOrderAgeInDays()
    {
        // return DateTime.Now.Subtract(CreatedAt).Days;
        return (DateTime.Now - CreatedAt).Days;
    }
}