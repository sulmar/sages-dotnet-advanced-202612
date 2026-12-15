using System;
using System.Collections.Generic;
using System.Text;

namespace AgentHub;

public class ReportStorage
{
    public void Save(string report)
    {
        $"Saving report {report}".WriteLine(MessageType.Started);

        Thread.Sleep(5000);

        File.AppendAllText("reports.txt", report + Environment.NewLine);

        $"Report saved {report}.".WriteLine(MessageType.Success);
    }
}
