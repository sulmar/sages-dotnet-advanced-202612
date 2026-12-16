namespace AgentHub.Agents;

public class FinalcialAgent(IAiClient client) : IAgent
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        "Financial report started.".WriteLine(MessageType.Started);
        // await Task.Delay(TimeSpan.FromSeconds(4), token);

        var result = await client.SendAsync(prompt, token);

        "Financial report generated.".WriteLine(MessageType.Success);

        return result;
    }
}
