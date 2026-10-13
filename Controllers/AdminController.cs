using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bar.Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Roles ="admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _admin;
    
    public AdminController(IAdminService admin) => _admin = admin;

    [HttpGet("Users")]
    public async Task<IEnumerable<CustomerResponse>> GetAllCustomerAsync()
    {
        var result = await _admin.GetAllCustomers();

        return result;
    }
    
    [HttpPost("CriarAdmin")]
    public async Task<IActionResult> CreateAdmin([FromBody] RegisterRequest request)
    {
        if(!ModelState.IsValid)
        return BadRequest(ModelState.GetErrorMessages());

        var adminCreated = await _admin.RegisterAsync(request);

        return Ok(adminCreated);
    }

}