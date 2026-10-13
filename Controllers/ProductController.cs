using Microsoft.AspNetCore.Mvc;

namespace Bar.Api.Controllers;

[ApiController]
[Route("[Controller]")]

public class ProductController : ControllerBase
{
    private readonly IProductService _productService;
    public ProductController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpPost]
    public async Task<IActionResult> AddAsync ([FromBody] ProductRequest product)
    {
        if(!ModelState.IsValid)
        return BadRequest(ModelState.GetErrorMessages());

        var result = await _productService.SaveAsync(product);

        return Created($"{result.Id}", result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var products = await _productService.GetAllAsync();

        return Ok(products);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateAsync(Guid id, [FromBody] ProductRequest product)
    {
        if(!ModelState.IsValid)
        return BadRequest(ModelState.GetErrorMessages());
        
        await _productService.Update(id,product);

        return NoContent();
    }

    /*[HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteAsync(Guid id)
    {
        await _productService.DeleteAsync(id);
        return NoContent();
    }*/
}