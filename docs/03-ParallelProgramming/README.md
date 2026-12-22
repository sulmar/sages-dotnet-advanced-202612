# Moduł 03 – Parallel Programming

Jedna aplikacja, kolejne wymagania biznesowe. Moduł rozwija aplikację **AgentHub** (`src/AgentHub`) od wyszukiwania sekwencyjnego do równoległego przetwarzania dokumentów, pomiarów i analizy asynchronicznej.

## Cele modułu

Po zakończeniu modułu potrafisz:

- zmierzyć czas operacji za pomocą `Stopwatch` i zaplanować pomiar w konfiguracji Release,
- przenieść pracę na pulę wątków przez `Task.Run` i rozumieć, czym różni się to od przyspieszenia obliczeń,
- zrównoleglić pętle przez `Parallel.For` i `Parallel.ForEach` z zapisem do osobnych indeksów,
- wybrać bezpieczny sposób gromadzenia wyników (`ConcurrentBag<T>`, tablica indeksowana, stan lokalny `Parallel.ForEach<TLocal>`),
- ograniczyć równoległość przez `ParallelOptions` i `MaxDegreeOfParallelism`,
- zapisać zapytanie równoległe w PLINQ i rozumieć koszt zachowania kolejności,
- uruchamiać niezależne operacje przez `Parallel.Invoke`,
- przekazywać `CancellationToken` do pętli i różnicować `Stop` od `Break`,
- przetwarzać operacje I/O asynchronicznie z limitem przez `Parallel.ForEachAsync`,
- odróżniać zadania CPU-bound od I/O-bound i wykonywać uczciwe pomiary.

## Lekcje

| # | Lekcja | Mechanizmy | Plik |
| --- | --- | --- | --- |
| 01 | Sekwencyjne wyszukiwanie | foreach, Stopwatch | [01-SequentialSearch.md](01-SequentialSearch.md) |
| 02 | Przeniesienie obliczeń | Task.Run, ThreadPool | [02-TaskRun.md](02-TaskRun.md) |
| 03 | Równoległe wyszukiwanie | Parallel.For, Parallel.ForEach | [03-ParallelFor.md](03-ParallelFor.md) |
| 04 | Gromadzenie wyników | ConcurrentBag | [04-ResultCollection.md](04-ResultCollection.md) |
| 05 | Limit równoległości | ParallelOptions, MaxDegreeOfParallelism | [05-ParallelismLimit.md](05-ParallelismLimit.md) |
| 06 | Równoległe zapytania | AsParallel, AsOrdered, WithDegreeOfParallelism | [06-Plinq.md](06-Plinq.md) |
| 07 | Niezależne obliczenia | Parallel.Invoke | [07-IndependentComputations.md](07-IndependentComputations.md) |
| 08 | Przerywanie wyszukiwania | CancellationToken, ParallelLoopState | [08-Cancellation.md](08-Cancellation.md) |
| 09 | Lokalny stan | `Parallel.ForEach<TLocal>` | [09-LocalState.md](09-LocalState.md) |
| 10 | Analiza dokumentów przez AI | Parallel.ForEachAsync | [10-AsyncAnalysis.md](10-AsyncAnalysis.md) |
| 11 | Pomiary i integracja | Stopwatch, CPU-bound vs I/O-bound | [11-Measurements.md](11-Measurements.md) |

Czasy są orientacyjne. Każda lekcja zaczyna się od wymagania biznesowego i kończy podsumowaniem oraz przejściem do następnego kroku.

## Diagramy

Każda lekcja ma diagram w katalogu [Diagrams/](Diagrams/):

| Lekcja | Diagram |
|---|---|
| 01 | [Diagrams/01-parallel.svg](Diagrams/01-parallel.svg) |
| 02 | [Diagrams/02-parallel.svg](Diagrams/02-parallel.svg) |
| 03 | [Diagrams/03-parallel.svg](Diagrams/03-parallel.svg) |
| 04 | [Diagrams/04-parallel.svg](Diagrams/04-parallel.svg) |
| 05 | [Diagrams/05-parallel.svg](Diagrams/05-parallel.svg) |
| 06 | [Diagrams/06-parallel.svg](Diagrams/06-parallel.svg) |
| 07 | [Diagrams/07-parallel.svg](Diagrams/07-parallel.svg) |
| 08 | [Diagrams/08-parallel.svg](Diagrams/08-parallel.svg) |
| 09 | [Diagrams/09-parallel.svg](Diagrams/09-parallel.svg) |
| 10 | [Diagrams/10-parallel.svg](Diagrams/10-parallel.svg) |
| 11 | [Diagrams/11-parallel.svg](Diagrams/11-parallel.svg) |

Diagramy są schematami koncepcyjnymi. Pokazują ideę, a nie dokładny kod. Liczby, które widzisz w lekcjach, pochodzą z pomiarów orientacyjnych. Na Twoim sprzęcie wyniki mogą być inne.

## Wymagania

- .NET 10 SDK (`net10.0`, zob. `src/AgentHub/AgentHub.csproj`)

Moduł nie wymaga dodatkowych pakietów NuGet, kontenerów ani zewnętrznych usług.

## Uruchomienie

Z katalogu głównego repozytorium:

```bash
dotnet run --project src/AgentHub
```

Pomiary z lekcji 11 wykonuj w konfiguracji Release:

```bash
dotnet run -c Release --project src/AgentHub
```

## Zadanie modułu

Opis celu modułu i kryteriów zakończenia znajdziesz w [https://github.com/sulmar/AgentHub.Training/blob/main/tasks/TASK-03-ParallelProgramming.md](https://github.com/sulmar/AgentHub.Training/blob/main/tasks/TASK-03-ParallelProgramming.md).

## Pojęcia w grafie wiedzy

- [[Pojecia/Anulowanie|Anulowanie]]
- [[Pojecia/Równoległość danych|Równoległość danych]]
- [[Pojecia/Zadania i async|Zadania i async]]
