using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace AgentOcrService;

public class OcrJobConsumerService(ILogger<OcrJobConsumerService> logger, Channel<string> channel) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach(var path in channel.Reader.ReadAllAsync(stoppingToken))
        {
            logger.LogInformation("Przetwarzanie OCR pliku {p} uruchomiono", path);
            await Task.Delay(TimeSpan.FromSeconds(30));
            logger.LogInformation("Przetwarzanie OCR pliku {p} zakończone.", path);
        }

        
    }
}
