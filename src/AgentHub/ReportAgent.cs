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

    public async Task<string> GenerateAsync(string prompt, FinalcialAgent finalcialAgent, TechnicalAgent technicalAgent, RiskAgent riskAgent, CancellationToken token = default, IProgress<int>? progress = null)
    {
        StringBuilder builder = new StringBuilder();

        builder.AppendLine(await finalcialAgent.GenerateAsync(prompt));
        builder.AppendLine(await technicalAgent.GenerateAsync(prompt));
        builder.AppendLine(await riskAgent.GenerateAsync(prompt));

        var analysis = builder.ToString();

        $"Generating report for prompt: {prompt}".WriteLine(MessageType.Started);

        for (int percent = 0; percent <= 100; percent += 20)
        {
            //if (token.IsCancellationRequested)
            //{                
            //    throw new OperationCanceledException();
            //}

            token.ThrowIfCancellationRequested();

            await Task.Delay(TimeSpan.FromSeconds(3), token);
           
            progress?.Report(percent);
        }
        

        "Report generated.".WriteLine(MessageType.Success);

        return $"""
            Pytanie: {prompt}

            Analizy: {analysis}

            Rekomendacja:
            Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.
            
            """;
            
    }
}

public class FinalcialAgent
{
    public async Task<string> GenerateAsync(string prompt)
    {
        "Financial report started.".WriteLine(MessageType.Started);
        await Task.Delay(TimeSpan.FromSeconds(4));
        return "Szacunkowy koszt wdriżenia asystenta AI w dziale obsługi klienta to 150 000 PLN.";
    }
}

public class TechnicalAgent
{
    public async Task<string> GenerateAsync(string prompt)
    {
        "Technical analysis started.".WriteLine(MessageType.Started);
        await Task.Delay(TimeSpan.FromSeconds(3));
        return "Należy zapewnić integrację z systemem CRM.";
    }
}

public class RiskAgent
{
    public async Task<string> GenerateAsync(string prompt)
    {
        "Risk analysis started.".WriteLine(MessageType.Started);
        await Task.Delay(TimeSpan.FromSeconds(2));
        return "Należy zapewnic ochronę danych osobowych.";
    }
}


