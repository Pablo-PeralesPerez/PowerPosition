using Microsoft.Extensions.Options;
using PowerPosition.Config;
using PowerPosition.Models;
using System.Globalization;
using System.Text;

namespace PowerPosition.Services
{
    public class CsvService : ICsvService
    {
        private readonly ILogger<CsvService> _logger;
        private readonly CsvSettings _settings;

        public CsvService(ILogger<CsvService> logger, IOptions<CsvSettings> settings)
        {
            _logger = logger;
            _settings = settings.Value;
        }

        public async Task<string> GenerateCsvAsync(List<PowerTradePosition> positions, DateTime extractionDate, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            Directory.CreateDirectory(_settings.OutputDirectory);

            string filename = $"PowerPosition_{extractionDate:yyyyMMdd_HHmm}.csv";

            string filepath = Path.Combine(_settings.OutputDirectory, filename);
            try
            {
                await using var writer = new StreamWriter(filepath, false, new UTF8Encoding(false));

                // Write CSV header
                await writer.WriteLineAsync("Local Time,Volume");

                positions.ForEach(async position =>
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var line = string.Join(",", position.LocalTime.ToString("HH:mm", 
                        CultureInfo.InvariantCulture), 
                        position.Volume.ToString(CultureInfo.InvariantCulture));
                    await writer.WriteLineAsync(line);
                });

                _logger.LogInformation("CSV file generated successfully at path: {filepath}. Positions: {PositionCount}", filepath, positions.Count);
                return filepath;
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create CSV file in path: {filepath}", filepath);
                throw;
            }
        }
    }
}
