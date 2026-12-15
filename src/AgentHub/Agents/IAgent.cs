namespace AgentHub.Agents;

public interface IAgent
{
    Task<string> GenerateAsync(string prompt, CancellationToken token);
}


