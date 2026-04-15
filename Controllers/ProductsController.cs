using Microsoft.AspNetCore.Mvc;
using RedStore.Services;
using RedStore.Model;

namespace RedStore.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductsController(IProductService service)
        {
            _service = service;
        }

        // Get All Products
        [HttpGet]
        public ActionResult<List<Product>> GetAllProducts()
        {
            return Ok(_service.GetAllProducts());
        }

        // Get Product By Id
        [HttpGet("{id:int}")]
        public ActionResult<Product> GetProductById(int id)
        {
            var product = _service.GetProductById(id);

            if (product == null) return NotFound();

            return Ok(product);
        }

        // Create Product
        [HttpPost]
        public ActionResult<Product> CreateProduct([FromBody] Product product)
        {
            if (product == null) return BadRequest();

            _service.CreateProduct(product);

            // Return 201 with Location header to the new resource
            return CreatedAtAction(nameof(GetProductById), new { id = product.Id }, product);
        }

        // Update Product
        [HttpPut("{id:int}")]
        public ActionResult<Product> UpdateProduct(int id, [FromBody] Product updatedProduct)
        {
            var product = _service.GetProductById(id);

            if (product == null) return BadRequest();

            updatedProduct.Id = id;

            _service.UpdateProduct(updatedProduct);

            return Ok(updatedProduct);
        }

        // Delete Product
        [HttpDelete("{id:int}")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _service.GetProductById(id);

            if (product == null) return NotFound();
            
            _service.DeleteProduct(product);

            return NoContent();
        }
    }
}
