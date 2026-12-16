using AgentOcrService;
using System.Threading.Channels;

var builder = Host.CreateApplicationBuilder(args);

// builder.Services.AddSingleton(Channel.CreateUnbounded<string>()); // nieograniczonego rozmiaru

// builder.Services.AddSingleton(Channel.CreateBounded<string>(3)); // ograniczonego rozmiaru


builder.Services.AddSingleton(Channel.CreateBounded<string>(new BoundedChannelOptions(3)
{
    FullMode = BoundedChannelFullMode.Wait, // producent czeka 
    SingleReader = true, // jeden konsument OCR
    SingleWriter = false // zdarzenia FileSystemWatcher mogą powodowac wspolbiezne zapisy
})); // ograniczonego rozmiaru


builder.Services.AddHostedService<OcrJobPublisherService>();
builder.Services.AddHostedService<OcrJobConsumerService>();

var host = builder.Build();
host.Run();
