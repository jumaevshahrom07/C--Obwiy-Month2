using Domain;
namespace Infrastructure;

public class ProductServices
{
    List<Product> products = new List<Product>();

    public List<Product> GetProducts()
    {
        return products;
    }

    public void CreateProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            Console.WriteLine("Name is empty");
            return;
        }

        if (product.Price <= 0)
        {
            Console.WriteLine("Price must be positive.");
            return;
        }

        if (product.Quantity <= 0)
        {
            Console.WriteLine("Quantity cannot be negative");
            return;
        }

        foreach (var item in products)
        {
            if(item.Id == product.Id)
            {
                Console.WriteLine();
            }
        }

        products.Add(product);
    }
}