using System.Net;
using Application.DTOs.Auth;
using Asp.Versioning;
using Infrastructure.Services;
using Infrastructure.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class AuthController(UserManager<AppUser> userManager, TokenService tokenService) : ControllerBase
{
    private readonly UserManager<AppUser> _userManager = userManager;
    private readonly TokenService _tokenService = tokenService;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var user = new AppUser { Fullname = dto.Fullname, UserName = dto.UserName, Email = dto.Email };
        var res = await _userManager.CreateAsync(user, dto.Password);
        return res.Succeeded
        ? Ok("Пользователь создан!")
        : BadRequest(res.Errors);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var user = await _userManager.FindByNameAsync(dto.UserName);
        if (user == null || !await _userManager.CheckPasswordAsync(user, dto.Password))
            return Unauthorized("Неверный логин или пароль");

        return Ok(new { Token = _tokenService.GenerateToken(user) });
    }

    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return BadRequest("Invalid request");

        var token = await _userManager.GeneratePasswordResetTokenAsync(user);
        return Ok(new
        {
            Message = "Password reset token generated",
            Email = user.Email,
            Token = WebUtility.UrlEncode(token)
        });
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
    {
        var user = await _userManager.FindByEmailAsync(dto.Email);
        if (user == null)
            return BadRequest("Invalid request");

        var token = WebUtility.UrlDecode(dto.Token);
        var res = await _userManager.ResetPasswordAsync(user, token, dto.NewPassword);
        return res.Succeeded
        ? Ok("Password successfully changed!")
        : BadRequest(res.Errors);
    }
}
