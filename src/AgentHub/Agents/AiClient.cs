namespace AgentHub.Agents;

public class AiClient(HttpClient httpClient)
{
    public async Task<string> SendAsync(string prompt, CancellationToken token = default)
    {
        $"HTTP Request {prompt}".WriteLine(MessageType.Started);

        using var content = new StringContent(prompt);
        using var response = await httpClient.PostAsync("/generate", content, token);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync(token);
    }
}
