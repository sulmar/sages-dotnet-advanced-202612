namespace AgentHub.Agents;

public class RiskAgent(IAiClient client) : IAgent
{
    [AgentTool("generate_report", "Generuje raport dla podanego tematu")]
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        "Risk analysis started.".WriteLine(MessageType.Started);

        // await Task.Delay(TimeSpan.FromSeconds(2), token);

        var result = await client.SendAsync(prompt, token);
        
        "Risk report generated.".WriteLine(MessageType.Success);

        return result;
        
    }
}
