using System.Web;
using eCommerceApp.Application.DTOs.Identity;
using eCommerceApp.Application.Services.Interfaces.Authentication;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class AuthenticationController : ControllerBase
{
    private readonly IAuthenticationService _authenticationService;

    public AuthenticationController(IAuthenticationService authenticationService)
    {
        _authenticationService = authenticationService;
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateUser([FromBody] CreateUser user)
    {
        var result = await _authenticationService.CreateUser(user);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpPost("login")] 
    public async Task<IActionResult> LoginUser(LoginUser user)
    {
        var result = await _authenticationService.LoginUser(user);
        return result.Success ? Ok(result) : BadRequest(result);
    }

    [HttpGet("refreshToken")]
    public async Task<IActionResult> ReviewToken([FromQuery] string refreshToken)
    {
        var result = await _authenticationService.ReviewToken(HttpUtility.UrlDecode(refreshToken));
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
