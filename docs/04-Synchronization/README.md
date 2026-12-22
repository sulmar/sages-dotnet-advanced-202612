# Moduł 04 – Synchronization

**Projekt:** AgentHub
**Wymagania:** .NET 10 SDK

## O module

AgentHub wykonuje kilka agentów naraz: finansowego, ryzyka, technicznego, raportowego. Wszyscy korzystają ze wspólnego stanu – budżetu, statystyk, bazy wiedzy, pliku z raportami i konsoli. Ten moduł pokazuje, jak bezpiecznie dzielić taki stan między wątki i procesy, oraz jakie błędy pojawiają się, gdy tego nie zrobimy.

Każda lekcja dodaje jedno nowe wymaganie biznesowe i jeden mechanizm synchronizacji. Pracujemy w jednej aplikacji `src/AgentHub` – nie tworzymy osobnych projektów ani menu scenariuszy.

## Cele modułu

Po zakończeniu uczestnik potrafi:

- wskazać race condition i pokazać go w kontrolowany sposób,
- chronić sekcję krytyczną blokadą (`lock`, `System.Threading.Lock`) i `Monitor`,
- wybrać operacje atomowe (`Interlocked`) zamiast blokady tam, gdzie wystarczą,
- odróżnić atomowość od widoczności (`volatile`, `Volatile.Read`/`Volatile.Write`),
- ograniczać równoległość semaforami (`SemaphoreSlim`, `Semaphore`),
- wybrać `ReaderWriterLockSlim` dla danych czytanych częściej niż zapisywanych,
- synchronizować procesy przez nazwany `Mutex`,
- sygnalizować gotowość (`ManualResetEventSlim`, `AutoResetEvent`, `TaskCompletionSource`),
- synchronizować fazy pracy (`Barrier`, `CountdownEvent`),
- rozpoznać zakleszczenie i uporządkować kolejność blokad,
- zabezpieczyć wyjście na konsolę.

## Tabela lekcji

| # | Lekcja | Wymaganie biznesowe | Mechanizmy | Plik |
|---|---|---|---|---|
| 01 | Wspólny budżet | Trzech agentów rezerwuje po 40 zł ze 100 zł | Race condition | [01-SharedBudget.md](01-SharedBudget.md) |
| 02 | Bezpieczna rezerwacja | Sprawdzenie i zmiana salda oraz odczyty pod jedną blokadą | `lock`, `System.Threading.Lock` | [02-Lock.md](02-Lock.md) |
| 03 | Statystyki | Porównanie utraconych inkrementacji z licznikiem atomowym | `Interlocked.Increment`, `Add`, `CompareExchange` | [03-Interlocked.md](03-Interlocked.md) |
| 04 | Widoczność zmian | Flaga zatrzymania przyjmowania pracy | `volatile`, `Volatile.Read/Write` | [04-Volatile.md](04-Volatile.md) |
| 05 | Limity dostawców | Wspólny semafor na dostawcę modelu AI | `SemaphoreSlim`, `Semaphore` | [05-SemaphoreSlim.md](05-SemaphoreSlim.md) |
| 06 | Kontrolowane oczekiwanie | Czekanie na uzupełnienie budżetu | `Monitor` (`TryEnter`, `Wait`, `Pulse`) | [06-Monitor.md](06-Monitor.md) |
| 07 | Wspólna baza wiedzy | Wiele czytników, rzadkie aktualizacje dokumentów | `ReaderWriterLockSlim` | [07-ReaderWriterLockSlim.md](07-ReaderWriterLockSlim.md) |
| 08 | Wiele procesów | Raporty zapisywane do jednego pliku z wielu procesów | `Mutex` (nazwany) | [08-Mutex.md](08-Mutex.md) |
| 09 | Sygnalizowanie gotowości | Oczekiwanie na gotowość bazy wiedzy | `ManualResetEventSlim`, `AutoResetEvent`, `TaskCompletionSource` | [09-EventSignaling.md](09-EventSignaling.md) |
| 10 | Synchronizacja faz | Stała grupa workerów przechodzi przez fazy indeksowania | `Barrier`, `CountdownEvent` | [10-Barrier.md](10-Barrier.md) |
| 11 | Zakleszczenie | Odwrotna kolejność blokad budżetu i metryk | Deadlock, lock contention | [11-Deadlock.md](11-Deadlock.md) |
| 12 | Bezpieczna konsola | Wiele agentów pisze kolorowe komunikaty na jedną konsolę | Thread safety | [12-ThreadSafeConsole.md](12-ThreadSafeConsole.md) |

Punkty kontrolne (checkpoint) mają nazwy `sync-01` … `sync-12` i odpowiadają kolejnym lekcjom.

## Diagramy

Diagramy są schematami koncepcyjnymi. Pokazują sytuację, którą rozwiązuje dana lekcja, a nie dokładny kod.

| Lekcja | Diagram |
|---|---|
| 01 | [Diagrams/01-sync.svg](Diagrams/01-sync.svg) – odczyt salda, sprawdzenie, aktualizacja |
| 02 | [Diagrams/02-sync.svg](Diagrams/02-sync.svg) – sekcja krytyczna chroniona blokadą |
| 03 | [Diagrams/03-sync.svg](Diagrams/03-sync.svg) – licznik atomowy |
| 04 | [Diagrams/04-sync.svg](Diagrams/04-sync.svg) – flaga widoczna dla workera |
| 05 | [Diagrams/05-sync.svg](Diagrams/05-sync.svg) – 6 zapytań, 3 pozwolenia |
| 06 | [Diagrams/06-sync.svg](Diagrams/06-sync.svg) – oczekiwanie na uzupełnienie budżetu |
| 07 | [Diagrams/07-sync.svg](Diagrams/07-sync.svg) – czytelnicy i administrator bazy wiedzy |
| 08 | [Diagrams/08-sync.svg](Diagrams/08-sync.svg) – dwa procesy i plik chroniony mutexem |
| 09 | [Diagrams/09-sync.svg](Diagrams/09-sync.svg) – inicjalizacja i sygnał gotowości |
| 10 | [Diagrams/10-sync.svg](Diagrams/10-sync.svg) – bariera między fazami |
| 11 | [Diagrams/11-sync.svg](Diagrams/11-sync.svg) – budżet i metryki blokujące się nawzajem |
| 12 | [Diagrams/12-sync.svg](Diagrams/12-sync.svg) – wielu agentów i jedna konsola |

## Uruchomienie

```bash
dotnet run --project src/AgentHub
```

Każdą lekcję kończymy kompilacją i uruchomieniem aplikacji. Scenariusze błędne (race condition, zakleszczenie) pokazujemy kontrolowanie – są etapem nauki, a nie końcową implementacją.

## Zadanie modułu

Pełny opis celu, punktu startowego, zasad i stanu końcowego: [https://github.com/sulmar/AgentHub.Training/blob/main/tasks/TASK-04-Synchronization.md](https://github.com/sulmar/AgentHub.Training/blob/main/tasks/TASK-04-Synchronization.md).

## Jak pracować z materiałami

1. Przeczytaj lekcję w całości, zanim zaczniesz zmieniać kod.
2. Zwróć uwagę na sekcję „Stan początkowy” – opisuje, co powinno już być w projekcie.
3. Wykonuj kroki po kolei i po każdym uruchom aplikację.
4. Odpowiedz na pytania „Zastanów się…” przed przejściem do kolejnej lekcji.

## Pojęcia w grafie wiedzy

- [[Pojecia/Blokady i synchronizacja|Blokady i synchronizacja]]
