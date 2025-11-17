
using Infrastructure.Models;
using Infrastructure.Services;
using Infrastructure.Interfaces;


class program
{
    public static void Main(string[] args)
    {
        IProductService productService = new ProductService();
        string filePath = "products.json";
        productService.LoadFromFile(filePath);
        while (true)
        {
            Console.WriteLine("----MENY----");
            Console.WriteLine("Välj ett av alternativen nedan:");
            Console.WriteLine("1. Lägg till en produkt");
            Console.WriteLine("2. Visa alla produkterna");
            Console.WriteLine("3. Spara produkterna till en fil");
            Console.WriteLine("4. Avsluta programmet");
            var choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Console.WriteLine("Ange produktens namn:");
                    var name = Console.ReadLine();
                    Console.WriteLine("Ange priset:");
                    if (decimal.TryParse(Console.ReadLine(), out var price))
                    {
                        productService.AddProductToList(name!, price);
                    }
                    else
                    {
                        Console.WriteLine("Priset är ogiltigt.");
                    }
                    break;
                case "2":
                    productService.ShowProductsFromList();
                    break;
                case "3":
                    productService.SaveToFile(filePath);
                    Console.WriteLine("Produkterna är sparade");
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Valet är ogiltigt");
                    break;


            }
        }




    }
}
    



