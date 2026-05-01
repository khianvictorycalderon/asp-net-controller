using Microsoft.AspNetCore.Mvc;
using asp_net_controller.Models;
using System.Linq; // The FirstOrDefault(), Where(), Select(), Any(), Count(), etc...

namespace asp_net_controller.Controllers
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

        // GET: api/products/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
                return NotFound(new { message = "Product not found" });

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public IActionResult Create([FromBody] Product product)
        {
            product.Id = products.Any()
                ? products.Max(p => p.Id) + 1
                : 1;
            products.Add(product);

            return CreatedAtAction(
                nameof(GetById),
                new { id = product.Id },
                product
            );
        }

        // PATCH: api/products/{id}
        [HttpPatch("{id}")]
        public IActionResult Update(int id, [FromBody] Product updatedProduct)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            
            if (product == null)
                return NotFound();
            
            if (!string.IsNullOrEmpty(updatedProduct.Name))
                product.Name = updatedProduct.Name;

            if (updatedProduct.Price > 0)
                product.Price = updatedProduct.Price;

            return NoContent();
        }

        // DELETE: api/products/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
                return NotFound();

            products.Remove(product);

            return NoContent();
        }
    }
}