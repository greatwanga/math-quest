using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;

using MathQuest.Application.DependencyInjection;
using MathQuest.Infrastructure.DependencyInjection;
using MathQuest.Infrastructure.Extensions;
using MathQuest.Infrastructure.Persistence;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration.GetConnectionString("DefaultConnection"));

// Development 환경용 Identity 옵션 바인딩
if (builder.Environment.IsDevelopment())
{
    builder.Services.Configure<IdentityOptions>(builder.Configuration.GetSection("Identity"));
}

// 인증/인가
builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
    .AddCookie(IdentityConstants.ApplicationScheme, opt =>
    {
        opt.Cookie.Name = ".MathQuest.Web.Auth";
        opt.LoginPath = "/Account/Login";
        opt.AccessDeniedPath = "/Account/AccessDenied";
        opt.SlidingExpiration = true;
    });

builder.Services.AddAntiforgery(o =>
{
    o.Cookie.Name = ".MathQuest.Web.AntiForgery";
    o.HeaderName = "X-CSRF-TOKEN";
});

builder.Services.AddDataProtection().SetApplicationName("MathQuest.Web");

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("OperatorOrAbove", p => p.RequireRole("Operator", "Admin", "SuperAdmin"))
    .AddPolicy("AdminOrAbove",    p => p.RequireRole("Admin", "SuperAdmin"))
    .AddPolicy("SuperAdminOnly",  p => p.RequireRole("SuperAdmin"));

// Output Caching
builder.Services.AddOutputCache();

// Health Checks
builder.Services.AddHealthChecks().AddDbContextCheck<ApplicationDbContext>();

// Rate Limiting
builder.Services.AddRateLimiter(o =>
{
    // 공통 거부 응답
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.OnRejected = async (ctx, token) =>
    {
        ctx.HttpContext.Response.Headers.RetryAfter = "60";
        await ctx.HttpContext.Response.WriteAsync("Too many requests.", token);
    };

    // 고정 창: 1분에 20회
    o.AddFixedWindowLimiter("auth", options =>
    {
        options.Window = TimeSpan.FromMinutes(1);
        options.PermitLimit = 20;
        options.QueueLimit = 0;
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });

    // 동시성 제한: 동시에 2건, 대기열 10까지
    o.AddConcurrencyLimiter("export", options =>
    {
        options.PermitLimit = 2;        // 동시에 2건만 처리
        options.QueueLimit = 10;        // 대기열 10까지
        options.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });
});

var app = builder.Build();

app.UseRateLimiter();

// 마이그레이션/시드 실행 토글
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

// Health Checks Endpoint
app.MapHealthChecks("/health");

app.Run();

// 통합 테스트(WebApplicationFactory)용
public partial class Program { }
