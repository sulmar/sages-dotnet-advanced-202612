using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace AgentHub;

public record ReportJob(string Title, string Author)
{
    public bool IsDone { get; set; } 
    public DateTime CreatedAt { get; init; } = DateTime.Now;
}

public class ReportQueue
{
    private readonly ConcurrentQueue<ReportJob> _queue = new();

    public void Enqueue(ReportJob job)
    {
        _queue.Enqueue(job);
    }

    public bool TryDeque(out ReportJob job) => _queue.TryDequeue(out job);
}
