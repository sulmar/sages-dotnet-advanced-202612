namespace AgentHub.Agents;

public class RiskAgent(AiClient client) : IAgent
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        "Risk analysis started.".WriteLine(MessageType.Started);

        // await Task.Delay(TimeSpan.FromSeconds(2), token);

        var result = await client.SendAsync($"Risk: {prompt}", token);
        
        "Risk report generated.".WriteLine(MessageType.Success);

        return result;
        
    }
}
