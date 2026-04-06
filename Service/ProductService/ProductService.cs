using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AspShopMVP.Models;

namespace AspShopMVP.Service.ProductService
{
    public class ProductService
    {
        private List<Product> products = new List<Product>
    {

        new Product

        {
            ID = Guid.NewGuid(),
            Name = "Product1",
            Description = "Description1",
            Price = 1.00m,
            Image = "Image1"
            },

        new Product

        {
            ID = Guid.NewGuid(),
            Name = "Product2",
            Description = "Description2",
            Price = 2.00m,
            Image = "Image2"
            },

        new Product

        {

            ID = Guid.NewGuid(),
            Name = "Product3",
            Description = "Description3",
            Price = 3.00m,
            Image = "Image3"
            },
    };

        public List<Product> GetAll()
        {
            return products.Where(p => p.IsDelete == false).ToList();
        }

        public Product TryGetById(Guid id)
        {
            return products.FirstOrDefault(p => p.ID == id);

        }

        public void Create( Product product)
        {
            products.Add(product);
        }

         public void UpDate(Product product, Guid id)
        {
            
        }

        
    }
}