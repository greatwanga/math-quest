using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

using MathQuestMain.Data;
using MathQuestMain.Models;

namespace MathQuestMain.Services
{
    public class LoginLogService : ILoginLogService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Account> _userManager;

        public LoginLogService(ApplicationDbContext context, UserManager<Account> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task LogLoginAttemptAsync(string email, bool isSuccess, LoginFailureReason failureReason, string ipAddress, string userAgent)
        {
            // 회원 테이블에 존재하는 사용자인지 확인
            var user = await _userManager.FindByEmailAsync(email);
            
            // 사용자가 존재하는 경우에만 로그 기록
            if (user != null)
            {
                var loginLog = new LoginLog
                {
                    UserId = user.Id,
                    Email = email,
                    IsSuccess = isSuccess,
                    FailureReason = isSuccess ? null : failureReason.ToString(),
                    IpAddress = ipAddress,
                    UserAgent = userAgent,
                    LoginAttemptTime = DateTime.Now
                };

                _context.LoginLogs.Add(loginLog);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<LoginLog>> GetLoginLogsAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.LoginLogs.Include(l => l.Account).AsQueryable();

            if (startDate.HasValue)
                query = query.Where(l => l.LoginAttemptTime >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(l => l.LoginAttemptTime <= endDate.Value);

            return await query.OrderByDescending(l => l.LoginAttemptTime).ToListAsync();
        }

        public async Task<List<LoginLog>> GetUserLoginLogsAsync(string userId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.LoginLogs.Where(l => l.UserId == userId).AsQueryable();

            if (startDate.HasValue)
                query = query.Where(l => l.LoginAttemptTime >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(l => l.LoginAttemptTime <= endDate.Value);

            return await query.OrderByDescending(l => l.LoginAttemptTime).ToListAsync();
        }

        public async Task<int> GetTotalLoginCountAsync(string userId)
        {
            return await _context.LoginLogs
                .Where(l => l.UserId == userId && l.IsSuccess)
                .CountAsync();
        }

        public async Task<DateTime?> GetFirstLoginDateAsync(string userId)
        {
            return await _context.LoginLogs
                .Where(l => l.UserId == userId && l.IsSuccess)
                .OrderBy(l => l.LoginAttemptTime)
                .Select(l => l.LoginAttemptTime)
                .FirstOrDefaultAsync();
        }

        public async Task<DateTime?> GetLastLoginDateAsync(string userId)
        {
            return await _context.LoginLogs
                .Where(l => l.UserId == userId && l.IsSuccess)
                .OrderByDescending(l => l.LoginAttemptTime)
                .Select(l => l.LoginAttemptTime)
                .FirstOrDefaultAsync();
        }
    }
}