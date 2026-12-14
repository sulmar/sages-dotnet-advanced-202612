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

    public async Task<string> GenerateAsync(string prompt)
    {
        $"Generating report for prompt: {prompt}".WriteLine(MessageType.Started);

        await Task.Delay(TimeSpan.FromSeconds(3));

        "Report generated.".WriteLine(MessageType.Success);

        return "Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.";
    }
}
