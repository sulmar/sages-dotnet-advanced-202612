using System.Collections.Concurrent;

namespace AgentHub.Agents;

// Dekorator/Proxy
public class CacheAiClient(IAiClient inner) : IAiClient
{
    private readonly ConcurrentDictionary<string, string> _cache = new();
    public async Task<string> SendAsync(string prompt, CancellationToken token = default)
    {
        if (_cache.TryGetValue(prompt, out var cached))
        {
            $"{prompt} cache hit".WriteLine(MessageType.Diagnostic);

            return cached;
        }

        var result = await inner.SendAsync(prompt, token);

        return _cache.GetOrAdd(prompt, result);
    }
}
