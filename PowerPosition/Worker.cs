using Axpo;
using Microsoft.Extensions.Options;
using PowerPosition.Config;
using PowerPosition.Handlers;
using PowerPosition.Services;

namespace PowerPosition;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IGeneratePowerPositionHandler _handler;
    private readonly SchedulerSettings _schedulerSettings;

    public Worker(ILogger<Worker> logger, IGeneratePowerPositionHandler powerPositionHandler, IOptions<SchedulerSettings> schedulerSettings)
    {
        _logger = logger;
        _handler = powerPositionHandler;
        _schedulerSettings = schedulerSettings.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        if(_schedulerSettings.IntervalMinutes <= 0)
        {
            throw new InvalidOperationException("IntervalMinutes must be greater than 0.");
        }

        TimeSpan interval = TimeSpan.FromMinutes(_schedulerSettings.IntervalMinutes);

        _logger.LogInformation("Power Position Worker initialized. Interval configured to {Interval}", interval);

        // The first execution happens immediately when the service starts, so we record the current time.
        DateTime nextExecution = DateTime.Now;
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                DateTime extractionStart = DateTime.Now;

                _logger.LogInformation("Starting scheduled extraction at {ExtractionStart}", extractionStart);

                try
                {
                    await _handler.GenerateAsync(nextExecution, DateTime.Now, cancellationToken);
                }
                catch (OperationCanceledException)
                        when (cancellationToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Scheduled extraction failed. The Worker will continue running.");
                }

                //Calculate the next execution time based on the configured interval.
                nextExecution = extractionStart.Add(interval);

                DateTime currentTime = DateTime.Now;

                /*
                 * Skip expired execution slots instead of building
                 * an unlimited queue of pending extractions.
                 */

                if(nextExecution <= currentTime)
                {
                    long missedIntervals = (long)Math.Floor((currentTime - nextExecution).Ticks / (double)interval.Ticks);
                    nextExecution = nextExecution.AddTicks(
                        interval.Ticks * missedIntervals);

                    _logger.LogWarning(
                        "The extraction exceeded its scheduled interval. " +
                        "{MissedIntervals} scheduled execution(s) were skipped. " +
                        "Next execution: {NextExecution:yyyy-MM-dd HH:mm:ss}",
                        missedIntervals,
                        nextExecution);
                }

                TimeSpan delay = nextExecution - DateTime.Now;
                _logger.LogInformation(
                    "Next extraction scheduled for {NextExecution:yyyy-MM-dd HH:mm:ss}",
                    nextExecution);

                if (delay > TimeSpan.Zero)
                {
                    await Task.Delay(delay, cancellationToken);
                }

            }
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            // Expected when the application is shutting down.
        }

        _logger.LogInformation("Power Position Worker stopped.");

    }
}
