# 04. Testowanie wyjątków i anulowania

## Wymaganie biznesowe

Gdy usługa AI jest niedostępna, `ReportAgent` ma przekazać błąd dalej, a nie zwrócić pusty raport. Gdy użytkownik anuluje generowanie, ma zostać zgłoszone anulowanie, a nie błąd aplikacji.

## Stan początkowy

Bez testów wyjątku nie wiadomo, czy metoda go przepuszcza, połyka, czy zamienia na inny. Test, który tylko sprawdza brak wyjątku, nie wykryje ostatniego przypadku.

## Podwójnik rzucający wyjątek

`FailingFakeAgent` zwraca zadanie zakończone błędem:

```csharp
public class FailingFakeAgent : IAgent
{
    public Task<string> GenerateAsync(string prompt, CancellationToken token)
        => Task.FromException<string>(new HttpRequestException("AI service unavailable"));
}
```

`Task.FromException` jest wygodne, bo błąd pojawia się przy `await`, tak jak w prawdziwym API.

## Asercja na wyjątek asynchroniczny

```csharp
[Fact]
public async Task GenerateAsync_WhenAgentFails_ShouldThrowException()
{
    var sut = new ReportAgent();
    var task = sut.GenerateAsync("a", new FailingFakeAgent());

    await Assert.ThrowsAnyAsync<HttpRequestException>(() => task);
}
```

- `Assert.ThrowsAnyAsync<T>` akceptuje wyjątek typu `T` lub jego potomka.
- `Assert.ThrowsAsync<T>` wymaga dokładnie typu `T`. Użyj go, gdy zależy ci na konkretnym typie.
- Asercja przyjmuje lambdę `() => task`, żeby wyjątek został złapany przy `await` wewnątrz `Assert`.

## Anulowanie

Anulowanie zgłasza `OperationCanceledException` (lub jego potomka `TaskCanceledException`):

```csharp
[Fact]
public async Task GenerateAsync_WhenCancelled_ShouldThrowOperationCancelledException()
{
    using var cts = new CancellationTokenSource();
    var task = sut.GenerateAsync("a", agent, cts.Token);

    // ... przesuwanie czasu i cts.Cancel()

    await Assert.ThrowsAnyAsync<OperationCanceledException>(() => task);

    Assert.True(task.IsCanceled);
}
```

`task.IsCanceled` sprawdza, że zadanie zakończyło się anulowaniem, a nie błędem. To ważne, bo wywołujący kod inaczej obsługuje oba przypadki.

## Co testować w praktyce

- Wyjątek zależności jest przepuszczany, a nie połykany.
- Anulowanie kończy się `OperationCanceledException`, a nie zwykłym wyjątkiem.
- Wyjątek ma właściwy typ, który wywołujący może obsłużyć.

## Diagram

![Wyjątki i anulowanie w testach](Diagrams/04-exceptions.svg)

Błąd agenta daje zadanie w stanie `Faulted`, a anulowanie daje stan `Canceled`. Asercje sprawdzają każdy przypadek osobno.

## Podsumowanie

Test wyjątku sprawdza typ błędu i to, że metoda go nie zgubiła. Dla asynchronicznych wyjątków używamy `Assert.ThrowsAnyAsync` i `await`, a anulowanie odróżniamy od błędu przez `IsCanceled`.
