using System;
using System.Collections.Generic;
using System.Text;

namespace AgentHub;

public class MemoryCache
{
    public MemoryCache()
    {
        "Inicializacja MemoryCache".WriteLine(MessageType.Diagnostic);
    }

    public string Search(string text)
    {
        return "Lorem ipsum";
    }
}
