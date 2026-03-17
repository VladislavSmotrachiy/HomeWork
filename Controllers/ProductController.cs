using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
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
        public ActionResult GetAll()
        {
            var products = productService.GetAll();
            return Ok(products);
        }


    }


}