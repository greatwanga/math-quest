using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

using MathQuestMain.Models;
using MathQuestMain.Services;

namespace MathQuestMain.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<Models.Account> _signInManager;
        private readonly UserManager<Models.Account> _userManager;
        private readonly IUserStore<Models.Account> _userStore;
        private readonly IUserEmailStore<Models.Account> _emailStore;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailSender _emailSender;
        private readonly IRegistrationLogService _registrationLogService;
        private readonly ILoginLogService _loginLogService; // 로그인 로그 서비스 추가

        public RegisterModel(
            UserManager<Models.Account> userManager,
            IUserStore<Models.Account> userStore,
            SignInManager<Models.Account> signInManager,
            ILogger<RegisterModel> logger,
            IEmailSender emailSender,
            IRegistrationLogService registrationLogService,
            ILoginLogService loginLogService) // 의존성 주입 추가
        {
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _signInManager = signInManager;
            _logger = logger;
            _emailSender = emailSender;
            _registrationLogService = registrationLogService;
            _loginLogService = loginLogService; // 추가
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public IList<AuthenticationScheme> ExternalLogins { get; set; } = new List<AuthenticationScheme>();

        public string? ReturnUrl { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "이름을 입력해주세요.")]
            [StringLength(100, ErrorMessage = "이름은 100자 이내로 입력해주세요.")]
            [Display(Name = "이름")]
            public string Name { get; set; } = string.Empty;

            [Required(ErrorMessage = "이메일을 입력해주세요.")]
            [EmailAddress(ErrorMessage = "올바른 이메일 주소를 입력해주세요.")]
            [Display(Name = "이메일")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "비밀번호를 입력해주세요.")]
            [StringLength(100, ErrorMessage = "비밀번호는 최소 {2}자 이상이어야 합니다.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "비밀번호")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "확인 비밀번호를 입력해주세요.")]
            [DataType(DataType.Password)]
            [Display(Name = "비밀번호 확인")]
            [Compare("Password", ErrorMessage = "비밀번호와 확인 비밀번호가 일치하지 않습니다.")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public async Task OnGetAsync(string? returnUrl = null)
        {
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();

            var ipAddress = GetClientIpAddress();
            var userAgent = Request.Headers["User-Agent"].ToString();
            var referrerUrl = Request.Headers["Referer"].ToString();

            if (ModelState.IsValid)
            {
                // 이메일 중복 확인
                var existingUser = await _userManager.FindByEmailAsync(Input.Email);
                if (existingUser != null)
                {
                    // 이메일 중복 로그
                    await _registrationLogService.LogRegistrationAttemptAsync(
                        Input.Email, Input.Name, false, RegistrationFailureReason.EmailAlreadyExists,
                        ipAddress, userAgent, referrerUrl, "web");

                    ModelState.AddModelError(string.Empty, "이미 등록된 이메일 주소입니다.");
                    return Page();
                }

                var user = CreateUser();

                // Account 속성 설정
                user.Name = Input.Name;
                user.DateCreated = DateTime.Now;
                user.IsActive = true;
                user.RegistrationIp = ipAddress;
                user.RegistrationUserAgent = userAgent;
                user.RegistrationReferrer = referrerUrl;
                user.RegistrationSource = "web";

                await _userStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
                await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);

                var result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    // 회원가입 성공 로그
                    await _registrationLogService.LogRegistrationAttemptAsync(
                        Input.Email, Input.Name, true, RegistrationFailureReason.Success,
                        ipAddress, userAgent, referrerUrl, "web", user.Id);

                    _logger.LogInformation("User created a new account with password.");

                    var userId = await _userManager.GetUserIdAsync(user);
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    var callbackUrl = Url.Page(
                        "/Account/ConfirmEmail",
                        pageHandler: null,
                        values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                        protocol: Request.Scheme) ?? string.Empty;

                    await _emailSender.SendEmailAsync(Input.Email, "Confirm your email",
                        $"Please confirm your account by <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>clicking here</a>.");

                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    {
                        return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
                    }
                    else
                    {
                        // 회원가입 후 자동 로그인 시 로그인 로그도 기록
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        
                        // 자동 로그인 성공 로그 기록
                        await _loginLogService.LogLoginAttemptAsync(
                            Input.Email, true, LoginFailureReason.Success, ipAddress, userAgent);
    
                        // 회원가입 후 첫 로그인이므로 FirstLoginDate와 LastLoginDate 설정
                        user.FirstLoginDate = DateTime.Now;
                        user.LastLoginDate = DateTime.Now;
                        user.TotalLoginCount = 1; // 첫 로그인이므로 1로 설정
                        await _userManager.UpdateAsync(user);
                        
                        _logger.LogInformation("User automatically logged in after registration.");
                        
                        return LocalRedirect(returnUrl);
                    }
                }

                // 회원가입 실패 처리
                var failureReason = GetRegistrationFailureReason(result);
                await _registrationLogService.LogRegistrationAttemptAsync(
                    Input.Email, Input.Name, false, failureReason,
                    ipAddress, userAgent, referrerUrl, "web");

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }
            else
            {
                // 유효성 검사 실패 로그
                await _registrationLogService.LogRegistrationAttemptAsync(
                    Input.Email, Input.Name, false, RegistrationFailureReason.ValidationError,
                    ipAddress, userAgent, referrerUrl, "web");
            }

            return Page();
        }

        private Models.Account CreateUser()
        {
            try
            {
                return Activator.CreateInstance<Models.Account>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(Models.Account)}'. " +
                    $"Ensure that '{nameof(Models.Account)}' is not an abstract class and has a parameterless constructor, or alternatively " +
                    $"override the register page in /Areas/Identity/Pages/Account/Register.cshtml");
            }
        }

        private IUserEmailStore<Models.Account> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<Models.Account>)_userStore;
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

        private static RegistrationFailureReason GetRegistrationFailureReason(IdentityResult result)
        {
            if (result.Errors.Any(e => e.Code == "DuplicateEmail" || e.Code == "DuplicateUserName"))
                return RegistrationFailureReason.EmailAlreadyExists;

            if (result.Errors.Any(e => e.Code.Contains("Password")))
                return RegistrationFailureReason.WeakPassword;

            if (result.Errors.Any(e => e.Code.Contains("Email")))
                return RegistrationFailureReason.InvalidEmail;

            return RegistrationFailureReason.UnknownError;
        }
    }
}