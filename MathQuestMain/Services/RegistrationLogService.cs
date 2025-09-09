using Microsoft.EntityFrameworkCore;

using MathQuestMain.Data;
using MathQuestMain.Models;

namespace MathQuestMain.Services
{
    public class RegistrationLogService : IRegistrationLogService
    {
        private readonly ApplicationDbContext _context;

        public RegistrationLogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task LogRegistrationAttemptAsync(string email, string? name, bool isSuccess,
            RegistrationFailureReason failureReason, string ipAddress, string userAgent,
            string? referrerUrl = null, string? source = null, string? userId = null)
        {
            var registrationLog = new RegistrationLog
            {
                UserId = userId,
                Email = email,
                Name = name,
                IsSuccess = isSuccess,
                FailureReason = isSuccess ? null : failureReason.ToString(),
                IpAddress = ipAddress,
                UserAgent = userAgent,
                ReferrerUrl = referrerUrl,
                RegistrationSource = source ?? "web",
                AttemptTime = DateTime.Now
            };

            _context.RegistrationLogs.Add(registrationLog);
            await _context.SaveChangesAsync();
        }

        public async Task<List<RegistrationLog>> GetRegistrationLogsAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.RegistrationLogs.Include(r => r.Account).AsQueryable();

            if (startDate.HasValue)
                query = query.Where(r => r.AttemptTime >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(r => r.AttemptTime <= endDate.Value);

            return await query.OrderByDescending(r => r.AttemptTime).ToListAsync();
        }

        public async Task<Dictionary<string, int>> GetRegistrationStatsByDateAsync(DateTime startDate, DateTime endDate)
        {
            var registrations = await _context.RegistrationLogs
                .Where(r => r.AttemptTime >= startDate && r.AttemptTime <= endDate && r.IsSuccess)
                .GroupBy(r => r.AttemptTime.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .OrderBy(x => x.Date)
                .ToListAsync();

            return registrations.ToDictionary(
                x => x.Date.ToString("yyyy-MM-dd"),
                x => x.Count
            );
        }

        public async Task<Dictionary<string, int>> GetFailureReasonsStatsAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            var query = _context.RegistrationLogs
                .Where(r => !r.IsSuccess && !string.IsNullOrEmpty(r.FailureReason))
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(r => r.AttemptTime >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(r => r.AttemptTime <= endDate.Value);

            var failureStats = await query
                .GroupBy(r => r.FailureReason)
                .Select(g => new { Reason = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToListAsync();

            return failureStats.ToDictionary(
                x => x.Reason ?? "Unknown",
                x => x.Count
            );
        }

        public async Task<RegistrationInfo?> GetRegistrationInfoAsync(string userId)
        {
            return await _context.RegistrationLogs
                .Where(r => r.UserId == userId && r.IsSuccess)
                .Select(r => new RegistrationInfo
                {
                    IpAddress = r.IpAddress,
                    UserAgent = r.UserAgent,
                    ReferrerUrl = r.ReferrerUrl,
                    Source = r.RegistrationSource,
                    AttemptTime = r.AttemptTime
                })
                .FirstOrDefaultAsync();
        }
    }
}