using System.Threading.Channels;

namespace AgentOcrService;

public class OcrJobPublisherService(ILogger<OcrJobPublisherService> logger, Channel<string> channel) : BackgroundService
{
    private const string Folder = "scans";
    private readonly string _path = Path.Combine(AppContext.BaseDirectory, Folder);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        if (!Directory.Exists(_path))
            Directory.CreateDirectory(_path);


        using var watcher = new FileSystemWatcher(_path)
        {
            IncludeSubdirectories = false,
            Filter = "*.jpg",
            NotifyFilter = NotifyFilters.FileName
        };

        watcher.Created += async (sender, e) =>
        {
            logger.LogInformation("Wykryto nowy plik {path}", e.FullPath);

            await channel.Writer.WriteAsync(e.FullPath, stoppingToken);
           
        };

        watcher.EnableRaisingEvents = true; // bardzo ważne!

        await Task.Delay(Timeout.Infinite, stoppingToken);



    }
}