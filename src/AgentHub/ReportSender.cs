using System.Diagnostics;

namespace AgentHub;


public class ReportSentEventArgs : EventArgs
{
    public string Report { get; }
    public DateTime CompletedAt { get; } = DateTime.Now;
    public TimeSpan Duration { get;  }
    public ReportSentEventArgs(string report, DateTime completedAt, TimeSpan duration)
    {
        Report = report;
        CompletedAt = completedAt;
        Duration = duration;
    }
}


public class ReportSender
{
    public static void DeliverySMS(string report) => "Delivering by SMS".WriteLine(MessageType.Info);

    public static string FormatAsText(string report) => report;

    public static string FormatAsHtml(string report) => $"<html><body><h1>Report</h1><p>{report}</p></body></html>";

    public static string FormatAsMarkdown(string report) => $"**Report:** {report}";

    public static void DeliveryTeams(string report) => "Delivering by Teams".WriteLine(MessageType.Info);

    private EventHandler<ReportSentEventArgs>? _reportSent;
    public event EventHandler<ReportSentEventArgs>? ReportSent
    {
        add => _reportSent += value;
        remove => _reportSent -= value;
    }

    public void Send(string report, Action<string> deliveryMethod, Func<string, string> format, TimeSpan duration)
    {
        var stopwatch = Stopwatch.StartNew();

        "Sending report...".WriteLine(MessageType.Started);

        Thread.Sleep(duration);

        //  deliveryMethod.Invoke(report);

        // if (deliveryMethod!=null)
        //     deliveryMethod(report); // wersja skrócona wywołania delegata

        var formattedReport = format(report);

        deliveryMethod?.Invoke(formattedReport); // wersja skrócona wywołania delegata

        $"Report sent: {formattedReport}".WriteLine(MessageType.Success);

        stopwatch.Stop();

        _reportSent?.Invoke(this, new ReportSentEventArgs(formattedReport, DateTime.Now, stopwatch.Elapsed));
    }

    public async Task SendAsync(string report, Action<string> deliveryMethod, Func<string, string> format, TimeSpan duration)
    {
        var stopwatch = Stopwatch.StartNew();

        "Sending report...".WriteLine(MessageType.Started);

        await Task.Delay(duration);

        //  deliveryMethod.Invoke(report);

        // if (deliveryMethod!=null)
        //     deliveryMethod(report); // wersja skrócona wywołania delegata

        var formattedReport = format(report);

        deliveryMethod?.Invoke(formattedReport); // wersja skrócona wywołania delegata

        $"Report sent: {formattedReport}".WriteLine(MessageType.Success);

        stopwatch.Stop();

        _reportSent?.Invoke(this, new ReportSentEventArgs(formattedReport, DateTime.Now, stopwatch.Elapsed));
    }
}
