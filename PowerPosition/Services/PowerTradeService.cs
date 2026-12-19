using System;
using System.Collections.Generic;
using System.Text;

using Axpo;

namespace PowerPosition.Services
{
    public class PowerTradeService : IPowerTradeService
    {
        private readonly IPowerService _powerService;
        private readonly ILogger<PowerTradeService> _logger;

        public PowerTradeService(IPowerService powerService, ILogger<PowerTradeService> logger)
        {
            _powerService = powerService;
            _logger = logger;
        }

        public async Task<List<PowerTrade>> GetPowerTradesAsync(DateTime date, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                _logger.LogInformation("Retriving the Power Trades for the date: {date:yyyy-MM-dd}", date);

                IEnumerable<PowerTrade> trades = await _powerService.GetTradesAsync(date);

                cancellationToken.ThrowIfCancellationRequested();

                List<PowerTrade> result = trades.ToList();

                _logger.LogInformation("Retrieved {count} Power Trades for the date: {date:yyyy-MM-dd}", result.Count, date);

                return result;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch(Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve Power Trades for the date: {date:yyyy-MM-dd}", date);
                throw;
            }
        }
    }
}
