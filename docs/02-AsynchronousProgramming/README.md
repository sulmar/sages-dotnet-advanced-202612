# Moduł 02 – Asynchronous Programming

Moduł pokazuje, jak w jednej aplikacji AgentHub przejść od synchronicznego wysyłania i generowania raportu do asynchronicznej orkiestracji agentów AI. Każda lekcja zaczyna się od nowego wymagania biznesowego, a mechanizm C# lub .NET wprowadzamy dopiero wtedy, gdy wymaganie go uzasadnia.

## Cele modułu

Po zakończeniu modułu uczestnik potrafi:

- rozróżnić synchroniczność, asynchroniczność i współbieżność,
- napisać metodę asynchroniczną z `async` i `await` oraz zwracającą `Task` lub `Task<T>`,
- wyjaśnić, czym różni się `Thread.Sleep` od `Task.Delay`,
- rozpoznać pułapkę pominiętego `await` i pomylenia `Task<T>` z wynikiem `T`,
- raportować postęp operacji za pomocą `IProgress<T>` i `Progress<T>`,
- uruchomić niezależne operacje przez `Task.WhenAll` i zagregować ich wyniki,
- reagować na pierwsze zakończone zadanie przez `Task.WhenAny` i obsłużyć błąd, który zakończył się jako pierwszy,
- anulować operację przez `CancellationToken` i obsłużyć `OperationCanceledException`,
- odróżnić wyniki ścisłe (`WhenAll`) od wyników częściowych z obsługą błędu pojedynczego zadania,
- ograniczyć czas oczekiwania (timeout) i uruchomić odpowiedź zapasową, rozumiejąc, że timeout nie anuluje operacji,
- przetwarzać wyniki w kolejności ich zakończenia,
- porównać buforowanie (`Task<List<T>>`) ze strumieniowaniem (`IAsyncEnumerable<T>`, `await foreach`),
- dołączyć callbacki przez `ContinueWith` i porównać je z `await`.

## Lekcje

| # | Lekcja | Temat |
| --- | --- | --- |
| 01 | [Asynchroniczne wysyłanie raportu](01-SendingReport.md) | Synchronous, asynchronous i concurrent, `async`/`await`, pominięty `await` |
| 02 | [Generowanie raportu](02-GeneratingReport.md) | `Task<T>`, zależność danych między operacjami |
| 03 | [Raportowanie postępu](03-ReportingProgress.md) | `IProgress<T>`, `Progress<T>` |
| 04 | [Niezależne analizy agentów](04-IndependentAnalyses.md) | `Task.WhenAll`, `CompositeAgent`, ograniczanie współbieżności |
| 05 | [Najszybsza odpowiedź](05-FastestResponse.md) | `Task.WhenAny`, pierwsze zakończenie i pierwszy błąd |
| 06 | [Anulowanie](06-Cancellation.md) | `CancellationToken`, `CancellationTokenSource`, `OperationCanceledException` |
| 07 | [Ścisłe wyniki kontra wyniki częściowe](07-PartialResults.md) | `Task.WhenAll` a obsługa błędów pojedynczych zadań |
| 08 | [Timeout](08-Timeout.md) | `Task.Delay`, `WhenAny`, `WaitAsync`, odpowiedź zapasowa |
| 09 | [Kolejność zakończenia](09-CompletionOrder.md) | `WhenAny` w pętli, `WhenEach` |
| 10 | [Iteratory i yield return](10-Iterators.md) | `IEnumerable<T>`, `yield return`, leniwe wyliczanie, `Take` |
| 11 | [Buforowanie kontra strumieniowanie](11-Streaming.md) | `Task<List<T>>`, `IAsyncEnumerable<T>`, `await foreach` |
| 12 | [Callbacki](12-Callbacks.md) | `ContinueWith`, `Unwrap`, porównanie z `await` |

## Diagramy

Diagramy znajdują się w katalogu [Diagrams/](Diagrams/). Ich legenda (kolory, czasy modelowe, numeracja kroków) jest w pliku [Diagrams/README.md](Diagrams/README.md).

Lekcje używają diagramów:

- lekcja 01: [01a-synchronous](Diagrams/01a-synchronous.svg), [01b-asynchronous](Diagrams/01b-asynchronous.svg), [01c-concurrent](Diagrams/01c-concurrent.svg),
- lekcja 02: [02a-generate-report](Diagrams/02a-generate-report.svg), [02b-generate-report](Diagrams/02b-generate-report.svg),
- lekcja 03: [03a-without-progress](Diagrams/03a-without-progress.svg), [03b-with-progress](Diagrams/03b-with-progress.svg),
- lekcja 04: [04a-sequential-agents](Diagrams/04a-sequential-agents.svg), [04b-concurrent-agents](Diagrams/04b-concurrent-agents.svg),
- lekcja 05: [05a-fastest-response](Diagrams/05a-fastest-response.svg), [05b-first-failure](Diagrams/05b-first-failure.svg),
- lekcja 06: [06a-cancellation](Diagrams/06a-cancellation.svg),
- lekcja 07: [07a-strict-results](Diagrams/07a-strict-results.svg), [07b-partial-results](Diagrams/07b-partial-results.svg),
- lekcja 08: [08a-timeout](Diagrams/08a-timeout.svg),
- lekcja 09: [09a-completion-order](Diagrams/09a-completion-order.svg),
- lekcja 10: [10-iterators](Diagrams/10-iterators.svg),
- lekcja 11: [11a-buffered](Diagrams/11a-buffered.svg), [11b-streaming](Diagrams/11b-streaming.svg), [11c-await-foreach](Diagrams/11c-await-foreach.svg),
- lekcja 12: [12a-sequential-callbacks](Diagrams/12a-sequential-callbacks.svg), [12b-concurrent-callbacks](Diagrams/12b-concurrent-callbacks.svg).

Diagramy przedstawiają model wykonania, a nie rzeczywisty pomiar. Czasy są orientacyjne.

## Wymagania

- .NET 10 SDK (sprawdzenie: `dotnet --version`).
- Terminal z obsługą kolorów ANSI (komunikaty w konsoli są kolorowane).

## Uruchomienie

Z katalogu głównego repozytorium:

```bash
dotnet run --project src/AgentHub
```

Aplikacja zapisuje raport do pliku `reports.txt` w bieżącym katalogu, więc uruchamiaj ją zawsze z tego samego miejsca.

Uwaga: `src/AgentHub/Program.cs` zawiera też fragmenty z innych modułów (np. `Budget` z blokadą, `AiClient` z semaforem). Nie są one tematem tego modułu, ale pojawią się w wynikach uruchomienia.

## Pojęcia w grafie wiedzy

- [[Pojecia/Anulowanie|Anulowanie]]
- [[Pojecia/Czas i limity|Czas i limity]]
- [[Pojecia/Iteratory i strumienie|Iteratory i strumienie]]
- [[Pojecia/Zadania i async|Zadania i async]]
