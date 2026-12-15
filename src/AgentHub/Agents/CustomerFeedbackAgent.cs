using System.Collections.Concurrent;
using System.Diagnostics;

namespace AgentHub.Agents;

public class CustomerFeedbackAgent(string[] documents) : IAgent
{
    public Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        "Customer feedback analysis started.".WriteLine(MessageType.Started);

        var stopwatch = Stopwatch.StartNew();

        var results = new ConcurrentBag<int>();

        int counter = 0;

        //foreach (var document in documents)
        //{
        //    total += Analize(document);
        //}

        /*
        var options = new ParallelOptions
        {
            CancellationToken = token,
            MaxDegreeOfParallelism = 2 // Environment.ProcessorCount
        };

        Parallel.ForEach(documents, options, document =>
        {
            var result = Analize(document);

            results.Add(result);

            // counter++;            
            Interlocked.Add(ref counter, 1);
            // Interlocked.Increment(ref counter); // skrócona wersja licznika wątków
        });

        int total = results.Sum();

        */

        // PLINQ - Parallel LINQ

        //int total = documents
        //    .AsParallel()
        //    .WithDegreeOfParallelism(2)
        //    .WithCancellation(token)
        //    .Select(Analize)                        
        //    .Sum();

        var options = new ParallelOptions
        {
            CancellationToken = token,
            MaxDegreeOfParallelism = 2 // Environment.ProcessorCount
        };
        
        Parallel.ForEachAsync(documents, async (document, token) =>
        {
            var result = await AnalizeAsync(document, token);
            Interlocked.Add(ref counter, 1);
        });

        int total = results.Sum();

        stopwatch.Stop();

        $"Elapsed time for customer feedback analysis: {stopwatch.Elapsed.TotalMilliseconds:0}ms".WriteLine(MessageType.Diagnostic);

        return Task.FromResult( $"W analizowanych {counter} dokumentach znaleziono {total} słów kluczowych związanych z reklamacjami." );


    }

    private int Analize(string document)
    {
        $"Analyzing document {document} for keywords related to complaints...".WriteLine(MessageType.Diagnostic);

        return document.Split(' ') // tokenizacja dokumentu na słowa
            .Count(word => word.Contains("reklamacja", StringComparison.OrdinalIgnoreCase));
    }


    private async Task<int> AnalizeAsync(string document, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();

        $"Analyzing document {document} for keywords related to complaints...".WriteLine(MessageType.Diagnostic);

        await Task.Delay(TimeSpan.FromMilliseconds(10), token); // symulacja opóźnienia w analizie dokumentu)

        return document.Split(' ') // tokenizacja dokumentu na słowa
            .Count(word => word.Contains("reklamacja", StringComparison.OrdinalIgnoreCase));        
    }
}