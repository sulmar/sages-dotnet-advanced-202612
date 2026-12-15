using AgentHub.Agents;
using System.Diagnostics;

namespace AgentHub;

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



public class CustomerFeedbackAgent(string[] documents) : IAgent
{
    public Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        "Customer feedback analysis started.".WriteLine(MessageType.Started);

        var stopwatch = Stopwatch.StartNew();

        int total = 0;

        foreach(var document in documents)
        {
            total += Analize(document);
        }

        stopwatch.Stop();

        $"Elapsed time for customer feedback analysis: {stopwatch.Elapsed.TotalMilliseconds:0}ms".WriteLine(MessageType.Diagnostic);

        return Task.FromResult( $"W analizowanych dokumentach znaleziono {total} słów kluczowych związanych z reklamacjami." );


    }

    private int Analize(string document)
    {
        return document.Split(' ') // tokenizacja dokumentu na słowa
            .Count(word => word.Contains("reklamacja", StringComparison.OrdinalIgnoreCase));
    }
}