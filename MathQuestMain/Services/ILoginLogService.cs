using MathQuestMain.Models;

namespace MathQuestMain.Services
{
    public interface ILoginLogService
    {
        Task LogLoginAttemptAsync(string email, bool isSuccess, LoginFailureReason failureReason, string ipAddress, string userAgent);
        Task<List<LoginLog>> GetLoginLogsAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<List<LoginLog>> GetUserLoginLogsAsync(string userId, DateTime? startDate = null, DateTime? endDate = null);
        
        Task<int> GetTotalLoginCountAsync(string userId);
        Task<DateTime?> GetFirstLoginDateAsync(string userId);
        Task<DateTime?> GetLastLoginDateAsync(string userId);
    }
}