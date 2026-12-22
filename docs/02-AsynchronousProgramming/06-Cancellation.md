# Lekcja 06 – Anulowanie

**Projekt:** `src/AgentHub`
**Cel:** przekazać `CancellationToken` w dół łańcucha, anulować `CancellationTokenSource` i obsłużyć `OperationCanceledException`.

## 1. Cel lekcji

Zobaczysz, że anulowanie w .NET jest kooperatywne: wysyłasz sygnał, a kod sam musi go sprawdzić. Dowiesz się, dlaczego token trzeba przekazać do każdej długiej operacji.

## 2. Wymaganie biznesowe

Generowanie odpowiedzi może trwać długo. Użytkownik może je przerwać (Ctrl+C), a po wybraniu pierwszej udanej odpowiedzi (lekcja 05) pozostali agenci mają przestać pracować, bo ich wyniki nie są już potrzebne.

- Pierwsza odpowiedź (Claude): 2 s.
- Anulowanie pozostałych po 2 s. GPT i Gemini zatrzymują się przy najbliższym punkcie kontrolnym, czyli po 3 s.
- Wysyłka: 4 s, startuje po 2 s, bo używa już wybranej odpowiedzi.

## 3. Zastanów się

**Pytanie:** czy `Task` można przerwać z zewnątrz, tak jak wątek?

**Odpowiedź:** nie w sposób, na którym można polegać. `Thread.Abort` nie jest obsługiwane w .NET Core i nowszych. Trzeba wysłać sygnał przez `CancellationToken`, a kod musi na niego zareagować.

## 4. Stan początkowy

Stan po lekcji 05: `FastestResponseAgent` wybiera pierwszą udaną odpowiedź, ale przegrane zadania działają, aż same się skończą.

W repozytorium anulowanie jest już częściowo przygotowane:

- `ReportAgent.GenerateAsync` i `CompositeAgent.GenerateAsync` przyjmują `CancellationToken` i przekazują go dalej.
- `AiClient.SendAsync` przekazuje token do `WaitAsync` i `PostAsync`.
- `Program.cs` tworzy `CancellationTokenSource` z limitem 30 s, anuluje go w `Console.CancelKeyPress` i łapie `OperationCanceledException`.

Brakuje przekazania tokenu do każdej długiej operacji oraz anulowania przegranych agentów.

## 5. Diagram oczekiwanego zachowania

![Cancellation](Diagrams/06a-cancellation.svg)

Diagram 06a pokazuje, że po pierwszej udanej odpowiedzi (2 s) GPT i Gemini dostają sygnał anulowania. Wysyłka rusza po 2 s, a przegrane zadania kończą się przy najbliższym punkcie kontrolnym (3 s).

## 6. Zmiany w kodzie

### Szkic: agent z punktami kontrolnymi

Agent sprawdza token przed każdym krokiem i przekazuje go do `Task.Delay`:

```csharp
public async Task<string> GenerateAsync(string prompt, CancellationToken token)
{
    for (var step = 1; step <= 3; step++)
    {
        token.ThrowIfCancellationRequested();

        await Task.Delay(TimeSpan.FromSeconds(1), token);
    }

    return "Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.";
}
```

`ThrowIfCancellationRequested` rzuca `OperationCanceledException`. Token przekazany do `Task.Delay` przerywa oczekiwanie od razu.

### Anulowanie z zewnątrz

Źródło tokenu decyduje, kiedy anulować:

```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2)); // limit czasu

// albo ręcznie, np. po Ctrl+C:
cts.Cancel();

try
{
    var report = await agent.GenerateAsync(prompt, cts.Token);
}
catch (OperationCanceledException)
{
    "Operation was cancelled.".WriteLine(MessageType.Cancelled);
}
```

`TaskCanceledException` dziedziczy po `OperationCanceledException`, więc łapiemy typ bazowy. Ten wzorzec jest już w `Program.cs`.

### Anulowanie przegranych agentów

Po wybraniu pierwszej udanej odpowiedzi anulujemy resztę. Token łączymy z tokenem wywołującego:

```csharp
public class FastestResponseAgent(params IAgent[] agents) : IAgent
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        // Bez using: przegrane zadania nadal korzystają z tokenu tego źródła.
        var cts = CancellationTokenSource.CreateLinkedTokenSource(token);

        var pending = agents.Select(a => a.GenerateAsync(prompt, cts.Token)).ToList();

        while (pending.Count > 0)
        {
            Task<string> finished = await Task.WhenAny(pending);
            pending.Remove(finished);

            if (finished.IsCompletedSuccessfully)
            {
                cts.Cancel(); // przegrane zadania dostają sygnał anulowania
                return await finished;
            }
        }

        throw new InvalidOperationException("Żaden agent nie zwrócił poprawnej odpowiedzi.");
    }
}
```

## 7. Oczekiwany rezultat

Przy scenariuszu z diagramu 06a, z czasami orientacyjnymi:

```
[00.003s] [#01] HTTP Request ...
[02.011s] [#05] Report sent: ...
[03.014s] [#07] Operation was cancelled.
```

Wysyłka rusza po 2 s, bo `return` nie czeka na przegrane zadania. Przegrane kończą się po 3 s, przy najbliższym punkcie kontrolnym.

**Pytanie:** dlaczego GPT i Gemini nie zatrzymują się natychmiast po 2 s?

**Odpowiedź:** anulowanie jest kooperatywne. Agent zatrzymuje się dopiero przy punkcie, w którym sprawdza token. Gdy token trafi do `Task.Delay`, przerwanie następuje od razu.

## 8. Pułapki

- **Pominięty token.** `Task.Delay(duration)` bez tokenu nie reaguje na anulowanie. Operacja trwa do końca.
- **Anulowanie nie zatrzymuje kodu w miejscu.** `Cancel` tylko ustawia sygnał. Kod musi go sprawdzać albo przekazać do operacji, która go obsługuje.
- **Ogólny `catch (Exception)`.** Połyka `OperationCanceledException`, więc anulowanie przestaje działać. Łap je osobno albo filtruj przez `when`, jak w lekcji 07.
- **Przegrane wyjątki nie są obserwowane.** Bez czekania na przegrane zadania ich wyjątki anulowania nie są obserwowane. Czekanie na nie wydłużyłoby wynik do momentu zatrzymania agentów.

## 9. Podsumowanie

| Element | Rola |
|---|---|
| `CancellationTokenSource` | Źródło sygnału: `Cancel()` lub limit czasu |
| `CancellationToken` | Przekazywany w dół łańcucha, tylko do odczytu |
| `ThrowIfCancellationRequested()` | Punkt kontrolny: rzuca `OperationCanceledException` |
| `Task.Delay(d, token)` | Oczekiwanie, które przerywa się po anulowaniu |
| `OperationCanceledException` | Sygnał anulowania, nie błąd aplikacji |

- Anulowanie jest kooperatywne: wysyłasz sygnał, a kod sam go obsługuje.
- Token przekazuj do każdej długiej operacji.
- `OperationCanceledException` to wynik anulowania, nie błąd. Nie łap go ogólnie.

## 10. Dalej

Lekcja 07: raport opiera się na kilku analizach. Gdy jedna zawiedzie, trzeba zdecydować, czy raport ma powstać z pozostałych.

[Przejdź do lekcji 07 – Wyniki częściowe](07-PartialResults.md)
