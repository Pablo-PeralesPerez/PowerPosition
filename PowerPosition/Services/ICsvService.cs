
using PowerPosition.Models;

namespace PowerPosition.Services
{
    public interface ICsvService
    {
        Task<string> GenerateCsvAsync(List<PowerTradePosition> positions, DateTime extractionDate, CancellationToken cancellationToken = default);
    }
}
