using MathQuestMain.Models;

namespace MathQuestMain.Services
{
    public interface IRegistrationLogService
    {
        Task LogRegistrationAttemptAsync(string email, string? name, bool isSuccess,
            RegistrationFailureReason failureReason, string ipAddress, string userAgent, 
            string? referrerUrl = null, string? source = null, string? userId = null);
            
        Task<List<RegistrationLog>> GetRegistrationLogsAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<Dictionary<string, int>> GetRegistrationStatsByDateAsync(DateTime startDate, DateTime endDate);
        Task<Dictionary<string, int>> GetFailureReasonsStatsAsync(DateTime? startDate = null, DateTime? endDate = null);
        
        Task<RegistrationInfo?> GetRegistrationInfoAsync(string userId);
    }
}