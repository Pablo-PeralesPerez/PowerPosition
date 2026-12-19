using Axpo;
using PowerPosition.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace PowerPosition.Services
{
    public class PowerPositionAggregator : IPowerPositionAggregator
    {
        private readonly ILogger<PowerPositionAggregator> _logger;
        private readonly IPowerTradeService _powerTradeService;

        //Get the London TimeZoneInfo object
        private static readonly TimeZoneInfo LondonTimeZone = TimeZoneInfo.FindSystemTimeZoneById("GMT Standard Time");

        public PowerPositionAggregator(IPowerTradeService powerTradeService, ILogger<PowerPositionAggregator> logger)
        {
            _powerTradeService = powerTradeService;
            _logger = logger;
        }

        public async Task<List<PowerTradePosition>> AggregateAsync(DateTime date, CancellationToken cancellationToken = default)
        {
            try
            {
                List<PowerTrade> trades = await _powerTradeService.GetPowerTradesAsync(date, cancellationToken);

                cancellationToken.ThrowIfCancellationRequested();

                Dictionary<DateTime, double> positions = new Dictionary<DateTime, double>();
                trades.ForEach(trade => 
                {
                    //The first period of the trade starts at 23:00 of the previous day
                    DateTime localStartDate = new DateTime(
                        trade.Date.Year,
                        trade.Date.Month,
                        trade.Date.Day,
                        0,0,0,
                        DateTimeKind.Unspecified).AddHours(-1);

                    //Convert first period start to UTC date
                    DateTime UTCStart = TimeZoneInfo.ConvertTimeToUtc(localStartDate, LondonTimeZone);

                    foreach (var period in trade.Periods)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        if (period.Period < 1)
                        {
                            throw new InvalidOperationException($"Invalid period value: {period.Period}");
                        }

                        /*Every period is 1 hour long, so we add the period number to localStartDate.
                        We subtract 1 because the first period starts at 23:00 of the previous day.
                        Also, Convert this local period time to clock time, not Machine time, just HH:mm*/
                        DateTime localPeriodTime = DateTime.SpecifyKind(TimeZoneInfo.ConvertTimeFromUtc(UTCStart.AddHours(period.Period - 1), LondonTimeZone), DateTimeKind.Unspecified);

                        //Now we aggregate the volume for specific period time
                        if (positions.ContainsKey(localPeriodTime))
                        {
                            positions[localPeriodTime] += period.Volume;

                        }
                        else
                        {
                            positions.Add(localPeriodTime, period.Volume);
                        }
                    }
                });

                //Now we simply return the aggregated positions as a list of PowerTradePosition objects
                return positions
                    .OrderBy(position => position.Key)
                    .Select(position => new PowerTradePosition(
                        position.Key,
                        position.Value))
                    .ToList();
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to aggregate PowerTrades from date: {date:yyyy-MM-dd}", date);
                throw;
            }
        }
    }
}
