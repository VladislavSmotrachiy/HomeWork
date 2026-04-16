using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AspShopMVP.Models;
using AspShopMVP.Service.ProductService;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AspShopMVP.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductController : Controller
    {
        private ProductService productService;

        public ProductController()
        {
            productService = new ProductService();

        }

        [HttpGet("GetAll")]
        public IActionResult GetAll()
        {
            var products = productService.GetAll();
            return Ok(products);
        }


        [HttpGet("GetById")]

        public IActionResult Get(Guid id)
        {
            var product = productService.TryGetById(id);
            return Ok(product);
        }
        [HttpPost("Create")]

        public IActionResult Create(Product product)
        {
           productService.Create(product);
           return  Ok("Продукт добавлен");
        }




    }


}