using System.Diagnostics;
using System.Reflection;
using AgentHub;
using AgentHub.Agents;
using AgentHub.Handlers;
using Microsoft.Extensions.DependencyInjection;

// dotnet add package Microsoft.Extensions.DependencyInjection
var services = new ServiceCollection();

// dotnet add package Microsoft.Extensions.Http
services.AddHttpClient<IAiClient, AiClient>(client =>
{
    client.BaseAddress = new Uri("https://ai.example.com");
}).ConfigurePrimaryHttpMessageHandler<SimulatedHttpMessageHandler>();

services.AddTransient<SimulatedHttpMessageHandler>();

// Scrutor
// services.AddSingleton<IAiClient>(sp => new CacheAiClient(sp.GetRequiredService<AiClient>()));
services.Decorate<IAiClient, CacheAiClient>();

services.AddScoped<AgentSession>();

using var provider = services.BuildServiceProvider();


IAiClient client = provider.GetRequiredService<IAiClient>();


// Cykl życia usług

using( var scope1 = provider.CreateScope())
using (var scope2 = provider.CreateScope())
{
    var session1 = scope1.ServiceProvider.GetRequiredService<AgentSession>();
    var session2 = scope2.ServiceProvider.GetRequiredService<AgentSession>();

    $"Session1 {session1.Id}".WriteLine(MessageType.Diagnostic);
    $"Session2 {session2.Id}".WriteLine(MessageType.Diagnostic);

    
    // if (session1.Equals(session2)) // uwaga: zla praktyka - ktos moze przeciazyc metode Equals
    if (Object.ReferenceEquals(session1, session2))
    {
        "Same instance".WriteLine(MessageType.Diagnostic);
    }
}




// Ręczne tworzenie agentów
//IAgent[] agents =
//[
//    new FinalcialAgent(client),
//    new RiskAgent(client),
//    new TechnicalAgent(client)
//];


var agents = AgentDiscovery
        .Discover<IAgent>(typeof(Program).Assembly) // // Automatyczne wyszukiwanie agentów
        .Select(type => (IAgent)Activator.CreateInstance(type, client)!).ToArray(); // Dynamiczne tworzenie instancji

var tools = agents.SelectMany(AgentToolDiscovery.Discover).ToList(); // Wyszukiwanie metod


var tool = tools.First();


var result = await AgentToolInvoker.InvokeAsync(tool, "Hello World!");


IAgent team = new CompositeAgent(agents);



ReportJob job1 = new ReportJob(Title: "a", Author: "b");
ReportJob job2 = new ReportJob(Title: "a", Author: "b");

if (job1 == job2)
{
    Console.WriteLine("Takie same");
}

Console.WriteLine(job1);


var memory = new Lazy<MemoryCache>(() => new MemoryCache());

// ...

Console.WriteLine("Started");


var profile = memory.Value.Search("Preferencje klienta");


//ConsoleExtensions.Legend();

var budget = new Budget(100m);

var results = await Task.WhenAll(
    Task.Run(() => budget.TryReserve(40m)), // FinancialAgent
    Task.Run(() => budget.TryReserve(40m)), // RiskAgent
    Task.Run(() => budget.TryReserve(40m))  // TechnicalAgent
);

$"Budget balance {budget.Balance} after {results.Count(r => r == true)} accepted reservations: ".WriteLine(MessageType.Diagnostic);




var stopwatch = Stopwatch.StartNew();

var reportSender = new ReportSender();
var reportAgent = new ReportAgent();
var storage = new ReportStorage();

var prompt = "Czy warto wdrożyć sztuczną inteligencję w dziale obsługi klienta?";


"Application started.".WriteLine(MessageType.Info);

$"Prompt: {prompt}".WriteLine(MessageType.Info);


// Action<string> delivery = (string report) => "Delivering by Email".WriteLine(MessageType.Info);
var delivery = (string report) => "Delivering by Email".WriteLine(MessageType.Info);

delivery += ReportSender.DeliverySMS;
delivery += ReportSender.DeliveryTeams;
delivery += Console.WriteLine;

// delivery -= ReportSender.DeliveryTeams;

delivery.GetInvocationList().ToList().ForEach(del => del.ToString().WriteLine(MessageType.Diagnostic));

Func<string, string> subtract = report =>
{
    if (report.Length <= 30) return report;
    return report.Substring(0, 30) + "...";
};


Func<string, string> normalize = report => report.ToLowerInvariant().Trim();

