using Infrastructure.Interfaces;
using Infrastructure.Models;
using System.Text.Json;

namespace Infrastructure.Services;

public class ProductService : IProductService
{
    private readonly List<Product> _products = new();
    public void AddProductToList(string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Produknamnet kan inte vara tomt eller mellanslag");
            return;
        }
        if (price < 0)
        {
            Console.WriteLine("Priset måste vara större än noll");
            return;
        }
        var product = new Product
        {
            Name = name,
            Price = price

        };
        _products.Add(product);

        
    }

    public List<Product> GetAllProducts()
    {
        return _products;
    }
    public void ShowProductsFromList()
    {
       if (_products.Count == 0)
        {
            Console.WriteLine("Inga produkter finns i listan");
            //Return=Metoden slutar när det blir fel
            return;
        }
       foreach (var product in _products)
        {
            Console.WriteLine($"{product.Id} - {product.Name} - {product.Price} ");
        }

 
    }

    public void LoadFromFile(string filePath)
    {
        if (!File.Exists(filePath))
        {
            var json = File.ReadAllText(filePath);
            var loaded = JsonSerializer.Deserialize<List<Product>>(json);
            if (loaded != null)
            {
                _products.AddRange(loaded);
            }
        }
    }

    public void SaveToFile(string filePath)
    {
        File.WriteAllText(filePath, JsonSerializer.Serialize(_products, new JsonSerializerOptions { WriteIndented = true }));
    }

    public void AddProductToList(Product product)
    {
        _products.Add(product);
    }
}
