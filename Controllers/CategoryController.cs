using Microsoft.AspNetCore.Mvc;

namespace Bar.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    [HttpGet]
    public async Task<IEnumerable<Category>> GetAllAsync()
    {
        var categories = await _categoryService.ListAsync();

        return categories;
    }

    [HttpPost]
    public async Task<IActionResult> PostAsync([FromBody] Category category)
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState.GetErrorMessages());
        var result = _categoryService.SaveAsync(category);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutAsync(int id, [FromBody] Category category)
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState.GetErrorMessages());

        var result = await _categoryService.Update(id, category);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        if(!ModelState.IsValid)
            return BadRequest(ModelState.GetErrorMessages());

        await _categoryService.DeleteAsync(id);
        return Ok();
    }
}