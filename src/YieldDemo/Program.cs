Console.WriteLine("Hello, Yield!");


foreach (var day in GetLazyDaysOfWeek().Take(4))
{
    Console.WriteLine(day);
}

await foreach (var day in GetLazyDaysOfWeekAsync())
{
    Console.WriteLine(day);
}


await foreach(var status in ProcessPaymentAsync())
{
    Console.WriteLine($"{DateTime.Now:HH:mm:ss} {status}");
}

IEnumerable<string> GetDaysOfWeek()
{
    return ["Pn", "Wt", "Sr", "Cz", "Pt", "Sb", "Nd"];
}


IEnumerable<string> GetLazyDaysOfWeek()
{
    yield return "Pn";
    yield return "Wt";
    yield return "Sr";
    yield return "Cz";
    yield return "Pt";
    yield return "Sb";
    yield return "Nd";
}


async IAsyncEnumerable<string> GetLazyDaysOfWeekAsync()
{    
    yield return "Pn";
    
    await Task.Delay(1000);
    yield return "Wt";

    await Task.Delay(10_000);
    yield return "Sr";

    await Task.Delay(5000);
    yield return "Cz";

    await Task.Delay(1000);
    yield return "Pt";

    await Task.Delay(1000);
    yield return "Sb";

    await Task.Delay(1000);
    yield return "Nd";
}

async IAsyncEnumerable<string> ProcessPaymentAsync()
{
    yield return "Payment initated";

    await Task.Delay(1000);
    yield return "Card validated";

    await Task.Delay(1500);
    yield return "Authorizing payment";

    await Task.Delay(2000);
    yield return "Payment authorized";

    await Task.Delay(1000);
    yield return "Payment captured";

    await Task.Delay(Random.Shared.Next(500, 1000));
    yield return "Payment completed";

}