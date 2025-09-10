using MathQuest.Domain.Entities;

namespace MathQuest.Domain.Interfaces.Repositories;

public interface IRegistrationLogRepository
{
    Task AddAsync(RegistrationLog log, CancellationToken ct = default);

    Task<IReadOnlyList<RegistrationLog>> GetRangeAsync(
        DateTimeOffset? start = null,
        DateTimeOffset? end = null,
        CancellationToken ct = default);

    Task<IReadOnlyList<RegistrationLog>> GetByEmailAsync(
        string email,
        CancellationToken ct = default);

    Task<int> GetSuccessCountAsync(
        DateTimeOffset? start = null,
        DateTimeOffset? end = null,
        CancellationToken ct = default);

    Task<IDictionary<string, int>> GetFailureCountsAsync(
        DateTimeOffset? start = null,
        DateTimeOffset? end = null,
        CancellationToken ct = default);
}