//ng Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using CarShopSharedLibrary.Contracts;

namespace CarShopServer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly Iproduct productService;

        public ProductController(Iproduct producService)
        {
            this.productService = producService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllProducts(bool featuredProducts)
        {
            var products = await productService.GetAllProducts(featuredProducts);
            return Ok(products);
        }
        [HttpPost]
        public async Task<IActionResult> AddProducts([FromBody] CarShopSharedLibrary.Models.Products models)
        {
            var response = await productService.AddProducts(models);
            if (!response.Flag)
            {
                return BadRequest(response.Message);
            }
            return Ok(response.Message);
        }
    }
}
