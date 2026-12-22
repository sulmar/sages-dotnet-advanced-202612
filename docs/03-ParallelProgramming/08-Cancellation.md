# Lekcja 08 – Przerywanie wyszukiwania

**Projekt:** `src/AgentHub`
**Cel:** przekazać `CancellationToken` do pętli równoległej oraz zrozumieć różnicę między `ParallelLoopState.Stop()` i `ParallelLoopState.Break()`.

## 1. Wymaganie biznesowe

Klient może anulować wyszukiwanie, np. gdy zmieni pytanie. Aplikacja ma przerwać pracę bez zostawiania wątków w nieokreślonym stanie.

Osobno administrator chce znać pierwszy dokument o wyniku co najmniej 0,3. Ta funkcja nie wchodzi do rankingu top 10.

**Pytanie:** czy pierwszy dokument spełniający warunek zawsze będzie ten sam przy każdym uruchomieniu?

**Odpowiedź:** przy `Break` tak, bo zwracany jest najniższy trafiony indeks. Przy `Stop` nie, bo zwracany jest dokument trafiony jako pierwszy w czasie, a to zależy od kolejności zakończenia wątków.

## 2. Stan początkowy

Punkt wyjścia to lekcja 07. Wyszukiwanie top 10 nie obsługuje anulowania.

> **Powiązanie z repozytorium:** `src/AgentHub/Agents/CustomerFeedbackAgent.cs` i `StatisticsAgent.cs` ustawiają `CancellationToken` w `ParallelOptions`. Przekaż token w ten sam sposób do wyszukiwania.

## 3. Diagram

![Diagram: przerywanie wyszukiwania](Diagrams/08-parallel.svg)

Diagram pokazuje, że żądanie anulowania wpływa na zakończenie pracy pętli, a nie przerywa wątku siłą.

## 4. Kroki zmian z kodem

### Krok 1. Propagacja tokenu

```csharp
using var cancellation = new CancellationTokenSource();
cancellation.Cancel();

try
{
    knowledgeBase.ScoreDocuments(prompt, new ParallelOptions { CancellationToken = cancellation.Token });
}
catch (OperationCanceledException)
{
    "Search cancelled: CancellationToken propagated to Parallel.For."
        .WriteLine(MessageType.Cancelled);
}
```

Token trafia do `Parallel.For` przez `ParallelOptions`. Anulowany token zgłasza `OperationCanceledException`, a nie `AggregateException`.

> **Uwaga:** przykład anuluje token przed startem, żeby wynik był przewidywalny. W realnym scenariuszu anulowanie przychodzi w trakcie pracy.

### Krok 2. Stop i Break

```csharp
var loop = Parallel.For(0, Documents.Length, (i, state) =>
{
    if (CosineSimilarity(queryVector, Documents[i].Vector) < threshold) return;

    if (useBreak)
    {
        state.Break();
        return;
    }

    Interlocked.CompareExchange(ref stopMatch, i, -1);
    state.Stop();
});

return useBreak ? loop.LowestBreakIteration : stopMatch;
```

- `Break` gwarantuje, że iteracje o niższym indeksie zostaną wykonane. Zwracany indeks to najniższy trafiony.
- `Stop` kończy pętlę jak najszybciej. Zwracany indeks to pierwszy zapisany trafiony, a nie najniższy.

## 5. Oczekiwany rezultat

- Przy progu 0,3 wariant sekwencyjny, `Break` i `Stop` zwracają `0`.
- Anulowany token zgłasza komunikat `Search cancelled`.

> W tych danych pierwszy trafiony dokument to zawsze `0`, więc warianty wyglądają tak samo. Różnica ujawnia się przy innym rozkładzie danych. Nie obiecujemy jej w tym przykładzie.

**Pytanie:** w jakim przypadku `Stop` da inny wynik niż `Break`? Jaki rozkład danych by to pokazał?

**Odpowiedź:** gdy kilka dokumentów przekracza próg, a pierwszy trafiony w czasie nie jest tym o najniższym indeksie. Pokazałby to rozkład, w którym pasujące dokumenty są rozrzucone po całej bazie, np. jeden blisko początku i jeden blisko końca, a wątek z końca kończy pierwszy. W danych z tej lekcji obie wersje dają `0`.

## 6. Omówienie

- `Stop` nie gwarantuje pierwszego elementu, tylko zakończenie pracy.
- `Break` jest właściwy, gdy kolejność ma znaczenie, np. pierwszy dokument w źródle.
- Anulowanie jest kooperatywne: pętla sprawdza stan tokenu. Nic nie przerywa wątku siłą.
- Ranking top 10 z lekcji 01 się nie zmienia. Tutaj są tylko dwa osobne warianty.

## 7. Pułapki

- `Stop` nie zastąpi `Break`, gdy potrzebujesz pierwszego w kolejności wyniku.
- Złapanie `OperationCanceledException` w połowie metody może zostawić wynik niekompletny. Zwracaj wynik dopiero po zakończeniu pętli.
- Sprawdzanie tokenu tylko na początku metody nie wystarcza, jeśli praca trwa długo. Pętla musi reagować na anulowanie.

## 8. Podsumowanie

- `CancellationToken` przekazujesz przez `ParallelOptions`.
- `Stop` i `Break` mają różne gwarancje co do wyniku. Wybieraj świadomie.
- Anulowanie kończy pracę kooperatywnie, bez przerywania wątków.

## 9. Dalej

Następna lekcja: [09 – Lokalny stan](09-LocalState.md). Zbierzesz wyniki lokalnie w każdej partycji i scalisz je na końcu.
