# Lekcja 06 – Równoległe zapytania

**Projekt:** `src/AgentHub`
**Cel:** zapisać wyszukiwanie jako zapytanie PLINQ (`AsParallel`, `AsOrdered`, `WithDegreeOfParallelism`), zrozumieć kolejność wyników i koszt jej zachowania.

## 1. Wymaganie biznesowe

Wyszukiwanie ma być zapisane jako zapytanie: źródło, obliczenie podobieństwa, ranking i top 10. Kod ma być czytelny, a wynik taki sam jak wcześniej.

**Pytanie:** czy kolejność wyników z równoległego zapytania jest gwarantowana?

**Odpowiedź:** nie. Bez `AsOrdered` PLINQ może zwrócić wyniki w dowolnej kolejności. Nawet z `AsOrdered` zachowana jest kolejność źródła, a nie ranking, dlatego kolejność końcową ustala jawny `OrderByDescending`.

## 2. Stan początkowy

Punkt wyjścia to lekcja 05. Wyszukiwanie działa pętlą `Parallel.For` i osobnym rankingiem.

> **Powiązanie z repozytorium:** w `src/AgentHub/Agents/CustomerFeedbackAgent.cs` jest zakomentowany wariant PLINQ z `AsParallel()`, `WithDegreeOfParallelism(2)` i `WithCancellation(token)`. Możesz go użyć jako punktu odniesienia.

## 3. Diagram

![Diagram: zapytanie PLINQ](Diagrams/06-parallel.svg)

Diagram pokazuje ciąg operacji: dokumenty, `Select` z obliczeniem podobieństwa, `OrderBy` i `Take(10)`.

## 4. Kroki zmian z kodem

### Krok 1. Zapytanie PLINQ

```csharp
var source = preserveOrder ? Documents.AsParallel().AsOrdered() : Documents.AsParallel();

return source
    .WithDegreeOfParallelism(Environment.ProcessorCount)
    .Select(document => new SearchResult(document, CosineSimilarity(queryVector, document.Vector)))
    .OrderByDescending(result => result.Score)
    .ThenBy(result => result.Document.Id)
    .Take(TopCount)
    .ToList();
```

> **Uwaga:** `AsOrdered()` musi bezpośrednio następować po `AsParallel()`. Wywołanie po `WithDegreeOfParallelism` zgłasza `InvalidOperationException`. Sprawdź to sam, zmieniając kolejność wywołań.

### Krok 2. Porównanie wariantów

Uruchom zapytanie z `preserveOrder = true` i `false`. Porównaj czas i wynik (`same result`).

## 5. Oczekiwany rezultat

| Wariant | Czas (orientacyjnie) | Wynik |
|---|---|---|
| `AsOrdered` | ~4,7 ms | top 10 identyczny |
| bez `AsOrdered` | ~4,8 ms | top 10 identyczny |

Różnica czasu jest pomijalna. Sortowanie po `Score` i `Id` ustala kolejność końcową niezależnie od tego, jak wątki zakończyły pracę.

**Pytanie:** po co zachowywać kolejność źródła, skoro i tak sortujemy?

**Odpowiedź:** `OrderByDescending` i `ThenBy` ustalają kolejność końcową, więc `AsOrdered` nie jest potrzebne do rankingu. Ma sens tylko wtedy, gdy kolejność źródła coś znaczy, np. przy `Take` bez sortowania, a kosztuje pamięć i synchronizację.

## 6. Pułapka: Take bez sortowania

```csharp
knowledgeBase.Documents.AsParallel().AsOrdered().Take(3)
```

Wynik: `Dokument 00000, Dokument 00001, Dokument 00002`. To nie są najlepsze dokumenty, tylko pierwsze w źródle.

Bez `OrderBy` `Take` nie znaczy „najlepsze”. Porównaj to z lekcją 01, gdzie ranking jest zawsze jawny.

## 7. Omówienie

- `AsOrdered` zachowuje kolejność źródła, ale kosztuje pamięć i synchronizację. Używaj go tylko wtedy, gdy kolejność źródła ma znaczenie.
- `OrderBy` ustala kolejność końcową niezależnie od pracy wątków.
- `WithDegreeOfParallelism` ogranicza współbieżność zapytania, tak jak w lekcji 05.

## 8. Pułapki

- `AsOrdered` przed `AsParallel` albo po `WithDegreeOfParallelism` zgłasza wyjątek.
- PLINQ bez jawnego sortowania zwraca wyniki w nieokreślonej kolejności.
- Nie zakładaj, że `Take` po zapytaniu równoległym wybiera najlepsze elementy, dopóki nie ma `OrderBy`.

## 9. Podsumowanie

- PLINQ zapisuje obliczenia deklaratywnie i wykonuje je równolegle.
- Kolejność wyników jest zachowywana tylko na wyraźne żądanie (`AsOrdered`) i ma swój koszt.
- Ranking musi być jawny, bo kolejność z równoległego zapytania nie jest gwarantowana.

## 10. Dalej

Następna lekcja: [07 – Niezależne obliczenia](07-IndependentComputations.md). Uruchomisz kilka różnych operacji naraz.
