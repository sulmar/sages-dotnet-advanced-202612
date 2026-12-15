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
        var analysis = await agent.GenerateAsync(prompt);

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
    Task<string> GenerateAsync(string prompt);
}

public class FinalcialAgent : IAgent
{
    public async Task<string> GenerateAsync(string prompt)
    {
        "Financial report started.".WriteLine(MessageType.Started);
        await Task.Delay(TimeSpan.FromSeconds(4));
        "Financial report generated.".WriteLine(MessageType.Success);

        return "Szacunkowy koszt wdriżenia asystenta AI w dziale obsługi klienta to 150 000 PLN.";
    }
}

public class TechnicalAgent : IAgent
{
    public async Task<string> GenerateAsync(string prompt)
    {
        "Technical analysis started.".WriteLine(MessageType.Started);
        await Task.Delay(TimeSpan.FromSeconds(3));
        "Technical report generated.".WriteLine(MessageType.Success);

        return "Należy zapewnić integrację z systemem CRM.";
    }
}

public class RiskAgent : IAgent
{
    public async Task<string> GenerateAsync(string prompt)
    {
        "Risk analysis started.".WriteLine(MessageType.Started);
        await Task.Delay(TimeSpan.FromSeconds(2));
        "Risk report generated.".WriteLine(MessageType.Success);

        return "Należy zapewnic ochronę danych osobowych.";
    }
}

// CompositeAgent - implementacja wzorca projektowego Composite
//
// Primary constructorte
public class CompositeAgent(params IAgent[] agents) : IAgent 
{
    public async Task<string> GenerateAsync(string prompt)
    {
        string[] results = await Task.WhenAll(agents.Select(a => a.GenerateAsync(prompt)));

        var analysis = string.Join('\n', results);

        return analysis;
    }
}


