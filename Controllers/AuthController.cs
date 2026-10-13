using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Bar.Api.Controllers;

[ApiController]
[Route("[Controller]")]
public class AuthController : ControllerBase
{
    private readonly IAdminService _adminService;
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService, IAdminService adminService)
    {
        _adminService = adminService;
        _authService = authService;
    }
    [HttpPost("Register")]
    public async Task<IActionResult> RegisterAsync([FromBody] RegisterRequest request)
    {
        if(!ModelState.IsValid)
        return BadRequest(ModelState.GetErrorMessages());

        var result = await _authService.RegisterAsync(request);

        return Created($"register", result);
    }

    [HttpPost("Refresh")]
    public async Task<IActionResult> RefreshAsync([FromBody] RefreshRequest request)
    {
        if(!ModelState.IsValid)
        return BadRequest(ModelState.GetErrorMessages());

        var result = await _authService.RefreshAsync(request.RefreshToken);

        return Ok(result);
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Loginasync([FromBody] LoginRequest request)
    {
        if(!ModelState.IsValid)
        return BadRequest(ModelState.GetErrorMessages());

       try{ var result = await _authService.LoginAsync(request); return Ok(result); }
       catch(Exception) { return Unauthorized(new { message = "Usuário ou senha inválidos" });}
    }
}
    
