using InventoryManagementApp.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagementApp.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private static List<ProductDto> products = new List<ProductDto>(){
    new ProductDto { Id = 1, Name = "Product A", Price = 10, Stock = 100 },
    new ProductDto { Id = 2, Name = "Product B", Price = 20, Stock = 50 }
};

        [HttpGet]
        public ActionResult<List<ProductDto>> Get() => products;

        [HttpGet("{id}")]
        public ActionResult<ProductDto> Get(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            return product;
        }

        [HttpPost]
        public IActionResult Create(ProductDto product)
        {
            product.Id = products.Count + 1;
            products.Add(product);
            return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, ProductDto updatedProduct)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();

            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            product.Stock = updatedProduct.Stock;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null) return NotFound();
            products.Remove(product);
            return NoContent();
        }
    }
}
