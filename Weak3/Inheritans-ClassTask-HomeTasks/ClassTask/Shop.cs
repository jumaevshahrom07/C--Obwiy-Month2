namespace ClassTask;

public class Shop
{
    List<Product> products = new List<Product>();

    public void AddProduct(Product product)
    {
        products.Add(product);
    }

    public void RemoveProduct(int id)
    {
        var find = products.Find( product => product.Id == id);
        if (find == null)
        {
            Console.WriteLine("Product not found!");
            return;
        }
        products.Remove(find);
    }

    public void PrintProductList()
    {
        foreach (var item in products)
        {
            Console.WriteLine($"Id: {item.Id} | Name: {item.Name} | Price: {item.Price}");
        }
    }
}
