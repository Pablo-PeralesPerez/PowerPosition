using Microsoft.Extensions.Logging.Abstractions;
using PowerPosition.Handlers;
using PowerPosition.Models;
using PowerPosition.Services;

namespace PowerPosition.Tests.Handlers
{
    public class GeneratePowerPositionHandlerTests
    {
        [Fact]
        public async Task GenerateAsync_WhenSuccessful_ReturnsCsvFilePath()
        {
            // Arrange
            var tradeDate = new DateTime(2026, 12, 19);
            var extractionDate = new DateTime(2026, 12, 19, 14, 30, 0);

            var positions = new List<PowerTradePosition>
            {
                new(tradeDate.AddDays(-1).AddHours(23), 100),
                new(tradeDate, 200)
            };

            var expectedFilePath = "Output/PowerPosition_20261219_1430.csv";

            var aggregator = new FakePowerPositionAggregator(positions);
            var csvService = new FakeCsvService(expectedFilePath);

            var handler = new GeneratePowerPositionHandler(
                aggregator,
                csvService,
                NullLogger<GeneratePowerPositionHandler>.Instance);

            // Act
            var result = await handler.GenerateAsync(tradeDate, extractionDate);

            // Assert
            Assert.Equal(expectedFilePath, result);
            Assert.Equal(tradeDate, aggregator.RequestedDate);
            Assert.Equal(positions, csvService.ReceivedPositions);
            Assert.Equal(extractionDate, csvService.ReceivedExtractionDate);
        }
        [Fact]
        public async Task GenerateAsync_WhenAggregationFails_PropagatesException()
        {
            // Arrange
            var tradeDate = new DateTime(2026, 12, 19);
            var extractionDate = new DateTime(2026, 12, 19, 14, 30, 0);

            var aggregator = new FakePowerPositionAggregator(
                new InvalidOperationException("Aggregation failed"));

            var csvService = new FakeCsvService("unused");

            var handler = new GeneratePowerPositionHandler(
                aggregator,
                csvService,
                NullLogger<GeneratePowerPositionHandler>.Instance);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => handler.GenerateAsync(tradeDate, extractionDate));

            Assert.False(csvService.WasCalled);
        }
        [Fact]
        public async Task GenerateAsync_WhenCsvGenerationFails_PropagatesException()
        {
            // Arrange
            var tradeDate = new DateTime(2026, 12, 19);
            var extractionDate = new DateTime(2026, 12, 19, 14, 30, 0);

            var positions = new List<PowerTradePosition>
            {
                new(tradeDate.AddDays(-1).AddHours(23), 100)
            };

            var aggregator = new FakePowerPositionAggregator(positions);

            var csvService = new FakeCsvService(
                new IOException("CSV generation failed"));

            var handler = new GeneratePowerPositionHandler(
                aggregator,
                csvService,
                NullLogger<GeneratePowerPositionHandler>.Instance);

            // Act & Assert
            await Assert.ThrowsAsync<IOException>(
                () => handler.GenerateAsync(tradeDate, extractionDate));

            Assert.True(csvService.WasCalled);
        }
        [Fact]
        public async Task GenerateAsync_WhenCancelled_ThrowsOperationCanceledException()
        {
            // Arrange
            var tradeDate = new DateTime(2026, 12, 19);
            var extractionDate = new DateTime(2026, 12, 19, 14, 30, 0);

            using var cancellationTokenSource = new CancellationTokenSource();
            await cancellationTokenSource.CancelAsync();

            var aggregator = new FakePowerPositionAggregator(
                new List<PowerTradePosition>());

            var csvService = new FakeCsvService("unused");

            var handler = new GeneratePowerPositionHandler(
                aggregator,
                csvService,
                NullLogger<GeneratePowerPositionHandler>.Instance);

            // Act & Assert
            await Assert.ThrowsAnyAsync<OperationCanceledException>(
                () => handler.GenerateAsync(
                    tradeDate,
                    extractionDate,
                    cancellationTokenSource.Token));

            Assert.False(csvService.WasCalled);
        }
        public class FakePowerPositionAggregator : IPowerPositionAggregator
        {
            private readonly List<PowerTradePosition>? _positions;
            private readonly Exception? _exception;

            public DateTime? RequestedDate { get; private set; }

            public FakePowerPositionAggregator(List<PowerTradePosition> positions)
            {
                _positions = positions;
            }

            public FakePowerPositionAggregator(Exception exception)
            {
                _exception = exception;
            }

            public Task<List<PowerTradePosition>> AggregateAsync(
                DateTime date,
                CancellationToken cancellationToken = default)
            {
                RequestedDate = date;

                cancellationToken.ThrowIfCancellationRequested();

                if (_exception is not null)
                {
                    throw _exception;
                }

                return Task.FromResult(_positions!);
            }
        }

        public class FakeCsvService : ICsvService
        {
            private readonly string _filePath;

            public bool WasCalled { get; private set; }

            public List<PowerTradePosition>? ReceivedPositions { get; private set; }

            public DateTime? ReceivedExtractionDate { get; private set; }

            public FakeCsvService(string filePath)
            {
                _filePath = filePath;
            }
            private readonly Exception? _exception;

            public FakeCsvService(Exception exception)
            {
                _filePath = string.Empty;
                _exception = exception;
            }

            public Task<string> GenerateCsvAsync(
                List<PowerTradePosition> positions,
                DateTime extractionDate,
                CancellationToken cancellationToken = default)
            {
                WasCalled = true;
                ReceivedPositions = positions;
                ReceivedExtractionDate = extractionDate;

                cancellationToken.ThrowIfCancellationRequested();

                if (_exception is not null)
                {
                    throw _exception;
                }


                return Task.FromResult(_filePath);
            }
        }
    }
}
