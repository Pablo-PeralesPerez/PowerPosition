using Axpo;
using PowerPosition.Services;

namespace PowerPosition;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IPowerTradeService _powerTradeService;

    public Worker(ILogger<Worker> logger, IPowerTradeService powerTradeService)
    {
        _logger = logger;
        _powerTradeService = powerTradeService;
    }

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        DateTime date = DateTime.Today;

        try
        {
            _logger.LogInformation("Starting to fetch extraction test for date: {date:yyyy-MM-dd}", date);

            List<PowerTrade> trades = await _powerTradeService.GetPowerTradesAsync(date, cancellationToken);

            _logger.LogInformation("Successfully fetched {tradeCount} power trades.", trades.Count());

            trades.ForEach(trade => 
            {
                _logger.LogInformation("Trade {TradeId}: {PeriodCount} periods.", trade.TradeId, trade.Periods.Length);

                foreach(var period in trade.Periods.Take(3)) // Take first 3 periods for the initial test
                {
                    _logger.LogInformation("Period {PeriodNumber}: Volume {Volume}", period.Period, period.Volume);
                }
            });
        }
        catch (OperationCanceledException) 
            when(cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch(Exception ex)
        {
            _logger.LogError(ex, "An error occurred while fetching power trades.");
        }
    }
}
