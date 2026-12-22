# Lekcja 04 – Gromadzenie wyników

**Projekt:** `src/AgentHub`
**Cel:** zobaczyć, dlaczego `List<T>.Add` nie jest bezpieczny w pętli równoległej, a `ConcurrentBag<T>` i tablica indeksowana są.

## 1. Wymaganie biznesowe

Z bazy wiedzy trzeba zebrać wszystkie dokumenty o wyniku co najmniej 0,2. Zbieranie odbywa się równolegle, a liczba zebranych wyników musi się zgadzać z oczekiwaną.

**Pytanie:** czy liczba zebranych dokumentów zawsze będzie równa oczekiwanej?

**Odpowiedź:** nie dla `List<T>.Add`, bo wątki dopisują do wspólnej listy bez synchronizacji i część dodań może przepaść. `ConcurrentBag<T>` i tablica indeksowana zawsze zwracają oczekiwaną liczbę elementów.

## 2. Stan początkowy

Punkt wyjścia to lekcja 03. Wyniki podobieństwa liczy `Parallel.For` i zapisuje je do `scores[i]`.

> **Powiązanie z repozytorium:** `src/AgentHub/Agents/CustomerFeedbackAgent.cs` używa `ConcurrentBag<int>` do zbierania wyników równoległych. W tej lekcji porównasz to podejście z `List<T>` i tablicą indeksowaną.

## 3. Diagram

![Diagram: gromadzenie wyników](Diagrams/04-parallel.svg)

Diagram pokazuje, że workery przekazują wyniki do wspólnego miejsca, a dopiero potem następuje ranking.

## 4. Niebezpieczny List.Add

Poniższy kod jest **celowo błędny**. Uruchom go i porównaj liczbę zebranych elementów z oczekiwaną.

```csharp
var unsafeList = new List<SearchResult>();

Parallel.For(0, scores.Length, i =>
{
    if (scores[i] >= candidateThreshold)
    {
        unsafeList.Add(new SearchResult(knowledgeBase.Documents[i], scores[i]));
    }
});
```

Typowy rezultat: `collected 1026` zamiast `1978`. Czasem zamiast złego wyniku pojawia się wyjątek, np. opakowany w `AggregateException`.

**Pytanie:** dlaczego błąd nie pojawia się przy każdym uruchomieniu?

**Odpowiedź:** wątki nadpisują wewnętrzny licznik listy jednocześnie. Wynik zależy od tego, kiedy wątki się przeplotą, więc za każdym razem liczba zgubionych dodań może być inna.

## 5. Kroki zmian z kodem

### Krok 1. ConcurrentBag

```csharp
var bag = new ConcurrentBag<SearchResult>();

Parallel.For(0, scores.Length, i =>
{
    if (scores[i] >= candidateThreshold)
    {
        bag.Add(new SearchResult(knowledgeBase.Documents[i], scores[i]));
    }
});
```

Wynik: `collected 1978`, czyli wszystkie elementy. Kolejność jest jednak przypadkowa, więc ranking trzeba posortować osobno.

### Krok 2. Tablica indeksowana

```csharp
var slots = new SearchResult?[scores.Length];

Parallel.For(0, scores.Length, i =>
{
    if (scores[i] >= candidateThreshold)
    {
        slots[i] = new SearchResult(knowledgeBase.Documents[i], scores[i]);
    }
});

var collected = slots.Where(slot => slot is not null).ToList();
```

Każdy wątek zapisuje tylko do własnego indeksu. Kolejność jest zawsze zgodna z pozycją dokumentu.

## 6. Oczekiwany rezultat

- `ConcurrentBag` i tablica indeksowana zawsze zwracają oczekiwaną liczbę elementów.
- `List.Add` w tym samym przebiegu zwykle tej liczby nie zwraca.

## 7. Omówienie

- `List<T>` i `Dictionary<TKey, TValue>` nie są bezpieczne dla wielu wątków piszących jednocześnie.
- `ConcurrentBag<T>` jest bezpieczny, ale nie zachowuje kolejności.
- Tablica indeksowana nie wymaga blokad i daje przewidywalną kolejność. Wymaga jednak znanej liczby pozycji z góry.

## 8. Pułapki

- Test, który „zwykle działa”, nie dowodzi poprawności. Liczba elementów może się różnić między uruchomieniami.
- Wyjątki z niebezpiecznej kolekcji nie zawsze wskazują właściwe miejsce błędu. Mogą pojawić się w innym miejscu niż sama przyczyna.
- Kolekcja współbieżna nie zwalnia z myślenia o kolejności wyników. Ranking musi być jawny.

## 9. Podsumowanie

- Dzielenie zapisu między wątki wymaga bezpiecznej struktury albo osobnego miejsca dla każdego wątku.
- `ConcurrentBag<T>` jest wygodny, gdy kolejność nie ma znaczenia.
- Tablica indeksowana jest najprostsza, gdy znasz liczbę pozycji.

## 10. Dalej

Następna lekcja: [05 – Limit równoległości](05-ParallelismLimit.md). Ograniczysz liczbę wątków, które mogą jednocześnie pracować.
