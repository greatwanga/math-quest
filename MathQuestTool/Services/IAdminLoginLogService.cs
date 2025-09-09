using MathQuestTool.Models;

namespace MathQuestTool.Services
{
    public interface IAdminLoginLogService
    {
        Task LogLoginAttemptAsync(string email, bool isSuccess, AdminLoginFailureReason failureReason, string ipAddress, string userAgent);
        Task<List<AdminLoginLog>> GetAdminLoginLogsAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<List<AdminLoginLog>> GetAdminLoginLogsAsync(string adminId, DateTime? startDate = null, DateTime? endDate = null);
    }
}