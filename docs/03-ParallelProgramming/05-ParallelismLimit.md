# Lekcja 05 – Limit równoległości

**Projekt:** `src/AgentHub`
**Cel:** ograniczyć liczbę wątków przez `ParallelOptions` i `MaxDegreeOfParallelism` oraz świadomie porównać limity. Nie zakładamy liniowego przyspieszenia.

## 1. Wymaganie biznesowe

Wyszukiwanie ma wykorzystywać procesory, ale nie może zająć całego serwera. Administrator chce wiedzieć, ile wątków warto przeznaczyć na to zadanie.

**Pytanie:** jeśli masz 12 rdzeni, czy 12 wątków da 12-krotne przyspieszenie?

**Odpowiedź:** nie. Przyspieszenie zależy od narzutu planowania, współdzielonej pamięci i tego, czy zadania są wystarczająco duże. Sama liczba wątków go nie gwarantuje.

## 2. Stan początkowy

Punkt wyjścia to lekcja 04. `ScoreDocuments` działa z domyślnym limitem, który wybiera .NET.

> **Powiązanie z repozytorium:** `src/AgentHub/Agents/StatisticsAgent.cs` już ustawia `MaxDegreeOfParallelism = 2` w `ParallelOptions`. Ten sam mechanizm zastosujesz do wyszukiwania.

## 3. Diagram

![Diagram: limit równoległości](Diagrams/05-parallel.svg)

Diagram pokazuje schemat koncepcyjny: dokumenty trafiają do ograniczonej liczby workerów, a wyniki są zbierane po zakończeniu.

## 4. Kroki zmian z kodem

### Krok 1. Parametr ParallelOptions

Rozszerz `ScoreDocuments` o opcjonalny parametr. Brak parametru oznacza domyślne zachowanie:

```csharp
public float[] ScoreDocuments(string query, ParallelOptions? options = null)
{
    // ...
    Parallel.For(0, Documents.Length, options ?? new ParallelOptions(), i =>
    {
        scores[i] = CosineSimilarity(queryVector, Documents[i].Vector);
    });
    // ...
}
```

### Krok 2. Wywołanie z limitem

```csharp
var options = new ParallelOptions { MaxDegreeOfParallelism = 4 };
knowledgeBase.ScoreDocuments(prompt, options);
```

### Krok 3. Porównanie limitów

Wykonaj rozgrzewkę (pierwsze wywołanie płaci za JIT i start puli wątków), a potem zmierz limity: 1, 2, 4 i liczbę procesorów (`Environment.ProcessorCount`).

## 5. Oczekiwany rezultat

Przykładowe wyniki z maszyny z 12 procesorami w trybie Debug (orientacyjnie):

| Limit |
| --- |
| 1 |
| 2 |
| 4 |
| 12 |

Twoje wyniki będą inne. Zwróć uwagę na kształt zależności, a nie na konkretne liczby.

**Pytanie:** dlaczego przy 12 wątkach przyspieszenie nie jest 12-krotne?

**Odpowiedź:** składają się na to koszt planowania, zadania krótkie w porównaniu z narzutem, wspólna pamięć oraz mniejsza optymalizacja w Debug.

## 6. Omówienie

- `MaxDegreeOfParallelism` ogranicza liczbę wątków wykonujących pracę jednocześnie. Nie ogranicza liczby zadań.
- Limit `1` nie daje równoległości, ale pozwala porównać wynik z wersją sekwencyjną.
- Na serwerze współdzielonym limit wybierasz świadomie, żeby nie zabrać zasobów innym usługom.
- Wynik sprawdzasz tak samo jak wcześniej (`same result`). Limit nie może zmieniać wyniku.

## 7. Pułapki

- Przyspieszenie zależy od sprzętu i obciążenia. Nie wpisuj „x4” do wymagań.
- Zbyt duży limit przy małych zadaniach może pogorszyć czas.
- Mylenie limitu wątków z liczbą zadań prowadzi do błędnych oczekiwań co do zużycia zasobów.

## 8. Podsumowanie

- `ParallelOptions` pozwala sterować równoległością bez zmiany logiki obliczeń.
- `MaxDegreeOfParallelism` to świadomy wybór, a nie gwarancja szybkości.
- Pomiary porównujemy przy tych samych danych i sprawdzamy poprawność wyniku.

## 9. Dalej

Następna lekcja: [06 – Równoległe zapytania](06-Plinq.md). Zapiszesz to samo wyszukiwanie jako zapytanie PLINQ.
