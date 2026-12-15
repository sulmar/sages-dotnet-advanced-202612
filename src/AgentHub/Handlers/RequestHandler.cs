using AgentHub.Agents;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgentHub.Handlers;

public abstract class RequestHandler
{
    protected RequestHandler? Next { get; private set; }

    public RequestHandler SetNext(RequestHandler handler)
    {
        Next = handler;

        return handler;
    }

    public abstract Task<string> HandleAsync(string prompt, CancellationToken token = default);
}

public class ValidationHandler : RequestHandler
{
    public override Task<string> HandleAsync(string prompt, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();

        $"Validating {prompt}".WriteLine(MessageType.Started);

        if (string.IsNullOrWhiteSpace(prompt))
        {
            return Task.FromResult("Invalid prompt");
        }

        return Next!.HandleAsync(prompt, token);
    }
}


public class BudgetHandler(decimal balance) : RequestHandler
{
    public override Task<string> HandleAsync(string prompt, CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();

        $"Cehcking budget {balance}".WriteLine(MessageType.Started);

        if (balance < 10)
        {
            return Task.FromResult("Insufficent budget");
        }

        return Next!.HandleAsync(prompt, token);
    }
}

public class ReportHandler(IAgent agent) : RequestHandler
{
    public override Task<string> HandleAsync(string prompt, CancellationToken token = default)
    {
        return agent.GenerateAsync(prompt, token);
    }
}
