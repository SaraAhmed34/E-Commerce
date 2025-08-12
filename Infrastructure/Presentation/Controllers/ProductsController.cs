

using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace Presentation.Controllers
{

    public class ProductsController(IServiceManager serviceManager) : APIController
    {
        [HttpGet]
        public async Task<ActionResult<PaginatedResponse<ProductResponse>>>
            GetAllProducts([FromQuery]ProductQueryParameters queryParameters)
        {
            //throw new Exception("Test");
            var products = await serviceManager.ProductService.GetAllProductsAsync(queryParameters);
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductResponse>>GetProduct(int id)
        {
            var product = await serviceManager.ProductService.GetProductsAsync(id);
            return Ok(product);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("brands")]
        public async Task<ActionResult<IEnumerable<BrandResponse>>> GetBrands()
        {
            //var email = User.FindFirstValue(ClaimTypes.Email);
            var brands = await serviceManager.ProductService.GetBrandAsync();
            return Ok(brands);
        }

        [HttpGet("types")]
        public async Task<ActionResult<IEnumerable<TypeResponse>>> GetTypes()
        {
            var types = await serviceManager.ProductService.GetTypeAsync();
            return Ok(types);
        }

    }
}
