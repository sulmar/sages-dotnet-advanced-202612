# Lekcja 10 – Analiza dokumentów przez AI

**Projekt:** `src/AgentHub`
**Cel:** użyć `Parallel.ForEachAsync` z limitem współbieżności dla operacji I/O oraz zachować wyniki w kolejności dokumentów.

## 1. Wymaganie biznesowe

Top 10 dokumentów z wyszukiwania ma zostać przeanalizowane przez model AI. Każde wywołanie trwa około 200 ms i czeka na sieć. Dostawca ogranicza liczbę równoległych zapytań, więc limit musi być jawny.

**Pytanie:** ile zapytań może iść jednocześnie, żeby nie przekroczyć limitu dostawcy?

**Odpowiedź:** najwyżej tyle, ile wynosi `MaxDegreeOfParallelism`, czyli 3 w tej lekcji. Wartość musi być nie większa niż limit podany przez dostawcę.

## 2. Stan początkowy

Punkt wyjścia to lekcja 09. Top 10 dokumentów istnieje, ale nie ma jeszcze analizy AI. Raport dostaje tylko analizy agentów.

> **Powiązanie z repozytorium:** `src/AgentHub/Agents/AiClient.cs` ogranicza równoległe wywołania przez `SemaphoreSlim(2, 2)`. To inny mechanizm limitu niż `MaxDegreeOfParallelism`, warto je porównać. Zwróć też uwagę, że w `CustomerFeedbackAgent.cs` wywołanie `Parallel.ForEachAsync` nie jest czekane (`await`). Ten błąd omawiamy w sekcji „Pułapki”.

## 3. Diagram

![Diagram: analiza dokumentów przez AI](Diagrams/10-parallel.svg)

Diagram pokazuje, że top 10 trafia do ograniczonej liczby zapytań do modelu, a wyniki wracają do raportu.

## 4. Kroki zmian z kodem

### Krok 1. Symulacja wywołania AI

To nie jest prawdziwy model. Metoda czeka zamiast liczyć, więc pokazuje pracę typu I/O-bound. Nie dodajemy klienta HTTP ani pakietu.

```csharp
static async Task<string> AnalyzeDocumentAsync(KnowledgeDocument document, CancellationToken cancellation)
{
    await Task.Delay(TimeSpan.FromMilliseconds(200), cancellation);
    return $"{document.Title}: {string.Join(", ", document.Words)}";
}
```

### Krok 2. ForEachAsync z limitem

```csharp
var analyses = new string[results.Count];
var options = new ParallelOptions { MaxDegreeOfParallelism = 3 };

await Parallel.ForEachAsync(Enumerable.Range(0, results.Count), options, async (index, cancellation) =>
{
    analyses[index] = await AnalyzeDocumentAsync(results[index].Document, cancellation);
});
```

- `MaxDegreeOfParallelism = 3` ogranicza liczbę zapytań wykonywanych jednocześnie.
- Każdy indeks zapisuje do własnego miejsca w tablicy, więc wyniki zachowują kolejność top 10, niezależnie od kolejności zakończenia.

### Krok 3. Połączenie z raportem

```csharp
var report = await reportAgent.GenerateAsync(prompt, analyses.Concat(documentAnalyses).ToList(), progress);
```

Raport dostaje 13 analiz: 3 od agentów i 10 od dokumentów.

## 5. Oczekiwany rezultat

- Analiza 10 dokumentów trwa około 800 ms. Przy 3 równoległych zapytaniach to 4 rundy po ok. 200 ms.
- Sekwencyjnie byłoby około 2000 ms. Dokładne pomiary są w lekcji 11.
- Komunikat `Analyses received: 13`.

**Pytanie:** czy wyniki od agentów i od dokumentów powinny być w raporcie oddzielone? W tym module łączymy je prostą listą, bez zmiany struktury raportu.

**Odpowiedź:** w tym module wystarczy prosta lista, bo raport tylko zbiera analizy. Oddzielenie byłoby czytelniejsze, gdy źródła są różne, bo każda sekcja raportu pokazywałaby, skąd pochodzi analiza.

## 6. Omówienie

- `Parallel.ForEachAsync` to równoległość dla operacji asynchronicznych. Nie zajmuje wątku na czas czekania.
- Limit dotyczy współbieżności, nie liczby zadań. Wszystkie 10 zadań zostanie wykonanych.
- Zapis do tablicy po indeksie daje kolejność zgodną z rankingiem, bez blokad.
- `Parallel.For` (lekcja 03) służy do pracy procesora. `Parallel.ForEachAsync` służy do czekania na I/O.

## 7. Pułapki

- Bez limitu 10 zapytań poszłoby jednocześnie. Przy prawdziwym API może to dać błędy 429 (Too Many Requests).
- Wywołania modelu mogą zakończyć się wyjątkiem. W tej wersji nie obsługujemy ponownych prób.
- **Nie czekaj na zadanie równoległe bez `await`.** Wywołanie `Parallel.ForEachAsync` bez `await` zwraca `Task` od razu, więc kod idący dalej może odczytać licznik lub wyniki, zanim praca się zakończy. Dokładnie tak działa obecna wersja `CustomerFeedbackAgent.cs`: zwraca wynik przed zakończeniem pętli, a `results` nigdy nie jest wypełniane.

**Pytanie:** jak byś to naprawił?

**Odpowiedź:** dodać `await` przed `Parallel.ForEachAsync`, oznaczyć metodę jako `async` i zwracać wynik dopiero po zakończeniu pętli, zamiast `Task.FromResult` od razu. Trzeba też dopisać `results.Add(result)` w ciele pętli, bo w obecnej wersji `CustomerFeedbackAgent` lista nigdy nie jest wypełniana.

## 8. Podsumowanie

- `Parallel.ForEachAsync` z `MaxDegreeOfParallelism` ogranicza współbieżność operacji asynchronicznych.
- Wynik zapisujesz po indeksie, żeby zachować kolejność.
- Zawsze `await`-uj zadanie zwrócone przez `ForEachAsync`, zanim użyjesz jego wyników.

## 9. Dalej

Następna lekcja: [11 – Pomiary i integracja](11-Measurements.md). Zmierzysz warianty w konfiguracji Release i zintegrujesz cały przepływ.
