using System.Collections.Concurrent;
using System.Diagnostics;

namespace AgentHub.Agents;


public class StatisticsAgent : IAgent
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        var options = new ParallelOptions
        {
            CancellationToken = token,
            MaxDegreeOfParallelism = 2 // Environment.ProcessorCount
        };


        await Task.Run(() => Parallel.Invoke(options, PrepareCustomerStatistics, PrepareSalesStatistics, PrepareCostStatistics));

        "Statistics prepared.".WriteLine(MessageType.Success);

        return "Przygotowano statystyki.";
    }

    void PrepareCustomerStatistics()
    {
        "Preparing customer statistics...".WriteLine(MessageType.Started);

        Thread.SpinWait(50_000_000);

        "Preparing customer statistics completed.".WriteLine(MessageType.Success);

    }

    void PrepareSalesStatistics()
    {
        "Preparing sales statistics...".WriteLine(MessageType.Started);

        Thread.SpinWait(50_000_000);

        "Preparing sales statistics completed.".WriteLine(MessageType.Success);
    }

    void PrepareCostStatistics()
    {
        "Preparing cost statistics...".WriteLine(MessageType.Started);

        Thread.SpinWait(50_000_000);

        "Preparing cost statistics completed.".WriteLine(MessageType.Success);
    }
}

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

        int total = documents
            .AsParallel()
            .WithDegreeOfParallelism(2)
            .WithCancellation(token)
            .Select(Analize)                        
            .Sum();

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
}