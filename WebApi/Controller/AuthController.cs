using Application.DTOs.auth;
using Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Services;

namespace WebAPI.Controllers;

[ApiController]
[Route("auth")]
public sealed class AuthController(
    UserManager<AppUser> userManager,
    SignInManager<AppUser> signInManager,
    TokenService tokenService) : ControllerBase
{
    // POST /auth/register
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(AuthRequest request)
    {
        var user = new AppUser { UserName = request.Username.Trim() };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            if (result.Errors.Any(e => e.Code == "DuplicateUserName"))
                return Conflict(new { message = "User already exists." });

            return BadRequest(result.Errors);
        }

        await userManager.AddToRoleAsync(user, "User");

        return StatusCode(StatusCodes.Status201Created, new
        {
            message = "Registered successfully.",
            role = "User"
        });
    }

    // POST /auth/login
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(AuthRequest request)
    {
        var user = await userManager.FindByNameAsync(request.Username.Trim());
        if (user is null)
            return Unauthorized(new { message = "Wrong username or password." });

        var result = await signInManager.CheckPasswordSignInAsync(
            user, request.Password, lockoutOnFailure: true);

        if (result.IsLockedOut)
            return StatusCode(423, new { message = "Account is locked. Try again later." });

        if (!result.Succeeded)
            return Unauthorized(new { message = "Wrong username or password." });

        var roles = await userManager.GetRolesAsync(user);
        var token = tokenService.CreateToken(user, roles);

        return Ok(new AuthResponse(token, roles.FirstOrDefault() ?? "User"));
    }

    // POST /auth/logout
    [Authorize]
    [HttpPost("logout")]
    public IActionResult Logout() =>
        Ok(new { message = "Logged out. Delete the token on the client." });
}