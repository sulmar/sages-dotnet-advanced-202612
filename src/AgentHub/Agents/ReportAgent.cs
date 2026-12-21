using System;
using System.Collections.Generic;
using System.Text;

namespace AgentHub.Agents;


public class ReportAgent(TimeProvider timeProvider)
{


    public ReportAgent() : this(TimeProvider.System)
    {
        
    }

    public string Generate(string prompt)
    {
        $"Generating report for prompt: {prompt}".WriteLine(MessageType.Started);

        Thread.Sleep(TimeSpan.FromSeconds(3));

        "Report generated.".WriteLine(MessageType.Success);

        return "Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.";
    }

    [AgentTool("generate_report", "Generuje raport dla podanego tematu")]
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

//            token.ThrowIfCancellationRequested();

            await Task.Delay(TimeSpan.FromSeconds(3), timeProvider, token);
           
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


