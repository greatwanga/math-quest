using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

using MathQuest.Application.DependencyInjection;
using MathQuest.Infrastructure.DependencyInjection;
using MathQuest.Infrastructure.Extensions;
using MathQuest.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// MVC + 기본 권한(관리자 계층) 강제
builder.Services.AddControllersWithViews(options =>
{
    var adminPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .RequireRole("Moderator", "Admin", "SuperAdmin")
        .Build();
    options.Filters.Add(new AuthorizeFilter(adminPolicy));
});

// DI
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("DefaultConnection"));

// Development 환경 Identity 완화(선택)
if (builder.Environment.IsDevelopment())
{
    builder.Services.Configure<IdentityOptions>(builder.Configuration.GetSection("Identity"));
}

// 인증/인가 (쿠키 분리)
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddCookie(IdentityConstants.ApplicationScheme, opt =>
    {
        opt.Cookie.Name = ".MathQuest.Tool.Auth";
        opt.LoginPath = "/Account/Login";
        opt.AccessDeniedPath = "/Account/AccessDenied";
        opt.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        opt.SlidingExpiration = false; // 관리자 보안: 유휴 타임아웃 엄격 적용
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("OperatorOrAbove", p => p.RequireRole("Operator", "Admin", "SuperAdmin"))
    .AddPolicy("AdminOrAbove",    p => p.RequireRole("Admin", "SuperAdmin"))
    .AddPolicy("SuperAdminOnly",  p => p.RequireRole("SuperAdmin"));

builder.Services.AddAntiforgery(o =>
{
    o.Cookie.Name = ".MathQuest.Tool.AntiForgery";
    o.HeaderName = "X-CSRF-TOKEN";
});

// DataProtection 분리(토큰/쿠키 암호화 범위)
builder.Services.AddDataProtection().SetApplicationName("MathQuest.Tool");

// Output Caching / HealthChecks
builder.Services.AddOutputCache();
builder.Services.AddHealthChecks().AddDbContextCheck<ApplicationDbContext>();

// Rate Limiting (Tool은 더 엄격)
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.OnRejected = async (ctx, token) =>
    {
        ctx.HttpContext.Response.Headers.RetryAfter = "60";
        await ctx.HttpContext.Response.WriteAsync("Too many requests.", token);
    };

    o.AddFixedWindowLimiter("auth", options =>
    {
        options.Window = TimeSpan.FromMinutes(1);
        options.PermitLimit = 10;
        options.QueueLimit = 0;
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });

    o.AddConcurrencyLimiter("export", options =>
    {
        options.PermitLimit = 1;
        options.QueueLimit = 5;
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });
});

var app = builder.Build();

app.UseRateLimiter();

// 마이그레이션/시드 실행 토글(운영에선 한 곳만 수행)
var runMigrations = builder.Configuration.GetValue("RunMigrations", false);
if (runMigrations)
{
    await app.MigrateAndSeedInfrastructureAsync();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseOutputCache();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapHealthChecks("/health");

app.Run();

// 통합 테스트(WebApplicationFactory)용
public partial class Program { }
