namespace AgentHub;

public static class AgentToolInvoker
{
    public static async Task<string> InvokeAsync(AgentTool tool, string input, CancellationToken cancellationToken = default)
    {
        var task = (Task<string>) tool.Method.Invoke(tool.Method, [input, cancellationToken]);

        return await task;
    }
}
