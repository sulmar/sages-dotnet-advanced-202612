namespace AgentHub.Agents;

public interface IAiClient
{
    Task<string> SendAsync(string prompt, CancellationToken token = default);
}
