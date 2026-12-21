using AgentHub.Agents;

namespace AgentHub;

public class ReportScheduler(IAgent agent, TimeSpan interval, TimeProvider timeProvider)
{
    public ReportScheduler(IAgent agent, TimeSpan interval) : this(agent, interval, TimeProvider.System)
    {
        
    }

    private readonly PeriodicTimer timer = new PeriodicTimer(interval, timeProvider); // .NET 6
    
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

                // var report = "a";

                $"Tick #{tick}: report lenght: {report.Length}".WriteLine(MessageType.Success);

            }
        }
        catch(OperationCanceledException)
        {
            "Scheduler stopped".WriteLine(MessageType.Cancelled);
        }
    }
}
