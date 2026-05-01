using Microsoft.AspNetCore.Mvc;
using MyApi.Models;
using System.Linq; // The FirstOrDefault(), Where(), Select(), Any(), Count(), etc...

namespace MyApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        // Fake in-memory data (replace with DB in real apps)
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 1200 },
            new Product { Id = 2, Name = "Mouse", Price = 25 },
            new Product { Id = 3, Name = "Keyboard", Price = 60 }
        };

        // GET: api/products
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(products); // Similar to retrieving actual items from database
        }
    }
}