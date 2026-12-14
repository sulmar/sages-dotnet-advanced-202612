namespace AgentHub;

public class ReportSender
{
    public void Send(string report)
    {
        "Sending report...".WriteLine(MessageType.Started);

        Thread.Sleep(TimeSpan.FromSeconds(4));

        $"Report sent: {report}".WriteLine(MessageType.Success);
    }
}
