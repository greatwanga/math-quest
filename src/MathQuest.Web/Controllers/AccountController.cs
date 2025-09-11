using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using MathQuest.Infrastructure.Identity;
using MathQuest.Application.Services;
using MathQuest.Web.Identity;
using MathQuest.Domain.Enums;

namespace MathQuest.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<AppUser> _userManager;
    private readonly SignInManager<AppUser> _signInManager;
    private readonly RegistrationLogApplicationService _registrationLog;
    private readonly LoginLogApplicationService _loginLog;

    public AccountController(
        UserManager<AppUser> userManager,
        SignInManager<AppUser> signInManager,
        RegistrationLogApplicationService registrationLog,
        LoginLogApplicationService loginLog)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _registrationLog = registrationLog;
        _loginLog = loginLog;
    }

    // ---------- Register ----------
    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new RegisterInput());
    }

    public class RegisterInput
    {
        public string Email { get; set; } = "";
        public string? Name { get; set; }
        public string Password { get; set; } = "";
        public string ConfirmPassword { get; set; } = "";
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterInput model, string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        if (!ModelState.IsValid) return View(model);
        if (model.Password != model.ConfirmPassword)
        {
            ModelState.AddModelError(string.Empty, "비밀번호 확인이 일치하지 않습니다.");
            return View(model);
        }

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
            await _registrationLog.WriteSuccessAsync(
                user.Id, user.Email!, user.Name,
                GetIp(), GetAgent(), Request.Headers["Referer"], "web");

            await _signInManager.SignInAsync(user, false);
            return LocalRedirect(returnUrl);
        }

        var failure = MapRegistrationFailure(result);
        await _registrationLog.WriteFailureAsync(
            model.Email, model.Name, failure,
            GetIp(), GetAgent(), Request.Headers["Referer"], "web");

        foreach (var e in result.Errors)
            ModelState.AddModelError(string.Empty, e.Description);

        return View(model);
    }

    // ---------- Login ----------
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginInput());
    }

    public class LoginInput
    {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public bool RememberMe { get; set; }
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginInput model, string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");
        if (!ModelState.IsValid) return View(model);

        var result = await _signInManager.PasswordSignInAsync(
            model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

        var failure = result.ToFailureReason();
        var user = await _userManager.FindByEmailAsync(model.Email);
        var userId = user?.Id ?? "UNKNOWN";

        await _loginLog.WriteAsync(
            userId, model.Email, result.Succeeded,
            result.Succeeded ? null : failure,
            GetIp(), GetAgent());

        if (result.Succeeded)
        {
            if (user != null)
            {
                user.LastLoginAt = DateTimeOffset.UtcNow;
                await _userManager.UpdateAsync(user);
            }
            return LocalRedirect(returnUrl);
        }

        ModelState.AddModelError(string.Empty, "로그인 실패");
        return View(model);
    }

    // ---------- Logout ----------
    [HttpPost]
    public async Task<IActionResult> Logout(string? returnUrl = null)
    {
        await _signInManager.SignOutAsync();
        return Redirect(returnUrl ?? "~/");
    }

    private RegistrationFailureReason MapRegistrationFailure(IdentityResult result)
    {
        if (result.Errors.Any(e => e.Code.Contains("Duplicate", StringComparison.OrdinalIgnoreCase)))
            return RegistrationFailureReason.EmailAlreadyExists;
        if (result.Errors.Any(e => e.Code.Contains("Password", StringComparison.OrdinalIgnoreCase)))
            return RegistrationFailureReason.WeakPassword;
        return RegistrationFailureReason.Unknown;
    }

    private string GetIp() => HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    private string? GetAgent() => Request.Headers.UserAgent.ToString();
}