using AgentHub.Agents;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace AgentHub;

public class CustomerFeedbackAgent(string[] documents) : IAgent
{
    public Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        "Customer feedback analysis started.".WriteLine(MessageType.Started);

        var stopwatch = Stopwatch.StartNew();

        var results = new ConcurrentBag<int>();

        //foreach (var document in documents)
        //{
        //    total += Analize(document);
        //}

        Parallel.ForEach(documents, document =>
        {
            var result = Analize(document);

            results.Add(result);
        });

        int total = results.Sum();

        stopwatch.Stop();

        $"Elapsed time for customer feedback analysis: {stopwatch.Elapsed.TotalMilliseconds:0}ms".WriteLine(MessageType.Diagnostic);

        return Task.FromResult( $"W analizowanych dokumentach znaleziono {total} słów kluczowych związanych z reklamacjami." );


    }

    private int Analize(string document)
    {
        $"Analyzing document {document} for keywords related to complaints...".WriteLine(MessageType.Diagnostic);

        return document.Split(' ') // tokenizacja dokumentu na słowa
            .Count(word => word.Contains("reklamacja", StringComparison.OrdinalIgnoreCase));
    }
}