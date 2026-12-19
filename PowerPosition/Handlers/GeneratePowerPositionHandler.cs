using PowerPosition.Models;
using PowerPosition.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace PowerPosition.Handlers
{
    public class GeneratePowerPositionHandler : IGeneratePowerPositionHandler
    {
        private readonly IPowerPositionAggregator _aggregator;
        private readonly ICsvService _csvService;
        private readonly ILogger<GeneratePowerPositionHandler> _logger;

        public GeneratePowerPositionHandler(IPowerPositionAggregator aggregator, ICsvService csvService, ILogger<GeneratePowerPositionHandler> logger)
        {
            _aggregator = aggregator;
            _csvService = csvService;
            _logger = logger;
        }

        public async Task<string> GenerateAsync(DateTime tradeDate, DateTime extractionGenerationDateTime, CancellationToken cancellationToken = default)
        {
            try
            {
                _logger.LogInformation("Starting Power Position extraction for {TradeDate:yyyy-MM-dd}", tradeDate);

                //Aggregate the power trades
                List<PowerTradePosition> positions = await _aggregator.AggregateAsync(tradeDate, cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();

                //Generate the CSV file
                string csvFilePath = await _csvService.GenerateCsvAsync(positions, extractionGenerationDateTime, cancellationToken);

                _logger.LogInformation("Power Position extracted to CSV in path {CsvFilePath}", csvFilePath);

                return csvFilePath;
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Power Position extraction was cancelled for {TradeDate:yyyy-MM-dd}",tradeDate);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,"Power Position extraction failed for {TradeDate:yyyy-MM-dd}", tradeDate);

                throw;
            }
        }
    }
}
