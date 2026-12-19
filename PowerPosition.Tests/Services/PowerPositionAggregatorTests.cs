using Axpo;
using Microsoft.Extensions.Logging;
using PowerPosition.Models;
using PowerPosition.Services;
using Xunit;

namespace PowerPosition.Tests.Services
{
    public class PowerPositionAggregatorTests
    {
        private readonly ILogger<PowerPositionAggregator> _logger;

        public PowerPositionAggregatorTests()
        {
            _logger = LoggerFactory
                .Create(builder => { })
                .CreateLogger<PowerPositionAggregator>();
        }

        private static PowerTrade CreateTrade(DateTime date, params double[] volumes)
        {
            var trade = PowerTrade.Create(date, volumes.Length);

            for (var i = 0; i < volumes.Length; i++)
            {
                trade.Periods[i].SetVolume(volumes[i]);
            }

            return trade;
        }

        [Fact]
        public async Task AggregateAsync_WithOneTrade_ReturnsExpectedPositions()
        {
            // Arrange
            var date = new DateTime(2026, 12, 15);

            var trade = CreateTrade(
                date,
                Enumerable.Repeat(10.0, 24).ToArray());

            var service = new FakePowerTradeService([trade]);
            var aggregator = new PowerPositionAggregator(service, _logger);

            // Act
            var result = await aggregator.AggregateAsync(date);

            // Assert
            Assert.Equal(24, result.Count);
            Assert.Equal(date.AddDays(-1).AddHours(23), result[0].LocalTime);
            Assert.Equal(date.AddHours(22), result[^1].LocalTime);
            Assert.All(result, position => Assert.Equal(10.0, position.Volume));
        }

        [Fact]
        public async Task AggregateAsync_WithMultipleTrades_SumsVolumes()
        {
            // Arrange
            var date = new DateTime(2026, 12, 15);

            var trade1 = CreateTrade(
                date,
                Enumerable.Repeat(10.0, 24).ToArray());

            var trade2 = CreateTrade(
                date,
                Enumerable.Repeat(20.0, 24).ToArray());

            var service = new FakePowerTradeService([trade1, trade2]);
            var aggregator = new PowerPositionAggregator(service, _logger);

            // Act
            var result = await aggregator.AggregateAsync(date);

            // Assert
            Assert.Equal(24, result.Count);
            Assert.All(result, position => Assert.Equal(30.0, position.Volume));
        }

        [Fact]
        public async Task AggregateAsync_WithNoTrades_ReturnsEmptyList()
        {
            // Arrange
            var date = new DateTime(2026, 12, 15);

            var service = new FakePowerTradeService([]);
            var aggregator = new PowerPositionAggregator(service, _logger);

            // Act
            var result = await aggregator.AggregateAsync(date);

            // Assert
            Assert.Empty(result);
        }

        [Fact]
        public async Task AggregateAsync_WithZeroVolumes_PreservesPositions()
        {
            // Arrange
            var date = new DateTime(2026, 12, 15);

            var trade = CreateTrade(
                date,
                Enumerable.Repeat(0.0, 24).ToArray());

            var service = new FakePowerTradeService([trade]);
            var aggregator = new PowerPositionAggregator(service, _logger);

            // Act
            var result = await aggregator.AggregateAsync(date);

            // Assert
            Assert.Equal(24, result.Count);
            Assert.All(result, position => Assert.Equal(0.0, position.Volume));
        }
    }

    public class FakePowerTradeService : IPowerTradeService
    {
        private readonly List<PowerTrade> _fakeTrades;

        public FakePowerTradeService(List<PowerTrade> fakeTrades)
        {
            _fakeTrades = fakeTrades;
        }

        public Task<List<PowerTrade>> GetPowerTradesAsync(DateTime date, CancellationToken cancellationToken)
        {
            return Task.FromResult(_fakeTrades);
        }
    }
}
