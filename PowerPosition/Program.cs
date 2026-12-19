using PowerPosition;
using Axpo;
using PowerPosition.Services;

var builder = Host.CreateApplicationBuilder(args);

//Axpo applications External Dependencies
builder.Services.AddSingleton<IPowerService, PowerService>();

//Application Services
builder.Services.AddSingleton<IPowerTradeService, PowerTradeService>();
builder.Services.AddSingleton<IPowerPositionAggregator, PowerPositionAggregator>();


builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
