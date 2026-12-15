namespace AgentHub.Agents;

public class TechnicalAgent(AiClient client) : IAgent
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        "Technical analysis started.".WriteLine(MessageType.Started);
        // await Task.Delay(TimeSpan.FromSeconds(3), token);

        var result = await client.SendAsync($"Technical: {prompt}", token);

        "Technical report generated.".WriteLine(MessageType.Success);

        return result;
    }
}


