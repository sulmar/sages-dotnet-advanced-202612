# Lekcja 01 – Sekwencyjne wyszukiwanie

**Projekt:** `src/AgentHub`
**Cel:** poznać pętlę `foreach` i `Stopwatch` na prawdziwych obliczeniach CPU. Zobaczyć, że deterministyczne dane i stabilne rozstrzyganie remisów są warunkiem powtarzalnego wyniku.

## 1. Wymaganie biznesowe

Zanim agenci przeanalizują zgłoszenie klienta, mają dostać dokumenty z bazy wiedzy, które najbardziej pasują do pytania.

- Baza wiedzy zawiera 20 000 dokumentów.
- Dla każdego pytania liczymy podobieństwo do każdego dokumentu.
- Wynik to top 10 dokumentów, posortowanych malejąco po podobieństwie.

**Pytanie:**

- Ile operacji podobieństwa wykonujemy przy jednym pytaniu?
- Co się stanie, gdy dwa dokumenty mają ten sam wynik? Którego pokazać jako pierwszego?

**Odpowiedź:** wykonujemy 20 000 operacji podobieństwa, czyli jedną na każdy dokument. Przy równym wyniku pierwszy pokazujemy dokument o niższym indeksie, bo tak działa `ThenBy(index => index)`. Bez tej reguły kolejność remisów zależałaby od implementacji sortowania.

## 2. Stan początkowy

Punkt wyjścia to aplikacja po module Reflection and Attributes. Baza wiedzy jeszcze nie istnieje.

> **Uwaga o repozytorium:** w `src/AgentHub` nie ma jeszcze klasy `KnowledgeBase`. Kod z tej lekcji buduje ją jako nową klasę obok istniejących agentów. Odpowiednik sekwencyjnej pętli w obecnym kodzie to zakomentowany blok `foreach` w `src/AgentHub/Agents/CustomerFeedbackAgent.cs`. Może posłużyć jako punkt odniesienia.

## 3. Diagram

![Diagram: sekwencyjne wyszukiwanie](Diagrams/01-parallel.svg)

Diagram pokazuje schemat koncepcyjny: dokumenty przechodzą przez obliczenie podobieństwa, a potem przez ranking. Jest uproszczony i nie odzwierciedla dokładnie kodu.

## 4. Dane i wektory

Dokumenty powstają w kodzie, bez plików i bez generatora liczb losowych. Dzięki temu każde uruchomienie daje ten sam wynik.

- Każdy dokument to 4–7 słów z tego samego słownika.
- Słowa zamieniamy na wektor o 256 kubełkach (bag of words).
- **Stemming** (prefiks 5 znaków) łączy formy tego samego słowa: „obsługi” i „obsługa” trafiają do tego samego kubełka.
- Haszowanie wykonujemy algorytmem **FNV-1a**. `string.GetHashCode()` zwraca różne wartości w każdym procesie, więc ranking byłby niestabilny.

## 5. Kroki zmian z kodem

### Krok 1. Wyszukiwanie sekwencyjne

Dodaj metodę `Search`, która liczy podobieństwo po kolei dla każdego dokumentu:

```csharp
public IReadOnlyList<SearchResult> Search(string query)
{
    var queryVector = Vectorize(Tokenize(query));
    var scores = new float[Documents.Length];

    for (var i = 0; i < Documents.Length; i++)
    {
        scores[i] = CosineSimilarity(queryVector, Documents[i].Vector);
    }

    return Rank(scores);
}
```

### Krok 2. Deterministyczny ranking

Ranking musi być stabilny także przy remisach. Dodatkowe `ThenBy` zapewnia, że kolejność remisów nie zależy od implementacji sortowania:

```csharp
Enumerable.Range(0, scores.Length)
    .OrderByDescending(index => scores[index])
    .ThenBy(index => index)
    .Take(TopCount)
```

### Krok 3. Pomiar czasu

Otocz wywołanie `Search` obiektem `Stopwatch`. Mierzysz tylko wyszukiwanie, bez budowy bazy wiedzy.

```csharp
var stopwatch = Stopwatch.StartNew();
var results = knowledgeBase.Search(prompt);
stopwatch.Stop();

$"Search time: {stopwatch.Elapsed.TotalMilliseconds:0.0} ms".WriteLine(MessageType.Diagnostic);
```

## 6. Oczekiwany rezultat

- Aplikacja wypisuje 10 dokumentów z rosnącym rankingiem (malejące podobieństwo).
- Kolejność remisów jest taka sama przy każdym uruchomieniu.
- Czas wyszukiwania w trybie Debug wynosi orientacyjnie około 25 ms dla 20 000 dokumentów.

Pomiar w Debug jest tylko orientacyjny. Porównania rzetelne zrobisz w lekcji 11, w konfiguracji Release.

## 7. Omówienie

- Podobieństwo cosinusowe liczy się na CPU. Metoda nie czeka na nic zewnętrznego.
- Remisy są realne: wiele dokumentów ma ten sam wynik, np. `0,333`. Stabilna reguła daje powtarzalny top 10.
- `Stopwatch` mierzy tylko to, co otoczysz. Im mniejszy fragment, tym łatwiej interpretować wynik.

**Pytanie:** dlaczego `ThenBy(index => index)` jest potrzebne? Co by się stało bez niego?

**Odpowiedź:** dokumenty o tym samym wyniku (np. `0,333`) mogłyby wyjść w różnej kolejności, zależnie od sposobu sortowania. Top 10 nie byłby wtedy powtarzalny. Dopisanie `ThenBy` ustala stałą kolejność remisów.

## 8. Pułapki

- Bez stemmingu prompt „Czy warto wdrożyć…” nie ma wspólnych kubełków ze słownikiem. Wszystkie wyniki byłyby równe zero albo przypadkowe.
- `string.GetHashCode()` daje inne wyniki w każdym procesie. Do haszowania w tym module używaj FNV-1a.
- Test „zwykle działa” nie dowodzi poprawności. Sprawdzaj, czy wynik jest identyczny przy kolejnych uruchomieniach.

## 9. Podsumowanie

- Wyszukiwanie sekwencyjne jest punktem odniesienia dla wszystkich kolejnych wariantów.
- Wynik musi być deterministyczny: dane bez losowości, haszowanie bez `GetHashCode()`, jawna reguła dla remisów.
- `Stopwatch` mierzy czas, ale nie mówi jeszcze nic o tym, czy kod da się przyspieszyć.

## 10. Dalej

Następna lekcja: [02 – Przeniesienie obliczeń](02-TaskRun.md). Sprawdzisz, czy uruchomienie tego samego wyszukiwania w tle pomaga w przyspieszeniu.
