# 03. Testowanie metod asynchronicznych

## Wymaganie biznesowe

`ReportAgent.GenerateAsync` wywołuje agenta analizującego i raportuje postęp w tle. Test ma sprawdzić wynik tej operacji, a nie tylko to, że metoda zwróciła `Task`.

## Stan początkowy

Metody asynchroniczne zwracają `Task`, więc wynik pojawia się dopiero po `await`. Test, który tego nie zrobi, sprawdza obiekt `Task`, a nie raport.

## Test async zwraca Task

Metoda testowa jest `async Task` i czeka na wynik:

```csharp
[Fact]
public async Task GenerateAsync_WhenCalled_ShouldReturnReportWithAnalysis()
{
    var task = sut.GenerateAsync(prompt, agent);
    // ... przesuwanie czasu

    var result = await task.WaitAsync(TimeSpan.FromSeconds(3), timeProvider);

    Assert.Contains("Przykładowa analiza AI", result);
}
```

Reguły:

- Użyj `async Task`, a nie `async void`. xUnit nie zauważy wyjątku rzuconego w `async void`, więc test przejdzie mimo błędu.
- Zawsze `await` wynik. Brak `await` przed `Assert` sprawdza niedokończony `Task`.
- Nie używaj `.Result` ani `.Wait()` w testach. Mogą zakleszczyć wątek, a błąd pokaże się jako `AggregateException`.

## Timeout w teście

Jeśli operacja nigdy się nie kończy, test nie powinien wisieć. `WaitAsync` z limitem czasu przerywa oczekiwanie:

```csharp
var result = await task.WaitAsync(TimeSpan.FromSeconds(3), timeProvider);
```

W `ReportSchedulerTests` ten sam mechanizm działa w `WaitForNextTickAsync`, które kończy się po 2 sekundach zamiast czekać bez końca. `timeProvider` sprawia, że nawet ten limit jest sterowany wirtualnym czasem.

## Sprawdzanie wielu operacji

Gdy kilka zadań musi się zakończyć, czekaj na wszystkie naraz:

```csharp
await Task.WhenAll(task1, task2);
```

Asercje wykonujemy dopiero po `await`, żeby mieć pewność, że wszystkie wyniki są gotowe.

## Diagram

![Test asynchroniczny z limitem czasu](Diagrams/03-async-tests.svg)

`WaitAsync` kończy oczekiwanie na jedno z dwóch: wynik zadania albo limit czasu.

## Podsumowanie

Test asynchroniczny to `async Task`, który czeka na wynik i nie blokuje wątku. Timeout chroni przed zawieszeniem, a wirtualny zegar pozwala go sprawdzić bez czekania.
