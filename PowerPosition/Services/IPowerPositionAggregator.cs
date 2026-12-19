using PowerPosition.Models;
using Axpo;

namespace PowerPosition.Services
{
    public interface IPowerPositionAggregator
    {
        Task<List<PowerTradePosition>> AggregateAsync(DateTime date, CancellationToken cancellationToken);
    }
}
