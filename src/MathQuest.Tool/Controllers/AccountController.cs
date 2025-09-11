using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using MathQuest.Application.Services;
using MathQuest.Infrastructure.Identity;
using MathQuest.Tool.Identity;
using Microsoft.AspNetCore.Authorization;

namespace MathQuest.Tool.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly RegistrationLogApplicationService _regLog;
    private readonly LoginLogApplicationService _loginLog;

    public AccountController(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        RegistrationLogApplicationService regLog,
        LoginLogApplicationService loginLog)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _regLog = regLog;
        _loginLog = loginLog;
    }

    public class RegisterInput
    {
        [Required, EmailAddress] public string Email { get; set; } = "";
        public string? Name { get; set; }
        [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
        [Required, DataType(DataType.Password), Compare(nameof(Password))] public string ConfirmPassword { get; set; } = "";
    }

    public class LoginInput
    {
        [Required, EmailAddress] public string Email { get; set; } = "";
        [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
        public bool RememberMe { get; set; }
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new RegisterInput());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Register(RegisterInput model, string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        if (!ModelState.IsValid) return View(model);

        var user = new AppUser
        {
            UserName = model.Email,
            Email = model.Email,
            Name = model.Name,
            IsActive = true,
            CreatedAt = DateTimeOffset.UtcNow
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (result.Succeeded)
        {
            await _regLog.WriteSuccessAsync(
                user.Id, user.Email!, user.Name,
                HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                Request.Headers.UserAgent.ToString(),
                Request.Headers["Referer"].ToString(),
                "tool");

            await _signInManager.SignInAsync(user, isPersistent: false);
            return LocalRedirect(returnUrl);
        }

        var failure = result.Errors.Any(e => e.Code.Contains("Duplicate", StringComparison.OrdinalIgnoreCase))
            ? MathQuest.Domain.Enums.RegistrationFailureReason.EmailAlreadyExists
            : result.Errors.Any(e => e.Code.Contains("Password", StringComparison.OrdinalIgnoreCase))
                ? MathQuest.Domain.Enums.RegistrationFailureReason.WeakPassword
                : MathQuest.Domain.Enums.RegistrationFailureReason.Unknown;

        await _regLog.WriteFailureAsync(
            model.Email, model.Name, failure,
            HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            Request.Headers.UserAgent.ToString(),
            Request.Headers["Referer"].ToString(),
            "tool");

        foreach (var e in result.Errors)
            ModelState.AddModelError(string.Empty, e.Description);

        return View(model);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginInput());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("auth")]
    public async Task<IActionResult> Login(LoginInput model, string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        if (!ModelState.IsValid) return View(model);

        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

        var user = await _userManager.FindByEmailAsync(model.Email);
        var userId = user?.Id ?? "UNKNOWN";
        var failure = result.ToFailureReason();

        await _loginLog.WriteAsync(
            userId, model.Email, result.Succeeded,
            result.Succeeded ? null : failure,
            HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            Request.Headers.UserAgent.ToString());

        if (result.Succeeded)
        {
            if (user != null)
            {
                user.LastLoginAt = DateTimeOffset.UtcNow;
                await _userManager.UpdateAsync(user);
            }
            return LocalRedirect(returnUrl);
        }

        ModelState.AddModelError(string.Empty,
            result.IsLockedOut ? "계정이 잠겼습니다."
            : result.RequiresTwoFactor ? "2단계 인증이 필요합니다."
            : "로그인 실패");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout(string? returnUrl = null)
    {
        await _signInManager.SignOutAsync();
        return Redirect(returnUrl ?? "~/");
    }

    [HttpGet, AllowAnonymous]
    public IActionResult AccessDenied() => View();
}