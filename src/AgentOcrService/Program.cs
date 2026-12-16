using AgentOcrService;
using System.Threading.Channels;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddSingleton(Channel.CreateUnbounded<string>()); // nieograniczonego rozmiaru

builder.Services.AddHostedService<OcrJobPublisherService>();
builder.Services.AddHostedService<OcrJobConsumerService>();

var host = builder.Build();
host.Run();
