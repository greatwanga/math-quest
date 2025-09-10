using System.Threading.Tasks;

namespace MathQuest.Infrastructure.Seed;

public interface IInfrastructureSeeder
{
    Task SeedAsync(CancellationToken ct = default);
}