using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Routing.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        //[HttpGet("all/{id:int}")] //for constrains
        [HttpGet("all")]
        public IActionResult GetAllProducts()
        {
            var products = new[]
            {
                new { Id = 1, Name = "Product 1",},
                new { Id = 2, Name = "Product 2",},
                new { Id = 3, Name = "Product 3",}
            };
            return Ok(products);
        }
    }
}
