namespace AgentHub.Agents;

public class TechnicalAgent(IAiClient client) : IAgent
{
    [AgentTool("generate_report", "Generuje raport dla podanego tematu")]
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        "Technical analysis started.".WriteLine(MessageType.Started);
        // await Task.Delay(TimeSpan.FromSeconds(3), token);

        var result = await client.SendAsync(prompt, token);

        "Technical report generated.".WriteLine(MessageType.Success);

        return result;
    }
}


