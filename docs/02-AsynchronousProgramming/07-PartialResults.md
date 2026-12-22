# Lekcja 07 – Ścisłe wyniki kontra wyniki częściowe

**Projekt:** `src/AgentHub`
**Cel:** odróżnić `Task.WhenAll` (wszystkie wyniki wymagane) od obsługi wyjątku pojedynczego zadania (wynik częściowy).

## 1. Cel lekcji

Zobaczysz, że `Task.WhenAll` kończy się dopiero po wszystkich zadaniach i rzuca wyjątek dopiero wtedy. Dowiesz się, jak obsłużyć błąd jednego zadania, nie tracąc pozostałych wyników.

## 2. Wymaganie biznesowe

Raport opiera się na trzech niezależnych analizach:

- FinancialAgent: 4 s.
- TechnicalAgent: 2 s, w tym przebiegu kończy się błędem.
- RiskAgent: 3 s.
- Generowanie raportu z zebranych analiz: 2 s (wariant częściowy).

Wymaganie ma dwa warianty:

- **Ścisły:** raport wymaga wszystkich analiz. Jeśli jedna zawiedzie, raportu nie ma (diagram 07a).
- **Częściowy:** raport powstaje z dostępnych analiz, a brakująca jest zgłoszona (diagram 07b).

## 3. Zastanów się

**Pytanie:** czy błąd jednej analizy powinien zatrzymać cały raport?

**Odpowiedź:** zależy od wymagania biznesowego, a nie od techniki. `Task.WhenAll` daje wariant ścisły, a obsługa błędu w każdym zadaniu daje wariant częściowy. Decyzja powinna być jawna w kodzie.

## 4. Stan początkowy

`CompositeAgent` z lekcji 04 jest wariantem ścisłym: używa `Task.WhenAll` bez obsługi błędów pojedynczych agentów.

```csharp
string[] results = await Task.WhenAll(agents.Select(a => a.GenerateAsync(prompt, token)));
```

**Rezultat:** Technical kończy się błędem po 2 s, ale wyjątek pojawia się dopiero po 4 s, czyli po zakończeniu Financial. Raport się nie tworzy.

**Pytanie:** dlaczego wyjątek nie pojawia się po 2 s?

**Odpowiedź:** `WhenAll` kończy się, gdy wszystkie przekazane zadania się zakończą. Dopiero wtedy `await` rzuca wyjątek.

## 5. Diagram oczekiwanego zachowania

![Strict results](Diagrams/07a-strict-results.svg)

![Partial results](Diagrams/07b-partial-results.svg)

Diagram 07a pokazuje wariant ścisły: błąd widoczny po 4 s i brak raportu. Diagram 07b pokazuje wariant częściowy: raport startuje po 4 s z dwiema udanymi analizami.

## 6. Zmiany w kodzie

### Szkic: `PartialResultsAgent`

Każde zadanie obsługuje własny błąd i zwraca `null` zamiast wyjątku. Wtedy `WhenAll` kończy się bez wyjątku:

```csharp
public class PartialResultsAgent(params IAgent[] agents) : IAgent
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        string?[] results = await Task.WhenAll(agents.Select(a => TryGenerateAsync(a, prompt, token)));

        return string.Join('\n', results.OfType<string>());
    }

    private static async Task<string?> TryGenerateAsync(IAgent agent, string prompt, CancellationToken token)
    {
        try
        {
            return await agent.GenerateAsync(prompt, token);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            $"Agent failed: {ex.Message}".WriteLine(MessageType.Error);
            return null;
        }
    }
}
```

Filtr `when (ex is not OperationCanceledException)` przepuszcza anulowanie dalej. Anulowanie przez użytkownika nie jest błędem analizy (lekcja 06).

## 7. Oczekiwany rezultat

Wariant częściowy, z czasami orientacyjnymi:

```
[00.003s] [#01] HTTP Request ...
[02.012s] [#04] Agent failed: ...
[04.015s] [#01] Report sent: ...
```

Technical zwraca `null` po 2 s i zostaje zapisany w logu. `WhenAll` czeka na Financial (4 s) i Risk (3 s), więc raport częściowy powstaje po 4 s i jest gotowy po 6 s.

## 8. Pułapki

- **Zbyt szeroki `catch`.** `catch (Exception)` bez filtra połyka także anulowanie i błędy programisty. Łap tylko to, co świadomie obsługujesz.
- **Ukryta utrata danych.** Wariant częściowy bez logowania sprawia, że brakująca analiza jest niewidoczna. Zapisz ją w logu albo oznacz w raporcie.
- **`WhenAll` nie skraca czasu.** Wariant częściowy nadal czeka na wszystkie zadania. Różnica dotyczy tylko tego, czy wyjątek przerwie raport.
- **Wiele wyjątków.** `await Task.WhenAll(...)` rzuca tylko pierwszy wyjątek. Pełną listę znajdziesz w `whenAllTask.Exception!.InnerExceptions`, gdzie `whenAllTask` to zadanie zwrócone przez `WhenAll`.

## 9. Podsumowanie

| Cecha | Wariant ścisły (`WhenAll`) | Wariant częściowy (obsługa w zadaniu) |
|---|---|---|
| Błąd jednego agenta | Cały raport się nie udaje | Raport powstaje bez tej analizy |
| Moment decyzji (model) | 4 s, po zakończeniu wszystkich | 4 s, po zakończeniu wszystkich |
| Obsługa błędu | Na zewnątrz, przez `try`/`catch` przy `await` | W każdym zadaniu |
| Ryzyko | Brak raportu | Ukryta utrata danych bez logowania |

- `Task.WhenAll` daje wynik tylko wtedy, gdy wszystkie zadania się powiodły.
- Wynik częściowy wymaga obsługi wyjątku w każdym zadaniu.
- Anulowanie (`OperationCanceledException`) zawsze przepuszczaj dalej.

## 10. Dalej

Lekcja 08: główny agent nie może blokować raportu w nieskończoność. Po limicie czasu ma zadziałać odpowiedź zapasowa.

[Przejdź do lekcji 08 – Timeout](08-Timeout.md)
