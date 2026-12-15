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
