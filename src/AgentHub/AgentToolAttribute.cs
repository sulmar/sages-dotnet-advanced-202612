using System;
using System.Collections.Generic;
using System.Text;

namespace AgentHub;

public sealed class AgentToolAttribute : Attribute
{
    public string Name { get; }
    public string Description { get; }

    public AgentToolAttribute(string name, string description)
    {
        Name = name;
        Description = description;
    }
}
