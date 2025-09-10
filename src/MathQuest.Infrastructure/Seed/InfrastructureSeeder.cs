using MathQuest.Domain.Enums;
using MathQuest.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace MathQuest.Infrastructure.Seed;

public class InfrastructureSeeder : IInfrastructureSeeder
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<AppUser> _userManager;
    private readonly IConfiguration _config;

    public InfrastructureSeeder(
        RoleManager<IdentityRole> roleManager,
        UserManager<AppUser> userManager,
        IConfiguration config)
    {
        _roleManager = roleManager;
        _userManager = userManager;
        _config = config;
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        // 1) Roles: AdminLevel enum + "User"
        var adminLevelRoles = Enum.GetNames(typeof(AdminLevel)); // ["SuperAdmin","Admin","Moderator"]
        var roles = adminLevelRoles.Concat(["User"]).Distinct();
        foreach (var r in roles)
        {
            if (!await _roleManager.RoleExistsAsync(r))
                await _roleManager.CreateAsync(new IdentityRole(r));
        }

        // 2) Admin user (appsettings에서 읽고, 없으면 기본값)
        var email = _config["Seed:Admin:Email"] ?? "admin@local.test";
        var password = _config["Seed:Admin:Password"] ?? "Admin#12345";
        var role = _config["Seed:Admin:Role"] ?? "SuperAdmin";

        var admin = await _userManager.FindByEmailAsync(email);
        if (admin == null)
        {
            admin = new AppUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                EmailConfirmedAt = DateTimeOffset.UtcNow,
                IsActive = true,
                CreatedAt = DateTimeOffset.UtcNow
            };
            var res = await _userManager.CreateAsync(admin, password);
            if (res.Succeeded && !string.IsNullOrWhiteSpace(role))
                await _userManager.AddToRoleAsync(admin, role);
        }
    }
}