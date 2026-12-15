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

    public async Task<string> GenerateAsync(string prompt, IAgent agent, CancellationToken token = default, IProgress<int>? progress = null)
    {               
        var analysis = await agent.GenerateAsync(prompt, token);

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


public interface IAgent
{
    Task<string> GenerateAsync(string prompt, CancellationToken token);
}

public class FinalcialAgent : IAgent
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        "Financial report started.".WriteLine(MessageType.Started);
        await Task.Delay(TimeSpan.FromSeconds(4), token);
        "Financial report generated.".WriteLine(MessageType.Success);

        return "Szacunkowy koszt wdriżenia asystenta AI w dziale obsługi klienta to 150 000 PLN.";
    }
}

public class TechnicalAgent : IAgent
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        "Technical analysis started.".WriteLine(MessageType.Started);
        await Task.Delay(TimeSpan.FromSeconds(3), token);
        "Technical report generated.".WriteLine(MessageType.Success);

        return "Należy zapewnić integrację z systemem CRM.";
    }
}

public class RiskAgent : IAgent
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        "Risk analysis started.".WriteLine(MessageType.Started);
        await Task.Delay(TimeSpan.FromSeconds(2), token);
        "Risk report generated.".WriteLine(MessageType.Success);

        return "Należy zapewnic ochronę danych osobowych."; 
    }
}

// CompositeAgent - implementacja wzorca projektowego Composite
//
// Primary constructor
public class CompositeAgent(params IAgent[] agents) : IAgent 
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        string[] results = await Task.WhenAll(agents.Select(a => a.GenerateAsync(prompt, token)));

        var analysis = string.Join('\n', results);

        return analysis;
    }
}


