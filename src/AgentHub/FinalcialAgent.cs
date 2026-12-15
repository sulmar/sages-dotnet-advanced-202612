using AgentHub.Agents;

namespace AgentHub;

public class FinalcialAgent : IAgent
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        "Financial report started.".WriteLine(MessageType.Started);
        await Task.Delay(TimeSpan.FromSeconds(4), token);
        "Financial report generated.".WriteLine(MessageType.Success);

        return "Szacunkowy koszt wdriżenia asystenta AI w dziale obsługi klienta to 150 000 PLN.";
    }
}