// Kompozycja funkcji - łączenie funkcji w potok przetwarzania danych za pomocą wyrażenia lambda
// Func<string, string> pipeline = report => subtract(normalize(ReportSender.FormatAsMarkdown(report)));

// Kompozycja funkcji - łączenie funkcji w potok przetwarzania danych za pomocą metody rozszerzającej Then zdefiniowanej w klasie FuncExtensions
Func<string, string> pipeline =
    //subtract
    normalize
    .Then(ReportSender.FormatAsMarkdown);

// Predicate<string> = Func<string, bool> - to typ opisujący sygnaturę metody zwracającej wartość logiczną

Predicate<string> isValid = text =>
    !string.IsNullOrWhiteSpace(text)
    && text.Length <= 500
    && text.Contains("Rekomendujemy", StringComparison.OrdinalIgnoreCase);


reportSender.ReportSent += (object sender, ReportSentEventArgs e) => $"Report sent event: {e.Report} at {e.CompletedAt} (Duration: {e.Duration})".WriteLine(MessageType.Diagnostic);
// reportSender.ReportSent?.Invoke("fake report"); // to nie powinno być możliwe

// Thread thread1 = new Thread(() => reportSender.Send(report, delivery, pipeline, TimeSpan.FromSeconds(4)));

// Task sendTask = new Task(() => reportSender.Send(report, delivery, pipeline, TimeSpan.FromSeconds(4))); // Tworzy zadanie, ale go nie uruchamia

CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(30));

var progress = new Progress<int>(percent => $"Generating report... ({percent}%)".WriteLine(MessageType.Diagnostic));

IAgent businessTeam = new CompositeAgent(new FinalcialAgent(client), new RiskAgent(client));
IAgent expertTeam = new CompositeAgent(new TechnicalAgent(client));

var documents = Enumerable.Range(1, 1_000).Select(i => $"Zgłoszenie {i}. Reklamacja produktu. Opóźnienie dostawy.").ToArray();

IAgent customerFeedbackAgent = new CustomerFeedbackAgent(documents);

IAgent agent = new CompositeAgent(businessTeam, expertTeam);

Console.CancelKeyPress += (sender, e) =>
{
    e.Cancel = true; // Zapobiega zamknięciu aplikacji po naciśnięciu Ctrl+C
    cts.Cancel();
};

var scheduler = new ReportScheduler(agent, TimeSpan.FromSeconds(5));
await scheduler.RunAsync(prompt, cts.Token);

// Kompozycja łańcucha odpowiedzialności
var handler = new ValidationHandler();

handler
    .SetNext(new BudgetHandler(100))
    .SetNext(new ReportHandler(agent));

Task<string> reportTask = handler.HandleAsync(prompt, cts.Token);



try
{
    string report = await reportTask;

    storage.Save(report);


    if (isValid(report))
    {
        // thread1.Start(); 
        // sendTask.Start(); // Uruchamia zadanie w tle, które wykonuje metodę Send

        // Utworzenie i uruchomienie zadania w tle, które wykonuje metodę Send z użyciem fabryki zadań (Task.Factory.StartNew) z opcją TaskCreationOptions.LongRunning, co sugeruje, że zadanie może być długotrwałe i może wymagać dedykowanego wątku.
        // Task sendTask = Task.Factory.StartNew(() => reportSender.Send(report, delivery, pipeline, TimeSpan.FromSeconds(4)), TaskCreationOptions.LongRunning);

        // Utworzenie i uruchomienie zadania w tle, które wykonuje metodę Send z użyciem Task.Run, co jest wygodnym sposobem na uruchamianie krótkotrwałych zadań w tle.

        await reportSender.SendAsync(report, delivery, pipeline, TimeSpan.FromSeconds(4)); // Tworzy i uruchamia zadanie w tle, które wykonuje metodę Send

        "Doing other work...".WriteLine(MessageType.Progress);

        await Task.Delay(TimeSpan.FromSeconds(3));

        /// await sendTask; // Czeka na zakończenie zadania w tle, które wykonuje metodę Send
    }
    else
    {
        "Report is invalid. Sending cancelled.".WriteLine(MessageType.Error);
    }
}
catch (OperationCanceledException)
{
    "Operation was cancelled.".WriteLine(MessageType.Cancelled);
}

finally
{
    cts.Dispose();
}




stopwatch.Stop();

$"Elapsed: {stopwatch.Elapsed.TotalSeconds:0.00}s"
    .WriteLine(MessageType.Diagnostic);