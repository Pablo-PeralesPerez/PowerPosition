using PowerPosition.Models;

namespace PowerPosition.Services
{
    public interface IPowerPositionAggregator
    {
        Task<List<PowerTradePosition>> AggregateAsync(DateTime date, CancellationToken cancellationToken);
    }
}
