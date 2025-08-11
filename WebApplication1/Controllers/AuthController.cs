using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Application;
using WebApplication1.Infrastructure.Identity;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(UserManager<IdentityUser> userManager, IJwtTokenGenerator tokenGen) : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager = userManager;
    private readonly IJwtTokenGenerator _tokenGen = tokenGen;

    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var user = new IdentityUser { UserName = request.Email, Email = request.Email, EmailConfirmed = true };
        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded) return BadRequest(result.Errors);
        return Ok(new { message = "Registered" });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null) return Unauthorized();
        var passwordOk = await _userManager.CheckPasswordAsync(user, request.Password);
        if (!passwordOk) return Unauthorized();
        var roles = await _userManager.GetRolesAsync(user);
        var token = _tokenGen.GenerateToken(user, roles);
        return Ok(new AuthResponse(token, user.Email!));
    }
}
