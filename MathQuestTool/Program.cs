using MathQuestTool.Data;
using MathQuestTool.Models;
using MathQuestTool.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Identity 설정을 Configuration에서 읽기
var identityOptions = new MathQuestTool.Models.IdentityOptions();
builder.Configuration.GetSection(MathQuestTool.Models.IdentityOptions.SectionName).Bind(identityOptions);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Admin 로그인 로그 서비스 등록
builder.Services.AddScoped<IAdminLoginLogService, AdminLoginLogService>();

// 환경별 Identity 설정 적용
builder.Services.AddDefaultIdentity<Admin>(options => 
{
    // 계정 확인 설정
    options.SignIn.RequireConfirmedAccount = identityOptions.RequireConfirmedAccount;

    // 패스워드 정책 (Admin은 더 엄격)
    options.Password.RequireDigit = identityOptions.Password.RequireDigit;
    options.Password.RequireLowercase = identityOptions.Password.RequireLowercase;
    options.Password.RequireNonAlphanumeric = identityOptions.Password.RequireNonAlphanumeric;
    options.Password.RequireUppercase = identityOptions.Password.RequireUppercase;
    options.Password.RequiredLength = identityOptions.Password.RequiredLength;

    // 계정 잠금 정책 (Admin은 더 엄격)
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(identityOptions.Lockout.DefaultLockoutTimeSpanMinutes);
    options.Lockout.MaxFailedAccessAttempts = identityOptions.Lockout.MaxFailedAccessAttempts;
    options.Lockout.AllowedForNewUsers = identityOptions.Lockout.AllowedForNewUsers;
})
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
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
