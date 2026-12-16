namespace AgentHub.Agents;

public class AiClient(HttpClient httpClient) : IAiClient
{
    private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(2, 2);

    public async Task<string> SendAsync(string prompt, CancellationToken token = default)
    {
        try
        {

            $"HTTP Request {prompt}".WriteLine(MessageType.Started);

            $"Waiting: {prompt}".WriteLine(MessageType.Info);

            await _semaphore.WaitAsync();

            using var content = new StringContent(prompt);
            using var response = await httpClient.PostAsync("/generate", content, token);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadAsStringAsync(token);
        }
        finally
        {
            _semaphore.Release();
        }
    }
}
