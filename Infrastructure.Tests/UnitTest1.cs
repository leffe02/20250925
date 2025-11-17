using System;
using System.IO;
using System.Linq;
using Infrastructure.Models;
using Infrastructure.Services;
using Xunit;

namespace Infrastructure.Tests
{
    public class ProductServiceTests
    {
        [Fact]
        public void AddProductToList_ValidInput_ProductAdded()
        {
            var service = new ProductService();
            service.AddProductToList("Testa Produkten", 99.99m);
            var products = service.GetAllProducts();
            //Assert
            Assert.Single(products);
            Assert.Equal("Testa Produkten", products[0].Name);
            Assert.Equal(99.99m, products[0].Price);
            Assert.NotEqual(Guid.Empty,products[0].Id);

        }
        [Theory]
        [InlineData(null, 10.0)]
        [InlineData("", 10.0)]
        [InlineData(" ", 10.0)]

        public void AddProductToList_InvalidName_DoesNotAddProduct(string? name, decimal price)
        {
            var service = new ProductService();
            service.AddProductToList(name!, price); //Använder ! för att det inte ska vara null där
            Assert.Empty(service.GetAllProducts());
        }
        [Fact]
        public void AddProductToList_NegativePrice_DoesNotAddProduct() // ogiltigt inmatat tal ger inte en produkt
        {
            var service = new ProductService();
            service.AddProductToList("Testa produkten", -9.0m);
            Assert.Empty(service.GetAllProducts());

        }
        [Fact]
        public void AddProductToList_WithProductObject_AddsProduct()
        {
            var service = new ProductService();
            var product = new Product
            {
                Name = "Test Product",
                Price = 49.99m
            };
            service.AddProductToList(product.Name, product.Price);
            var products = service.GetAllProducts();
            Assert.Single(products);
            Assert.Equal(product.Name, products[0].Name);
            Assert.Equal(product.Price, products[0].Price);
            
        }



    }
}
