namespace AgentHub;

public class ReportSender
{
    // Delegat - to typ opisujacy sygnaturę metody
    public delegate void DeliveryHandler(string report);


    public static void DeliverySMS(string report)
    {
        "Delivering by SMS".WriteLine(MessageType.Info);
    }

    public static void DeliveryEmail(string report)
    {
        "Delivering by Email".WriteLine(MessageType.Info);
    }

    public static void DeliveryTeams(string report)
    {
        "Delivering by Teams".WriteLine(MessageType.Info);
    }

    public void Send(string report, DeliveryHandler deliveryMethod)
    {
        "Sending report...".WriteLine(MessageType.Started);

        Thread.Sleep(TimeSpan.FromSeconds(4));

        //  deliveryMethod.Invoke(report);

       // if (deliveryMethod!=null)
       //     deliveryMethod(report); // wersja skrócona wywołania delegata

        deliveryMethod?.Invoke(report); // wersja skrócona wywołania delegata

        $"Report sent: {report}".WriteLine(MessageType.Success);
    }
}
