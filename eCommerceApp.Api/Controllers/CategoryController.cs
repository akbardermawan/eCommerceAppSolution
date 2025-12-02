using eCommerceApp.Application.DTOs.Category;
using eCommerceApp.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using eCommerceApp.Application.DTOs.Product;

namespace eCommerceApp.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;

        public CategoryController(ICategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var data = await _categoryService.GetAllAsync();
            if (data == null || !data.Any())
                return NotFound("No categories found.");

            return Ok(data);
        }

        [HttpGet("single/{id:guid}")]
        public async Task<IActionResult> GetSingle(Guid id)
        {
            var data = await _categoryService.GetByIdAsync(id);
            if (data == null)
                return NotFound($"Category with ID {id} not found.");

            return Ok(data);
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] CreateCategory category)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _categoryService.AddAsync(category);
            if (result.Success)
                return Ok(result);

            return BadRequest(result);
        }

        [HttpPut("update")]
        public async Task<IActionResult> Update([FromBody] UpdateCategory category)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _categoryService.UpdateAsync(category);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpDelete("delete/{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _categoryService.DeleteAsync(id);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpGet("products-by-category/{categoryId:guid}")]
        public async Task<IActionResult> GetProductsByCategory(Guid categoryId)
        {
            var results = await _categoryService.GetProductsByCategoryAsync(categoryId);
            if (results == null || !results.Any())
                return Ok(Enumerable.Empty<GetProduct>());

            return Ok(results);
        }
    }
}
