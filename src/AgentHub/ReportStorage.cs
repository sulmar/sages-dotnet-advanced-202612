using System;
using System.Collections.Generic;
using System.Text;

namespace AgentHub;

public class ReportStorage
{
    public void Save(string report)
    {
        using var mutex = new Mutex(false, "AgentHub.ReportStorage");

        "Waiting for mutex".WriteLine(MessageType.Info);

        mutex.WaitOne();

        try
        {

            $"Saving report {report}".WriteLine(MessageType.Started);

            Thread.Sleep(5000);

            File.AppendAllText("reports.txt", report + Environment.NewLine);

            $"Report saved {report}.".WriteLine(MessageType.Success);
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }
}
