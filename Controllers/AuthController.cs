using Microsoft.AspNetCore.Mvc;

namespace Bar.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;
    
    [HttpPost("Register")]
    public async Task<IActionResult> RegisterAsync([FromBody] RegisterRequest request)
    {
        if(!ModelState.IsValid)
        return BadRequest(ModelState.GetErrorMessages());

        var registered = await _authService.RegisterAsync(request);

        return Ok(registered);
    }

    [HttpPost("Refresh")]
    public async Task<IActionResult> RefreshAsync([FromBody] RefreshRequest request)
    {
        var result = await _authService.RefreshAsync(request.RefreshToken);

        return Ok(result);
    }

    [HttpPost("Login")]
    public async Task<IActionResult> Loginasync([FromBody] LoginRequest request)
    {
       try{ var result = await _authService.LoginAsync(request); return Ok(result); }
       catch(UnauthorizedAccessException ex) { return Unauthorized(new { message = ex.Message }); }
    }
}
    
