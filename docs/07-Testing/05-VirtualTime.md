# 05. Czas w testach

## Wymaganie biznesowe

`ReportAgent` przygotowuje raport w kilku krokach, co 3 sekundy. `ReportScheduler` generuje raport co zadany interwał (np. 10 sekund). Testy nie mogą trwać tyle co prawdziwy proces, bo zestaw testów rośnie i staje się bezużyteczny.

## Stan początkowy

Zwykły `Task.Delay(TimeSpan.FromSeconds(3))` i `Thread.Sleep` wymuszają rzeczywiste czekanie. Test trwa tyle, ile sam proces, a wyniki zależą od obciążenia maszyny.

## Abstrakcja czasu

Klasy przyjmują `TimeProvider` zamiast odwoływać się do czasu systemowego:

```csharp
public class ReportAgent(TimeProvider timeProvider)
{
    public ReportAgent() : this(TimeProvider.System) { }

    // ...
    await Task.Delay(TimeSpan.FromSeconds(3), timeProvider, token);
    progress?.Report(percent);
}
```

W produkcji używany jest `TimeProvider.System`, a w teście `FakeTimeProvider`.

## Przesuwanie czasu

```csharp
var timeProvider = new FakeTimeProvider();
var sut = new ReportAgent(timeProvider);

var task = sut.GenerateAsync(prompt, agent, progress: progress);

for (int percent = 0; percent <= 100; percent += 20)
{
    timeProvider.Advance(TimeSpan.FromSeconds(3));
}

Assert.Equal([0, 20, 40, 60, 80, 100], progress.Values);
```

`Advance` przesuwa wirtualny zegar bez czekania. Każde wywołanie uruchamia opóźnienia, które wypadły w tym przedziale.

## Harmonogram

`ReportScheduler` tworzy `PeriodicTimer(interval, timeProvider)`, więc wirtualny zegar steruje także cyklicznością:

```csharp
var timeProvider = new FakeTimeProvider();
var sut = new ReportScheduler(agent, interval, timeProvider);

var task = sut.RunAsync("AI", cts.Token);

timeProvider.Advance(interval);
await agent.WaitForNextTickAsync();

Assert.Equal(1, agent.CallCount);
```

Test czeka tylko na sygnał od podwójnika, a nie na prawdziwy interwał.

## Co jeszcze zależy od czasu

`FakeTimeProvider` wpływa też na `CancellationTokenSource(timeout, timeProvider)` i `Task.WaitAsync(timeout, timeProvider)`. Asercja `task.WaitAsync(TimeSpan.FromSeconds(3), timeProvider)` w `ReportAgentTests` używa tego samego zegara, więc timeout także nie czeka rzeczywiście.

## Diagram

![Czas rzeczywisty kontra wirtualny](Diagrams/05-virtual-time.svg)

Górny wiersz pokazuje czekanie na zegarze systemowym. Dolny wiersz pokazuje te same przesunięcia czasu wykonane przez `FakeTimeProvider.Advance`.

## Podsumowanie

Zamiast czekać, przesuwamy wirtualny zegar. Wymaga to, żeby kod przyjmował `TimeProvider` przez konstruktor. Test staje się szybki i deterministyczny.
