using Axpo;

namespace PowerPosition.Services
{
    public interface IPowerTradeService
    {
        Task<List<PowerTrade>> GetPowerTradesAsync(DateTime date, CancellationToken cancellationToken = default);
    }
}
