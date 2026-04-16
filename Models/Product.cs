using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization.Infrastructure;

namespace AspShopMVP.Models
{
    public class Product
    {
        public Guid ID { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

         public string Image { get; set; } = string.Empty;

         public bool IsDelete { get; set; } = false;

         Product() {
            ID = Guid.NewGuid();
        }



    }
}