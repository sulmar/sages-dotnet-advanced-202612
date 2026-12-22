# 02. Podwójniki zależności

## Wymaganie biznesowe

`ReportAgent` wywołuje agenta analizującego (`IAgent`), który w produkcji rozmawia z prawdziwym API AI. W teście chcemy kontrolować, co zwróci ta zależność, także wtedy, gdy API zawiedzie.

## Stan początkowy

Test z prawdziwym `IAgent` byłby wolny, kosztowny i niedeterministyczny. Wynik zależałby od sieci i odpowiedzi modelu.

## Podwójnik sukcesu

`FakeAgent` zawsze zwraca przewidywalny tekst:

```csharp
public class FakeAgent : IAgent
{
    public Task<string> GenerateAsync(string prompt, CancellationToken token)
        => Task.FromResult("Przykładowa analiza AI");
}
```

## Podwójnik błędu

`FailingFakeAgent` symuluje awarię usługi:

```csharp
public class FailingFakeAgent : IAgent
{
    public Task<string> GenerateAsync(string prompt, CancellationToken token)
        => Task.FromException<string>(new HttpRequestException("AI service unavailable"));
}
```

Dzięki temu test sprawdza, że `ReportAgent` przepuszcza wyjątek, zamiast go zamieniać w pusty raport.

## Podwójnik, który rejestruje wywołania

`FakeProgress<T>` zapisuje wszystkie wartości, które dostał:

```csharp
public class FakeProgress<T> : IProgress<T>
{
    public List<T> Values { get; } = [];
    public void Report(T value) => Values.Add(value);
}

Assert.Equal([0, 20, 40, 60, 80, 100], progress.Values);
```

Asercja sprawdza całą sekwencję raportowanego postępu, a nie tylko to, że coś zostało wywołane.

Test `ReportSchedulerTests` używa podobnego podwójnika, `FakeAgent` z licznikiem `CallCount`. Ten sam wzorzec robią biblioteki Moq, NSubstitute i FakeItEasy, ale ręczny podwójnik jest prostszy do zrozumienia.

## Diagram

![Podwójniki zależności](Diagrams/02-test-doubles.svg)

`ReportAgent` widzi tylko interfejs `IAgent`. W teście podłączamy `FakeAgent` albo `FailingFakeAgent`, a produkcyjny agent nie jest w ogóle potrzebny.

## Podsumowanie

Podwójnik to prosta implementacja interfejsu, która zwraca ustalony wynik lub rejestruje wywołania. Pozwala przetestować zachowanie jednej klasy bez zależności od świata zewnętrznego.
