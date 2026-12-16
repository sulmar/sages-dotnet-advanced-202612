using AgentHub.Agents;
using System.Reflection;

namespace AgentHub;

public static class AgentToolDiscovery
{
    public static IEnumerable<AgentTool> Discover(IAgent agent)
    {
        var methods = agent.GetType()
            .GetMethods(BindingFlags.Public | BindingFlags.Instance);

        foreach (var method in methods)
        {
            var attribute = method.GetCustomAttribute<AgentToolAttribute>();
            if (attribute is null)
                continue;

            $"{attribute.Name} {attribute.Description} {agent.GetType().Name} {method.Name}".WriteLine(MessageType.Diagnostic);

            yield return new AgentTool(attribute.Name, attribute.Description, agent, method);
        }
    }
}
