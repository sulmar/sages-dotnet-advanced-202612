# Lekcja 08 – Timeout

**Projekt:** `src/AgentHub`
**Cel:** ograniczyć czas oczekiwania przez `Task.Delay` i `Task.WhenAny`, uruchomić odpowiedź zapasową i odróżnić timeout od anulowania.

## 1. Cel lekcji

Zobaczysz, jak przestać czekać po określonym czasie. Dowiesz się, że timeout nie zatrzymuje operacji, i poznasz sposoby, w jakie można ją zatrzymać.

## 2. Wymaganie biznesowe

Główny agent (Primary) ma odpowiedzieć w ciągu 3 s. Jeśli nie zdąży, raport ma skorzystać z agenta zapasowego (Fallback).

- Primary: 6 s (w tym przebiegu wolniejszy niż limit).
- Limit oczekiwania: 3 s.
- Fallback: 2 s, uruchamiany po przekroczeniu limitu.
- Wysyłka: 4 s.

Czasy są modelowe, zgodne z diagramem 08a.

## 3. Zastanów się

**Pytanie:** czy po przekroczeniu limitu należy zatrzymać Primary?

**Odpowiedź:** diagram 08a pokazuje, że timeout oczekiwania nie anuluje operacji automatycznie. Primary działa do 6 s. Jeśli ma się zatrzymać, trzeba przekazać mu token anulowania (sekcja 6).

## 4. Stan początkowy

Bez limitu czasu kod czeka na Primary, a dopiero potem wysyła raport:

```csharp
string report = await primary.GenerateAsync(prompt, token);

await reportSender.SendAsync(report, delivery, pipeline, TimeSpan.FromSeconds(4));
```

**Rezultat:** około 10 s (6 s na Primary i 4 s wysyłki). Użytkownik czeka na Primary, choć agent zapasowy mógłby odpowiedzieć szybciej.

## 5. Diagram oczekiwanego zachowania

![Timeout](Diagrams/08a-timeout.svg)

Diagram 08a: limit kończy się po 3 s, Fallback działa od 3 s do 5 s, wysyłka od 5 s do 9 s. Primary nadal pracuje do 6 s, ale jego wynik nie jest używany.

## 6. Zmiany w kodzie

### Szkic: `TimeoutAgent`

`Task.Delay` zwraca zadanie, które kończy się po czasie. Porównujemy je z zadaniem Primary przez `Task.WhenAny`. Kto skończy się pierwszy, ten wygrywa:

```csharp
public class TimeoutAgent(IAgent primary, IAgent fallback, TimeSpan timeout) : IAgent
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        Task<string> primaryTask = primary.GenerateAsync(prompt, token);
        Task delayTask = Task.Delay(timeout, token);

        Task finished = await Task.WhenAny(primaryTask, delayTask);

        if (finished == primaryTask)
        {
            return await primaryTask;
        }

        "Primary agent timed out. Using fallback.".WriteLine(MessageType.Cancelled);

        return await fallback.GenerateAsync(prompt, token);
    }
}
```

**Pytanie:** dlaczego porównujemy `finished == primaryTask`, a nie sprawdzamy wynik?

**Odpowiedź:** `WhenAny` zwraca zadanie, które się zakończyło, a nie wynik. Porównanie referencji mówi, czy wygrało Primary, czy limit czasu.

### Alternatywa: `WaitAsync` z limitem

Od .NET 6 `Task` ma metodę `WaitAsync(timeout, token)`. Po przekroczeniu czasu rzuca `TimeoutException`:

```csharp
string report;

try
{
    report = await primary.GenerateAsync(prompt, token).WaitAsync(TimeSpan.FromSeconds(3), token);
}
catch (TimeoutException)
{
    report = await fallback.GenerateAsync(prompt, token);
}
```

Ta wersja także nie anuluje Primary.

### Przerwanie Primary po timeoucie

Jeśli Primary ma się zatrzymać, przekaż mu token z limitem czasu (mechanizm z lekcji 06):

```csharp
using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(token);
timeoutCts.CancelAfter(TimeSpan.FromSeconds(3));

try
{
    report = await primary.GenerateAsync(prompt, timeoutCts.Token);
}
catch (OperationCanceledException) when (!token.IsCancellationRequested)
{
    report = await fallback.GenerateAsync(prompt, token);
}
```

Filtr `when (!token.IsCancellationRequested)` odróżnia limit czasu od anulowania przez użytkownika.

## 7. Oczekiwany rezultat

Scenariusz z diagramu 08a, z czasami orientacyjnymi:

```
[00.003s] [#01] HTTP Request ...
[03.011s] [#04] Primary agent timed out. Using fallback.
[05.014s] [#04] Report sent: ...
[09.016s] [#01] Elapsed: 9.02s
```

Wynik to około 9 s. Primary dalej pracuje do 6 s, ale nikt już na niego nie czeka.

## 8. Pułapki

- **Timeout nie anuluje operacji.** `WhenAny` tylko przestaje czekać. Primary działa dalej i zużywa zasoby, dopóki sam się nie skończy.
- **Błąd Primary przed limitem.** W kodzie z sekcji 6 `await primaryTask` rzuca wyjątek, więc Fallback nie jest uruchamiany. Jeśli ma działać także przy błędzie, obsłuż go osobno.
- **Niepotrzebny `Task.Delay`.** Gdy Primary wygra, `Task.Delay` nadal odlicza czas. To drobny koszt, który można usunąć, anulując token przekazany do `Task.Delay` po zakończeniu.

## 9. Podsumowanie

| Wariant | Jak działa | Czy Primary zostaje zatrzymany? |
|---|---|---|
| `WhenAny` + `Task.Delay` | Czeka na pierwsze z dwóch zadań | Nie |
| `WaitAsync(timeout)` | Rzuca `TimeoutException` po limicie | Nie |
| Token z `CancelAfter` | Primary dostaje token i przerywa się sam | Tak, jeśli obsługuje token |

- Timeout to decyzja o przestaniu czekania, a nie o zatrzymaniu pracy.
- `WhenAny` z `Task.Delay` to podstawowy wzorzec limitu czasu.
- Zatrzymanie operacji wymaga tokenu anulowania (lekcja 06).

## 10. Dalej

Lekcja 09: wyniki analiz mają być pokazywane w kolejności, w jakiej się kończą, a nie w kolejności argumentów.

[Przejdź do lekcji 09 – Kolejność zakończenia](09-CompletionOrder.md)
