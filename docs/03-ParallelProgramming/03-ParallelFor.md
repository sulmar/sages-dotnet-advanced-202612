# Lekcja 03 – Równoległe wyszukiwanie

**Projekt:** `src/AgentHub`
**Cel:** użyć `Parallel.For` i `Parallel.ForEach` do obliczeń na wielu rdzeniach, zapisując wyniki do osobnych indeksów tablicy.

## 1. Wymaganie biznesowe

Wyszukiwanie w 20 000 dokumentach ma wykorzystać kilka rdzeni. Wynik musi być taki sam jak w wersji sekwencyjnej.

**Pytanie:** co się stanie, jeśli dwa wątki zapiszą wynik do tego samego miejsca?

**Odpowiedź:** powstaje wyścig danych (race condition). Jeden zapis może nadpisać drugi i wynik przepada, a rezultat zależy od czasu wykonania. Dlatego każda iteracja zapisuje tylko do własnego indeksu `scores[i]`.

## 2. Stan początkowy

Punkt wyjścia to lekcja 02. Masz wyszukiwanie sekwencyjne i wersję uruchamianą przez `Task.Run`.

> **Powiązanie z repozytorium:** `src/AgentHub/Agents/CustomerFeedbackAgent.cs` zawiera zakomentowany wariant `Parallel.ForEach` z `ParallelOptions` i `Interlocked`. Ten przykład pokazuje, jak wygląda ta sama idea w pracy z dokumentami.

## 3. Diagram

![Diagram: równoległe wyszukiwanie](Diagrams/03-parallel.svg)

Diagram pokazuje schemat koncepcyjny: dokumenty trafiają do kilku workerów, a wyniki wracają do wspólnej tablicy przed rankingiem.

## 4. Kroki zmian z kodem

### Krok 1. Parallel.For

Zamiast pętli `for` użyj `Parallel.For`. Każda iteracja zapisuje tylko do `scores[i]`:

```csharp
var scores = new float[Documents.Length];

Parallel.For(0, Documents.Length, i =>
{
    scores[i] = CosineSimilarity(queryVector, Documents[i].Vector);
});

return Rank(scores);
```

Dwie iteracje nigdy nie piszą pod ten sam indeks, więc nie potrzebujesz blokady.

### Krok 2. Parallel.ForEach

Ten sam wynik uzyskasz, iterując po kolekcji. Indeks dokumentu (`Id`) równa się pozycji w tablicy, więc zapis pozostaje izolowany:

```csharp
Parallel.ForEach(Documents, document =>
{
    scores[document.Id] = CosineSimilarity(queryVector, document.Vector);
});
```

Ranking nadal wykonuje się sekwencyjnie, po zakończeniu obu pętli.

## 5. Oczekiwany rezultat

- Oba warianty zwracają identyczny top 10. Porównaj wyniki komunikatem `same result`.
- Czasy są orientacyjne. Pierwsze uruchomienie zawiera rozgrzewkę puli wątków, więc uruchom kilka razy. Rzetelny pomiar zrobisz w lekcji 11.

**Pytanie:** po co sortować wyniki dopiero po zakończeniu pętli, a nie w jej trakcie?

**Odpowiedź:** dopiero po zakończeniu znamy wszystkie wyniki, więc ranking wykonujemy raz i daje stały wynik. Sortowanie w trakcie wymagałoby synchronizacji wspólnej struktury i wielokrotnego sortowania częściowych danych.

## 6. Omówienie

- `Parallel.For` dzieli zakres indeksów na partycje. `Parallel.ForEach` dzieli kolekcję.
- Zapis do osobnych indeksów tablicy jest bezpieczny bez synchronizacji. Dodawanie do wspólnej listy już nie jest (lekcja 04).
- Równoległość nie jest darmowa. Planowanie pracy ma sens dopiero przy dużej liczbie elementów.

## 7. Pułapki

- Iteracja, która czyta z jednej tablicy i pisze do innej, jest bezpieczna. Zapis do wspólnej zmiennej licznika już nie jest.
- `Parallel.ForEach` po `IEnumerable` bez znanej długości może dzielić pracę mniej efektywnie niż po tablicy.
- Nie pisz do zmiennej zewnętrznej w lambdzie bez synchronizacji, nawet „tylko do licznika”.

## 8. Podsumowanie

- `Parallel.For` i `Parallel.ForEach` wykonują iteracje na wielu wątkach.
- Bezpieczny wzorzec to zapis do własnego indeksu (`scores[i]`).
- Wynik musi być identyczny z wersją sekwencyjną. To warunek poprawności, a nie dodatek.

## 9. Dalej

Następna lekcja: [04 – Gromadzenie wyników](04-ResultCollection.md). Zobaczysz, co się psuje, gdy wątki dopisują do wspólnej listy.
