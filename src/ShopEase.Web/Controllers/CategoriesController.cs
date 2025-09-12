using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopEase.Application.DTOs.CategoryDto;
using ShopEase.Application.DTOs.CategoryDtos;
using ShopEase.Application.Interfaces;

namespace ShopEase.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    [Authorize]
    public class CategoriesController : ControllerBase
    {

        private readonly ICategoryApplicationService _categoryApplicationService;
        public CategoriesController(ICategoryApplicationService categoryApplicationService)
        {
            _categoryApplicationService = categoryApplicationService;
        }




        /// <summary>
        /// get all categories with pagination
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int Page = 1, int PageSize = 20)
        {
            var categories = await _categoryApplicationService.GetAllCategoriesAsync(Page, PageSize);
            return Ok(categories);
        }



        /// <summary>
        /// get category by id
        /// </summary>


        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var category = await _categoryApplicationService.GetCategoryByIdAsync(id);
            return Ok(category);
        }



        /// <summary>
        /// create a new category
        /// </summary>


        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateCategoryDto dto)
        {
            await _categoryApplicationService.AddCategoryAsync(dto);
            return StatusCode(201);
        }



        /// <summary>
        /// update a category
        /// </summary>


        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCategoryDto dto)
        {
            await _categoryApplicationService.UpdateCategoryAsync(id, dto);
            return NoContent();
        }



        /// <summary>
        /// delete a category
        /// </summary>


        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            await _categoryApplicationService.DeleteCategoryAsync(id);
            return NoContent();
        }

    }
}

