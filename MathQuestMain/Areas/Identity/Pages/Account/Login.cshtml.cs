using System.ComponentModel.DataAnnotations;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using MathQuestMain.Models;
using MathQuestMain.Services;

namespace MathQuestMain.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<Models.Account> _signInManager;
        private readonly UserManager<Models.Account> _userManager;
        private readonly ILogger<LoginModel> _logger;
        private readonly ILoginLogService _loginLogService;

        public LoginModel(
            SignInManager<Models.Account> signInManager,
            UserManager<Models.Account> userManager,
            ILogger<LoginModel> logger,
            ILoginLogService loginLogService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
            _loginLogService = loginLogService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public IList<AuthenticationScheme> ExternalLogins { get; set; } = new List<AuthenticationScheme>();

        public string? ReturnUrl { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "이메일을 입력해주세요.")]
            [EmailAddress(ErrorMessage = "올바른 이메일 주소를 입력해주세요.")]
            [Display(Name = "이메일")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "비밀번호를 입력해주세요.")]
            [DataType(DataType.Password)]
            [Display(Name = "비밀번호")]
            public string Password { get; set; } = string.Empty;

            [Display(Name = "로그인 상태 유지")]
            public bool RememberMe { get; set; }
        }

        public async Task OnGetAsync(string? returnUrl = null)
        {
            if (!string.IsNullOrEmpty(ErrorMessage))
            {
                ModelState.AddModelError(string.Empty, ErrorMessage);
            }

            returnUrl ??= Url.Content("~/");

            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            if (ModelState.IsValid)
            {
                var ipAddress = GetClientIpAddress();
                var userAgent = Request.Headers.UserAgent.ToString();
                
                // 사용자 존재 여부 확인
                var user = await _userManager.FindByEmailAsync(Input.Email);
                
                if (user == null)
                {
                    // 사용자가 존재하지 않으므로 로그 기록하지 않음
                    ModelState.AddModelError(string.Empty, "로그인에 실패했습니다.");
                    return Page();
                }

                // 사용자가 비활성화된 경우 확인
                if (!user.IsActive)
                {
                    await _loginLogService.LogLoginAttemptAsync(
                        Input.Email, false, LoginFailureReason.UserNotActive, ipAddress, userAgent);
                    ModelState.AddModelError(string.Empty, "계정이 비활성화되었습니다.");
                    return Page();
                }

                var result = await _signInManager.PasswordSignInAsync(
                    Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    // 로그인 성공 로그 기록
                    await _loginLogService.LogLoginAttemptAsync(
                        Input.Email, true, LoginFailureReason.Success, ipAddress, userAgent);
                    
                    _logger.LogInformation("User logged in.");
                    return LocalRedirect(returnUrl);
                }

                if (result.RequiresTwoFactor)
                {
                    await _loginLogService.LogLoginAttemptAsync(
                        Input.Email, false, LoginFailureReason.TwoFactorRequired, ipAddress, userAgent);
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
                }

                if (result.IsLockedOut)
                {
                    await _loginLogService.LogLoginAttemptAsync(
                        Input.Email, false, LoginFailureReason.UserLockedOut, ipAddress, userAgent);
                    _logger.LogWarning("User account locked out.");
                    return RedirectToPage("./Lockout");
                }

                if (result.IsNotAllowed)
                {
                    await _loginLogService.LogLoginAttemptAsync(
                        Input.Email, false, LoginFailureReason.EmailNotConfirmed, ipAddress, userAgent);
                    ModelState.AddModelError(string.Empty, "이메일 인증이 필요합니다.");
                    return Page();
                }

                // 일반적인 로그인 실패 (잘못된 비밀번호)
                await _loginLogService.LogLoginAttemptAsync(
                    Input.Email, false, LoginFailureReason.InvalidPassword, ipAddress, userAgent);
                ModelState.AddModelError(string.Empty, "로그인에 실패했습니다.");
            }

            return Page();
        }

        private string GetClientIpAddress()
        {
            // X-Forwarded-For 헤더 확인 (프록시/로드밸런서 환경)
            var xForwardedFor = Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(xForwardedFor))
            {
                var ips = xForwardedFor.Split(',');
                return ips[0].Trim();
            }

            // X-Real-IP 헤더 확인
            var xRealIp = Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(xRealIp))
            {
                return xRealIp;
            }

            // RemoteIpAddress 사용
            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }
    }
}
