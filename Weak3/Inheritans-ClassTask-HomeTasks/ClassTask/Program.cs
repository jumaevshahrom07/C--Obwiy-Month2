using ClassTask;
Product product = new Product(1, "TV", 7000);
Phone phone = new Phone(2, "Samsung", 200000, "Samsung S-26 Ultra", 256);
Car car = new Car(3, "Mersedes", 999999, "GLE-700", 900);

Shop shop = new Shop();
shop.AddProduct(product);
shop.AddProduct(phone);
shop.AddProduct(car);
shop.PrintProductList();
Console.WriteLine("--------------------");
shop.RemoveProduct(1);
shop.PrintProductList();
for (;;) 
{
    Console.WriteLine("\n1. Show Products");
    Console.WriteLine("2. Add Product");
    Console.WriteLine("3. Remove Product");
    Console.WriteLine("0. Exit");
    Console.Write("Choose: ");
    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            shop.PrintProductList();
            break;
        case 2:
            Console.Write("Enter Id: ");    
            int id = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Name: ");  
            string name = Console.ReadLine();
            Console.Write("Enter Price: "); 
            int price = Convert.ToInt32(Console.ReadLine());
            shop.AddProduct(new Product(id, name, price));
            Console.WriteLine("Product added!");
            break;
        case 3:
            Console.Write("Enter Id to remove: ");
            shop.RemoveProduct(Convert.ToInt32(Console.ReadLine()));
            break;
        case 0:
            return; 
        default:
            Console.WriteLine("Wrong choice!");
            break;
    }
}