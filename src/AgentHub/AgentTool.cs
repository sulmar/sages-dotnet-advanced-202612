using AgentHub.Agents;
using System.Reflection;

namespace AgentHub;

public record AgentTool(string Name, string Desciption, IAgent Agent, MethodInfo Method);
