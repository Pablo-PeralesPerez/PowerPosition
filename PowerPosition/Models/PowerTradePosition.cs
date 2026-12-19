
namespace PowerPosition.Models
{
    public sealed record PowerTradePosition
    {
        public DateTime LocalTime { get; init; }
        public double Volume { get; init; }

        public PowerTradePosition(DateTime localTime, double volume)
        {
            LocalTime = localTime;
            Volume = volume;
        }
    }
}
