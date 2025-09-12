using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopEase.Application.DTOs.ProductDTos;
using ShopEase.Application.Interfaces;

namespace ShopEase.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]


    public class ProductsController : ControllerBase
    {
        private readonly IProductApplicationService _applicationService;

        public ProductsController(IProductApplicationService applicationService)
        {
            _applicationService = applicationService;
        }


        /// <summary>
        /// get all products with pagination
        /// </summary>


        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int Page = 1, int PageSize = 20)
        {
            var products = await _applicationService.GetAllProductsAsync(Page, PageSize);
            return Ok(products);
        }


        /// <summary>
        /// get product by id
        /// </summary>
        /// 
        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var product = await _applicationService.GetProductByIdAsync(id);
            return Ok(product);
        }

        /// <summary>
        /// create a new product
        /// </summary>


        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromForm] CreateProductDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _applicationService.AddProductAsync(dto);

            return Ok();
        }


        /// <summary>
        /// update a product
        /// </summary>


        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromForm] UpdateProductDto dto)
        {
            await _applicationService.UpdateProductAsync(id, dto);
            return NoContent();
        }



        /// <summary>
        /// delete a product
        /// </summary>

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _applicationService.DeleteProductAsync(id);
            return NoContent();
        }

    }
}
