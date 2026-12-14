using System;
using System.Collections.Generic;
using System.Text;

namespace AgentHub;

public class ReportAgent
{
    public string Generate(string prompt)
    {
        $"Generating report for prompt: {prompt}".WriteLine(MessageType.Started);

        Thread.Sleep(TimeSpan.FromSeconds(3));

        "Report generated.".WriteLine(MessageType.Success);

        return "Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.";
    }

    public async Task<string> GenerateAsync(string prompt, CancellationToken token = default, IProgress<int>? progress = null)
    {
        $"Generating report for prompt: {prompt}".WriteLine(MessageType.Started);

        for (int percent = 0; percent <= 100; percent += 20)
        {
            if (token.IsCancellationRequested)
            {
                "Report generation cancelled.".WriteLine(MessageType.Cancelled);

                throw new OperationCanceledException();
                
               // token.ThrowIfCancellationRequested();
                
            }

            await Task.Delay(TimeSpan.FromSeconds(3));
           
            progress?.Report(percent);
        }
        

        "Report generated.".WriteLine(MessageType.Success);

        return "Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.";
    }
}
