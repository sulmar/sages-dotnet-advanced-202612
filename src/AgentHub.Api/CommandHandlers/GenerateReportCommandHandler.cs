using AgentHub.Agents;
using AgentHub.Api.Commands;

namespace AgentHub.Api.CommandHandlers;

public class Report
{
    public Guid Id { get; set; }
    public string Prompt { get; set; }
    public string Content { get; set; }
}

public sealed class ReportDbContext
{
    public DbSet<Report> Reports { get; set; }
}

public sealed class DbSet<T>
{
    public void Add<T>(T set)   {   }
}

public class GenerateReportCommandHandler(IAgent agent, ReportDbContext context)
{
    public async Task<Guid> HandleAsync(GenerateReportCommand command, CancellationToken token)
    {
        var content = await agent.GenerateAsync(command.Prompt, token);

        var report = new Report { Id = Guid.NewGuid(), Prompt = command.Prompt, Content = content };

        context.Reports.Add(report);

        return report.Id;
    }
}
