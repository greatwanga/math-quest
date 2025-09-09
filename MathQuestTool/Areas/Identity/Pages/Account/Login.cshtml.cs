using System.ComponentModel.DataAnnotations;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using MathQuestTool.Models;
using MathQuestTool.Services;

namespace MathQuestTool.Areas.Identity.Pages.Account
{
    public class LoginModel : PageModel
    {
        private readonly SignInManager<Admin> _signInManager;
        private readonly UserManager<Admin> _userManager;
        private readonly ILogger<LoginModel> _logger;
        private readonly IAdminLoginLogService _adminLoginLogService;

        public LoginModel(
            SignInManager<Admin> signInManager,
            UserManager<Admin> userManager,
            ILogger<LoginModel> logger,
            IAdminLoginLogService adminLoginLogService)
        {
            _signInManager = signInManager;
            _userManager = userManager;
            _logger = logger;
            _adminLoginLogService = adminLoginLogService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public IList<AuthenticationScheme> ExternalLogins { get; set; } = [];

        public string? ReturnUrl { get; set; }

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

            ExternalLogins = [.. (await _signInManager.GetExternalAuthenticationSchemesAsync())];

            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");

            ExternalLogins = [.. (await _signInManager.GetExternalAuthenticationSchemesAsync())];

            if (ModelState.IsValid)
            {
                var ipAddress = GetClientIpAddress();
                var userAgent = Request.Headers["User-Agent"].ToString();

                // 사용자 존재 여부 확인
                var admin = await _userManager.FindByEmailAsync(Input.Email);

                if (admin == null)
                {
                    // 관리자가 존재하지 않으므로 로그 기록하지 않음
                    ModelState.AddModelError(string.Empty, "관리자 로그인에 실패했습니다.");
                    return Page();
                }

                // 관리자가 비활성화된 경우 확인
                if (!admin.IsActive)
                {
                    await _adminLoginLogService.LogLoginAttemptAsync(
                        Input.Email, false, AdminLoginFailureReason.AdminNotActive, ipAddress, userAgent);
                    ModelState.AddModelError(string.Empty, "관리자 계정이 비활성화되었습니다.");
                    return Page();
                }

                var result = await _signInManager.PasswordSignInAsync(
                    Input.Email, Input.Password, Input.RememberMe, lockoutOnFailure: false);

                if (result.Succeeded)
                {
                    // 관리자 로그인 성공 로그
                    await _adminLoginLogService.LogLoginAttemptAsync(
                        Input.Email, true, AdminLoginFailureReason.Success, ipAddress, userAgent);

                    // LastLoginDate 업데이트
                    admin.LastLoginDate = DateTime.Now;
                    await _userManager.UpdateAsync(admin);

                    _logger.LogInformation("Admin logged in.");
                    return LocalRedirect(returnUrl);
                }

                if (result.RequiresTwoFactor)
                {
                    await _adminLoginLogService.LogLoginAttemptAsync(
                        Input.Email, false, AdminLoginFailureReason.TwoFactorRequired, ipAddress, userAgent);
                    return RedirectToPage("./LoginWith2fa", new { ReturnUrl = returnUrl, RememberMe = Input.RememberMe });
                }

                if (result.IsLockedOut)
                {
                    await _adminLoginLogService.LogLoginAttemptAsync(
                        Input.Email, false, AdminLoginFailureReason.AdminLockedOut, ipAddress, userAgent);
                    _logger.LogWarning("Admin account locked out.");
                    return RedirectToPage("./Lockout");
                }

                if (result.IsNotAllowed)
                {
                    await _adminLoginLogService.LogLoginAttemptAsync(
                        Input.Email, false, AdminLoginFailureReason.EmailNotConfirmed, ipAddress, userAgent);
                    ModelState.AddModelError(string.Empty, "이메일 인증이 필요합니다.");
                    return Page();
                }

                // 일반적인 로그인 실패 (잘못된 비밀번호)
                await _adminLoginLogService.LogLoginAttemptAsync(
                    Input.Email, false, AdminLoginFailureReason.InvalidPassword, ipAddress, userAgent);
                ModelState.AddModelError(string.Empty, "관리자 로그인에 실패했습니다.");
            }

            return Page();
        }

        private string GetClientIpAddress()
        {
            var xForwardedFor = Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrEmpty(xForwardedFor))
            {
                var ips = xForwardedFor.Split(',');
                return ips[0].Trim();
            }

            var xRealIp = Request.Headers["X-Real-IP"].FirstOrDefault();
            if (!string.IsNullOrEmpty(xRealIp))
            {
                return xRealIp;
            }

            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }
    }
}
