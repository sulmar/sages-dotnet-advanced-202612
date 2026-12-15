namespace AgentHub.Agents;

public class TechnicalAgent : IAgent
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        "Technical analysis started.".WriteLine(MessageType.Started);
        await Task.Delay(TimeSpan.FromSeconds(3), token);
        "Technical report generated.".WriteLine(MessageType.Success);

        return "Należy zapewnić integrację z systemem CRM.";
    }
}


