using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PowerPosition.Config;
using PowerPosition.Services;
using PowerPosition.Models;

namespace PowerPosition.Tests.Services
{
    public class CsvServiceTests : IDisposable
    {
        private readonly string _outputDirectory;
        private readonly CsvService _csvService;

        public CsvServiceTests()
        {
            _outputDirectory = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

            var settings = Options.Create(new CsvSettings
            {
                OutputDirectory = _outputDirectory
            });

            var logger = LoggerFactory
                .Create(builder => { })
                .CreateLogger<CsvService>();

            _csvService = new CsvService(logger, settings);
        }

        public void Dispose()
        {
            if (Directory.Exists(_outputDirectory))
            {
                Directory.Delete(_outputDirectory, true);
            }
        }

        [Fact]
        public async Task GenerateCsvAsync_WithPositions_CreatesExpectedCsv()
        {
            // Arrange
            var date = new DateTime(2026, 12, 19, 14, 30, 0);

            var positions = new List<PowerTradePosition>
            {
                new(date.Date.AddDays(-1).AddHours(23), 150.5),
                new(date.Date, 200),
                new(date.Date.AddHours(1), 175.25)
            };

            // Act
            var filePath = await _csvService.GenerateCsvAsync(
                positions,
                date);

            // Assert
            Assert.True(File.Exists(filePath));

            var expectedFileName = "PowerPosition_20261219_1430.csv";

            Assert.Equal(expectedFileName, Path.GetFileName(filePath));

            var lines = await File.ReadAllLinesAsync(filePath);

            Assert.Equal(4, lines.Length);
            Assert.Equal("Local Time,Volume", lines[0]);
            Assert.Equal("23:00,150.5", lines[1]);
            Assert.Equal("00:00,200", lines[2]);
            Assert.Equal("01:00,175.25", lines[3]);
        }

        [Fact]
        public async Task GenerateCsvAsync_WithEmptyPositions_CreatesHeaderOnly()
        {
            // Arrange
            var date = new DateTime(2026, 12, 19);

            var positions = new List<PowerTradePosition>();

            // Act
            var filePath = await _csvService.GenerateCsvAsync(
                positions,
                date);

            // Assert
            var lines = await File.ReadAllLinesAsync(filePath);

            Assert.Single(lines);
            Assert.Equal("Local Time,Volume", lines[0]);
        }

        [Fact]
        public async Task GenerateCsvAsync_WhenDirectoryDoesNotExist_CreatesDirectory()
        {
            // Arrange
            var date = new DateTime(2026, 12, 19);

            Assert.False(Directory.Exists(_outputDirectory));

            // Act
            await _csvService.GenerateCsvAsync(
                new List<PowerTradePosition>(),
                date);

            // Assert
            Assert.True(Directory.Exists(_outputDirectory));
        }
    }
}
