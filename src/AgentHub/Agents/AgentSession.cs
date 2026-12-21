using System;
using System.Collections.Generic;
using System.Text;

namespace AgentHub.Agents;

public class AgentSession
{
    public Guid Id { get; } = Guid.NewGuid();
}
