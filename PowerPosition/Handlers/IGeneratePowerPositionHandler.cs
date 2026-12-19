namespace PowerPosition.Handlers
{
    public interface IGeneratePowerPositionHandler
    {
        Task<String> GenerateAsync(DateTime tradeDate, DateTime extractionGenerationDateTime, CancellationToken cancellationToken = default);
    }
}
