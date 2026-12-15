namespace AgentHub.Agents;

// CompositeAgent - implementacja wzorca projektowego Composite
//
// Primary constructor
public class CompositeAgent(params IAgent[] agents) : IAgent 
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        string[] results = await Task.WhenAll(agents.Select(a => a.GenerateAsync(prompt, token)));

        var analysis = string.Join('\n', results);

        return analysis;
    }
}


