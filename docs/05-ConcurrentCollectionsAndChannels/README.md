# Moduł 05 – Concurrent Collections & Channels

**Projekt:** AgentHub
**Wymagania:** .NET 10 SDK

Moduł 04 pokazał, jak chronić współdzielony stan blokadami i semaforami. Tutaj ten sam problem rozwiązujemy inaczej: zamiast ręcznie pilnować dostępu do zwykłej kolekcji, używamy kolekcji przeznaczonych do pracy równoległej oraz kanałów, które przekazują dane między producentami a konsumentami.

AgentHub zyskuje cztery elementy: cache odpowiedzi agentów, kolejkę raportów do wysłania, pulę workerów wysyłających raporty oraz sesje użytkowników z czasem wygaśnięcia. Każda lekcja dodaje jedno wymaganie i jeden mechanizm, a na końcu porównujemy, który z nich wybrać.

## Cele modułu

Po zakończeniu uczestnik potrafi:

- używać `ConcurrentDictionary` do cache'u i odróżnić `GetOrAdd` od operacji zapewniających jednokrotne wykonanie fabryki,
- budować kolejkę FIFO na `ConcurrentQueue` i obsłużyć pustą kolejkę bez wyjątków,
- ograniczać producentów i konsumentów przez `BlockingCollection<T>` z `CompleteAdding`,
- przenieść ten wzorzec do `Channel<T>` i wyjaśnić różnicę w modelu wątków i asynchroniczności,
- uruchomić kilku asynchronicznych workerów na jednym kanale i zamknąć je przez `Complete` oraz `CancellationToken`,
- zaprojektować sesje z wygaśnięciem i okresowym sprzątaniem bez zewnętrznych pakietów,
- dobrać kolekcję do wzorca dostępu i rozpoznać pułapki (`Count`, `ToArray`, modyfikacja podczas iteracji).

## Tabela lekcji

| # | Lekcja | Mechanizmy |
|---|---|---|
| 01 | [Cache odpowiedzi agentów](01-ConcurrentDictionary.md) | `ConcurrentDictionary` (`GetOrAdd`, `TryGetValue`, `TryAdd`, `AddOrUpdate`) |
| 02 | [Kolejka raportów do wysłania](02-ConcurrentQueue.md) | `ConcurrentQueue<T>` (`Enqueue`, `TryDequeue`, FIFO) |
| 03 | [Producent i konsument z limitem](03-BlockingCollection.md) | `BlockingCollection<T>`, `CompleteAdding`, `GetConsumingEnumerable` |
| 04 | [Kanał zamiast blokującej kolejki](04-Channel.md) | `Channel<T>`, `BoundedChannelOptions`, `WriteAsync`, `ReadAllAsync`, `Complete` |
| 05 | [Workery wysyłające raporty](05-Workers.md) | Wielu konsumentów jednego kanału, `Task.WhenAll`, `CancellationToken` |
| 06 | [Sesje użytkowników](06-UserSessions.md) | `ConcurrentDictionary` z wygaśnięciem, `PeriodicTimer` |
| 07 | [Dobór kolekcji i pułapki](07-CollectionChoice.md) | Porównanie `ConcurrentDictionary`, `lock` + zwykła kolekcja, kanałów i kolejek |

## Diagramy

- [01-cache.svg](Diagrams/01-cache.svg) – cache odpowiedzi i `GetOrAdd` (lekcja 01).
- [02-queue.svg](Diagrams/02-queue.svg) – kolejka FIFO (lekcja 02).
- [03-blocking.svg](Diagrams/03-blocking.svg) – `BlockingCollection` z limitem (lekcja 03).
- [04-channel.svg](Diagrams/04-channel.svg) – `Channel<T>` i `await` (lekcja 04).
- [05-workers.svg](Diagrams/05-workers.svg) – workery na jednym kanale (lekcja 05).
- [06-sessions.svg](Diagrams/06-sessions.svg) – sesje z wygaśnięciem (lekcja 06).
- [07-choice.svg](Diagrams/07-choice.svg) – drzewo doboru kolekcji (lekcja 07).

## Wymagania

- .NET 10 SDK

## Uruchomienie

```bash
dotnet run --project src/AgentHub
```

Każdą lekcję kończymy kompilacją i uruchomieniem aplikacji. Scenariusze pokazujące pułapki (np. modyfikację kolekcji podczas iteracji) są kontrolowanymi eksperymentami, a nie końcową implementacją.

> Materiały powstały na podstawie zakresu modułu z roadmapy; nie mają jeszcze odpowiednika w materiałach trenera.

## Pojęcia w grafie wiedzy

- [[Pojecia/Czas i limity|Czas i limity]]
- [[Pojecia/Kolekcje i kanały|Kolekcje i kanały]]
