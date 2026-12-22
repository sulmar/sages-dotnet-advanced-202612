# Lekcja 09 – Lokalny stan

**Projekt:** `src/AgentHub`
**Cel:** użyć `Parallel.ForEach<TLocal>`, żeby zbierać wyniki lokalnie w każdej partycji i bezpiecznie scalić je po zakończeniu.

## 1. Wymaganie biznesowe

Wyszukiwanie ma być szybkie, a ranking top 10 musi być identyczny jak wcześniej. Zamiast blokować wspólną listę przy każdym dokumencie, każdy wątek ma zbierać wyniki lokalnie.

**Pytanie:** ile razy wątki powinny wejść do wspólnej struktury? Raz na dokument czy raz na partycję?

**Odpowiedź:** raz na partycję. Każdy wątek zbiera wyniki lokalnie, a do wspólnej listy wchodzi dopiero przy scalaniu, pod blokadą. Wejście przy każdym dokumencie oznaczałoby blokadę dla każdego z 20 000 elementów.

## 2. Stan początkowy

Punkt wyjścia to lekcja 08. Wyszukiwanie top 10 działa sekwencyjnie, przez `Parallel.For` i PLINQ.

> **Powiązanie z repozytorium:** w `src/AgentHub` nie ma jeszcze lokalnego stanu w pętli równoległej. Najbliższy kontekst to `CustomerFeedbackAgent.cs`, gdzie wyniki trafiają do `ConcurrentBag<int>`. Lokalny stan jest alternatywą, która zmniejsza liczbę wejść do wspólnej struktury.

## 3. Diagram

![Diagram: lokalny stan](Diagrams/09-parallel.svg)

Diagram pokazuje partycje, z których każda zbiera lokalne wyniki, a na końcu wyniki są scalane.

## 4. Kroki zmian z kodem

### Krok 1. Lokalna lista na partycję

```csharp
Parallel.ForEach(
    Documents,
    () => new List<SearchResult>(),                       // lokalny stan partycji
    (document, _, local) =>
    {
        local.Add(new SearchResult(document, CosineSimilarity(queryVector, document.Vector)));
        return local;                                      // stan przekazany dalej
    },
    local =>
    {
        var partitionTop = Rank(local);                    // top 10 tylko z partycji
        lock (mergeLock)
        {
            merged.AddRange(partitionTop);
        }
    });

return Rank(merged);
```

Rola poszczególnych funkcji:

- Pierwsza funkcja tworzy stan dla każdej partycji.
- Druga dodaje wynik do stanu lokalnego, bez blokady.
- Trzecia scala tylko najlepszych kandydatów z partycji do wspólnej listy, pod blokadą.

## 5. Oczekiwany rezultat

- Komunikat `Local state search: same result: True`.
- Top 10 jest identyczny jak w lekcji 01.

Lokalne top 10 z każdej partycji wystarcza. Najlepszy dokument globalny musi być najlepszy w swojej partycji, więc scalenie daje poprawny wynik.

**Pytanie:** co się stanie, jeśli w trzeciej funkcji nie zrobimy `Rank` i dodamy wszystkie elementy?

**Odpowiedź:** wynik nadal będzie poprawny, bo końcowy `Rank(merged)` wybiera top 10. Pod blokadę trafi jednak każdy dokument z partycji, a nie tylko lokalne top 10, więc scalenie i sortowanie będą kosztowne.

## 6. Omówienie

- Stan lokalny to wzorzec map-reduce w małej skali: każdy wątek liczy swój fragment, a na końcu wyniki się łączą.
- Blokada przy scalaniu jest krótka, bo dotyczy kilku wyników z partycji, a nie każdego dokumentu.
- Stanu lokalnego nie współdzielisz między partycjami, więc nie potrzebujesz `ConcurrentBag` (lekcja 04).

## 7. Pułapki

- Stan lokalny nie może być współdzielony przez przypadek, np. przez zmienną zewnętrzną użytą w lambdzie.
- Brak `lock` przy scalaniu daje ten sam błąd co `List.Add` z lekcji 04.
- Zwróć uwagę, że funkcja zamykająca działa na innym wątku niż ta, która dodaje elementy. Nie zakładaj, że jest wywoływana w jednym miejscu.

## 8. Podsumowanie

- `Parallel.ForEach<TLocal>` pozwala zebrać wyniki lokalnie i scalić je po zakończeniu.
- Wspólna struktura jest dotykana tylko na końcu, pod blokadą.
- Ranking po scaleniu daje wynik zgodny z wersją sekwencyjną.

## 9. Dalej

Następna lekcja: [10 – Analiza dokumentów przez AI](10-AsyncAnalysis.md). Przetworzysz top 10 dokumentów asynchronicznie z limitem współbieżności.
