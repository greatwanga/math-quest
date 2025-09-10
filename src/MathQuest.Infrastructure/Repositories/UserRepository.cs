using MathQuest.Domain.Entities;
using MathQuest.Domain.Interfaces.Repositories;
using MathQuest.Infrastructure.Identity;
using MathQuest.Infrastructure.Identity.Mapping;
using Microsoft.AspNetCore.Identity;

namespace MathQuest.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private const string DefaultTempPassword = "Test#1234"; // 테스트 환경 전용
    private readonly UserManager<AppUser> _userManager;

    public UserRepository(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<User?> GetByIdAsync(string id, CancellationToken ct = default)
        => (await _userManager.FindByIdAsync(id))?.ToDomain();

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => (await _userManager.FindByEmailAsync(email))?.ToDomain();

    public async Task<bool> EmailExistsAsync(string email, CancellationToken ct = default)
    {
        var user = await _userManager.FindByEmailAsync(email);
        return user != null;
    }

    public async Task<User> AddAsync(User user, CancellationToken ct = default)
    {
        var entity = user.ToPersistence();
        // 패스워드 외부에서 들어오는 구조로 바꾸기 전, 테스트 안정성을 위해 상수 단순화
        var result = await _userManager.CreateAsync(entity, DefaultTempPassword);
        if (!result.Succeeded)
            throw new InvalidOperationException("Create failed: " + string.Join(",", result.Errors.Select(e => e.Code + ":" + e.Description)));
        return (await _userManager.FindByIdAsync(entity.Id))!.ToDomain();
    }

    public async Task UpdateAsync(User user, CancellationToken ct = default)
    {
        var entity = await _userManager.FindByIdAsync(user.Id)
                     ?? throw new InvalidOperationException("User not found");
        entity.ApplyDomain(user);
        var result = await _userManager.UpdateAsync(entity);
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(",", result.Errors.Select(e => e.Description)));
    }
}