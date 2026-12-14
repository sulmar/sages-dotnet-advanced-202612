namespace AgentHub;

public class ReportSender
{
    public delegate string Format(string report);

    public static void DeliverySMS(string report)
    {
        "Delivering by SMS".WriteLine(MessageType.Info);
    }

    public static string FormatAsText(string report)
    {
        return report;
    }

    public static string FormatAsHtml(string report)
    {
        return $"<html><body><h1>Report</h1><p>{report}</p></body></html>";
    }

    public static string FormatAsMarkdown(string report)
    {
        return $"**Report:** {report}";
    }

    public static void DeliveryEmail(string report)
    {
        "Delivering by Email".WriteLine(MessageType.Info);
    }

    public static void DeliveryTeams(string report)
    {
        "Delivering by Teams".WriteLine(MessageType.Info);
    }

    public void Send(string report, Action<string> deliveryMethod, Format format)
    {
        "Sending report...".WriteLine(MessageType.Started);

        Thread.Sleep(TimeSpan.FromSeconds(4));

        //  deliveryMethod.Invoke(report);

       // if (deliveryMethod!=null)
       //     deliveryMethod(report); // wersja skrócona wywołania delegata

        var formattedReport = format(report);

        deliveryMethod?.Invoke(formattedReport); // wersja skrócona wywołania delegata

        $"Report sent: {formattedReport}".WriteLine(MessageType.Success);
    }
}
