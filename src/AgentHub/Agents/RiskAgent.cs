namespace AgentHub.Agents;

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


