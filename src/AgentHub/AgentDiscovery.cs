using AgentHub.Agents;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace AgentHub;

public static class AgentDiscovery
{
    public static List<Type> Discover<T>(Assembly assembly) => 
        assembly.GetTypes()
        .Where(type => 
            typeof(T).IsAssignableFrom(type)
                && type.IsClass
                && !type.IsAbstract
                && !type.ContainsGenericParameters
                && type.GetConstructor([typeof(IAiClient)]) is not null)
        .ToList();
    
}
