using System;
using System.Collections.Generic;
using System.Text;

namespace PowerPosition.Handlers
{
    public interface IGeneratePowerPositionHandler
    {
        Task<String> GenerateAsync(DateTime tradeDate, DateTime extractionGenerationDateTime, CancellationToken cancellationToken = default);
    }
}
