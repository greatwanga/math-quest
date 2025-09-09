using System.Globalization;

using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;

using MathQuestMain.Data;
using MathQuestMain.Models;
using MathQuestMain.Services;

var builder = WebApplication.CreateBuilder(args);

// Identity 설정을 Configuration에서 읽기
var identityOptions = new MathQuestMain.Models.IdentityOptions();
builder.Configuration.GetSection(MathQuestMain.Models.IdentityOptions.SectionName).Bind(identityOptions);

// 지역화 설정 추가
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new []
    {
        new CultureInfo("ko-KR"),
        new CultureInfo("en-US")
    };

    options.DefaultRequestCulture = new RequestCulture("ko-KR");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
});

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// 로그인 로그 서비스 등록
builder.Services.AddScoped<ILoginLogService, LoginLogService>();

// 회원가입 로그 서비스 등록
builder.Services.AddScoped<IRegistrationLogService, RegistrationLogService>();

// 환경별 Identity 설정 적용
builder.Services.AddDefaultIdentity<Account>(options => 
{
    // 계정 확인 설정
    options.SignIn.RequireConfirmedAccount = identityOptions.RequireConfirmedAccount;
    
    // 패스워드 정책
    options.Password.RequireDigit = identityOptions.Password.RequireDigit;
    options.Password.RequireLowercase = identityOptions.Password.RequireLowercase;
    options.Password.RequireNonAlphanumeric = identityOptions.Password.RequireNonAlphanumeric;
    options.Password.RequireUppercase = identityOptions.Password.RequireUppercase;
    options.Password.RequiredLength = identityOptions.Password.RequiredLength;
    
    // 계정 잠금 정책
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(identityOptions.Lockout.DefaultLockoutTimeSpanMinutes);
    options.Lockout.MaxFailedAccessAttempts = identityOptions.Lockout.MaxFailedAccessAttempts;
    options.Lockout.AllowedForNewUsers = identityOptions.Lockout.AllowedForNewUsers;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// 지역화 미들웨어 추가
app.UseRequestLocalization();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

app.Run();
