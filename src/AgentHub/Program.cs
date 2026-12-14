using System.Diagnostics;
using AgentHub;

//ConsoleExtensions.Legend();

var stopwatch = Stopwatch.StartNew();

var reportSender = new ReportSender();

var prompt = "Czy warto wdrożyć sztuczną inteligencję w dziale obsługi klienta?";

var report = "Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.";

"Application started.".WriteLine(MessageType.Info);

$"Prompt: {prompt}".WriteLine(MessageType.Info);

reportSender.Send(report, ReportSender.DeliveryTeams, ReportSender.FormatAsMarkdown);

"Doing other work...".WriteLine(MessageType.Progress);

Thread.Sleep(3000);

stopwatch.Stop();

$"Elapsed: {stopwatch.Elapsed.TotalSeconds:0.00}s"
    .WriteLine(MessageType.Diagnostic);