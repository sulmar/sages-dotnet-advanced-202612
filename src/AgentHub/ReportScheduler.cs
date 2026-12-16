using AgentHub.Agents;

namespace AgentHub;

public class ReportScheduler(IAgent agent, TimeSpan interval)
{
    private readonly PeriodicTimer timer = new PeriodicTimer(interval); // .NET 6
    
    public async Task RunAsync(string prompt, CancellationToken token)
    {
        int tick = 0;

        try
        {

            while (await timer.WaitForNextTickAsync(token))
            {
                tick++;
                $"Tick #{tick}".WriteLine(MessageType.Progress);

                var report = await agent.GenerateAsync(prompt, token);

                $"Tick #{tick}: report lenght: {report.Length}".WriteLine(MessageType.Success);

            }
        }
        catch(OperationCanceledException)
        {
            "Scheduler stopped".WriteLine(MessageType.Cancelled);
        }
    }
}
