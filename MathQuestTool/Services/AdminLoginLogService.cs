using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MathQuestTool.Data;
using MathQuestTool.Models;

namespace MathQuestTool.Services
{
    public class AdminLoginLogService : IAdminLoginLogService
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<Admin> _userManager;

        public AdminLoginLogService(ApplicationDbContext context, UserManager<Admin> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task LogLoginAttemptAsync(string email, bool isSuccess, AdminLoginFailureReason failureReason, string ipAddress, string userAgent)
        {
            // 관리자 테이블에 존재하는 사용자인지 확인
            var admin = await _userManager.FindByEmailAsync(email);
            
            // 관리자가 존재하는 경우에만 로그 기록
            if (admin != null)
            {
                var loginLog = new AdminLoginLog
                {
                    AdminId = admin.Id,
                    Email = email,
                    IsSuccess = isSuccess,
                    FailureReason = isSuccess ? null : failureReason.ToString(),
                    IpAddress = ipAddress,
                    UserAgent = userAgent,
                    LoginAttemptTime = DateTime.Now
                };

                _context.AdminLoginLogs.Add(loginLog);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<AdminLoginLog>> GetAdminLoginLogsAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.AdminLoginLogs.Include(l => l.Admin).AsQueryable();

            if (startDate.HasValue)
                query = query.Where(l => l.LoginAttemptTime >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(l => l.LoginAttemptTime <= endDate.Value);

            return await query.OrderByDescending(l => l.LoginAttemptTime).ToListAsync();
        }

        public async Task<List<AdminLoginLog>> GetAdminLoginLogsAsync(string adminId, DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.AdminLoginLogs.Where(l => l.AdminId == adminId).AsQueryable();

            if (startDate.HasValue)
                query = query.Where(l => l.LoginAttemptTime >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(l => l.LoginAttemptTime <= endDate.Value);

            return await query.OrderByDescending(l => l.LoginAttemptTime).ToListAsync();
        }
    }
}