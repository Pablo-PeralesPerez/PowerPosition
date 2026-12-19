using PowerPosition;
using Axpo;
using PowerPosition.Services;
using PowerPosition.Config;
using PowerPosition.Handlers;

var builder = Host.CreateApplicationBuilder(args);

//Axpo applications External Dependencies
builder.Services.AddSingleton<IPowerService, PowerService>();

//Application Services
builder.Services.AddSingleton<IPowerTradeService, PowerTradeService>();
builder.Services.AddSingleton<IPowerPositionAggregator, PowerPositionAggregator>();
builder.Services.AddSingleton<IGeneratePowerPositionHandler, GeneratePowerPositionHandler>();

builder.Services.AddSingleton<ICsvService, CsvService>();

builder.Services.Configure<CsvSettings>(builder.Configuration.GetSection("CsvSettings"));
builder.Services.Configure<SchedulerSettings>(builder.Configuration.GetSection("SchedulerSettings"));


builder.Services.AddHostedService<Worker>();

var host = builder.Build();
host.Run();
