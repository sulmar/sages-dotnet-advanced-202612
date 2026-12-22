# Materiały szkoleniowe – AgentHub

Materiały dla uczestników kursu **Zaawansowany C# i .NET**. Wszystkie moduły rozwijają jedną aplikację konsolową **AgentHub** (`src/AgentHub`): każdy temat wprowadza nowe wymaganie biznesowe, które uzasadnia użycie kolejnego mechanizmu C# lub .NET.

## Moduły

| # | Moduł | Zakres | Materiały |
|---|---|---|---|
| 01 | Delegates, Lambdas & Events | delegaty, Action, Func, Predicate, lambdy, closures, multicast, zdarzenia, EventHandler, subskrypcje | [01-DelegatesAndEvents](01-DelegatesAndEvents/README.md) |
| 02 | Asynchronous Programming | async/await, Task, orkiestracja agentów, postęp, anulowanie, streaming | [02-AsynchronousProgramming](02-AsynchronousProgramming/README.md) |
| 03 | Parallel Programming | sekwencyjne vs równoległe wyszukiwanie, Task.Run, Parallel, PLINQ, anulowanie, pomiary | [03-ParallelProgramming](03-ParallelProgramming/README.md) |
| 04 | Synchronization | współdzielony budżet, lock, Interlocked, volatile, semafory, Monitor, Mutex, Barrier, deadlock | [04-Synchronization](04-Synchronization/README.md) |
| 05 | Concurrent Collections & Channels | kolekcje współbieżne, cache, kolejki zadań, kanały (`Channel<T>`), sesje użytkowników i workery | [05-ConcurrentCollectionsAndChannels](05-ConcurrentCollectionsAndChannels/README.md) |
| 06 | Reflection and Attributes | odkrywanie agentów, aktywacja, atrybuty, wywoływanie narzędzi | [06-ReflectionAndAttributes](06-ReflectionAndAttributes/README.md) |
| 07 | Testy | testy jednostkowe xUnit, podwójniki zależności, sterowanie czasem (`FakeTimeProvider`) | [07-Testing](07-Testing/README.md) |
| 08 | Dependency Injection | rejestracja usług, czasy życia, AddHttpClient, dekorator (Scrutor), WebApplicationFactory | [08-DependencyInjection](08-DependencyInjection/README.md) |
| 09 | CQRS | komendy (zapis) i zapytania (odczyt), handlery, DTO, magazyn raportów | [09-CQRS](09-CQRS/README.md) |

Tematy z ogólnego planu platformy, które nie mają jeszcze materiałów w tym repozytorium: HTTP i odporność na awarie, wydajność i diagnostyka.

## Jak pracować z materiałami

1. Zacznij od README modułu – znajdziesz w nim cele i listę lekcji.
2. Lekcje czytaj po kolei. Każda zaczyna się od wymagania biznesowego i stanu początkowego, a kończy podsumowaniem oraz przejściem do kolejnego kroku.
3. Diagramy (katalog `Diagrams/` w każdym module) pokazują oczekiwane zachowanie. Traktuj je jako uproszczone modele.
4. Zadania modułów opisują w `tasks/` cel całego etapu i kryteria zakończenia.

## Wymagania

- .NET 10 SDK
- Uruchomienie aplikacji z katalogu głównego repozytorium:

```bash
dotnet run --project src/AgentHub
```
