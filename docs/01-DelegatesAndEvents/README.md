# Moduł 01 – Delegates, Lambdas and Events

## O module

Moduł pokazuje, jak w C# przekazywać zachowanie jako wartość: delegaty, standardowe typy `Action`, `Func` i `Predicate`, wyrażenia lambda, domknięcia (closures), delegaty wielokrotne oraz zdarzenia.

Pracujemy na jednej aplikacji konsolowej **AgentHub**. Każda lekcja zaczyna się od nowego wymagania biznesowego i kończy działającym kodem. Nie tworzymy osobnych projektów ani menu scenariuszy – zmieniamy stopniowo ten sam plik `ReportSender.cs` i `Program.cs`.

## Cele edukacyjne

Po zakończeniu modułu potrafisz:

- zadeklarować własny typ delegatu i przekazać metodę jako argument,
- wybrać właściwy typ standardowy: `Action<T>` (bez wyniku), `Func<T, TResult>` (z wynikiem), `Predicate<T>` (warunek `bool`),
- zapisać prostą regułę jako wyrażenie lambda albo blok instrukcji,
- wyjaśnić, jak lambda przechwytuje zmienne i kiedy to powoduje nieoczekiwany wynik,
- złożyć kilka metod w jeden delegat wielokrotny i rozumieć kolejność oraz wyjątki w takim wywołaniu,
- opublikować zdarzenie zgodne z konwencją `EventHandler<TEventArgs>`,
- zarządzać subskrypcjami zdarzeń i unikać typowych wycieków.

## Lekcje

| # | Lekcja | Plik |
| --- | --- | --- |
| 01 | Własne typy delegatów | [01-CustomDelegates.md](01-CustomDelegates.md) |
| 02 | Action | [02-Action.md](02-Action.md) |
| 03 | Func | [03-Func.md](03-Func.md) |
| 04 | Wyrażenia lambda | [04-LambdaExpressions.md](04-LambdaExpressions.md) |
| 05 | Predicate | [05-Predicate.md](05-Predicate.md) |
| 06 | Closures | [06-Closures.md](06-Closures.md) |
| 07 | Multicast delegates | [07-MulticastDelegates.md](07-MulticastDelegates.md) |
| 08 | Zdarzenia | [08-Events.md](08-Events.md) |
| 09 | EventHandler i argumenty zdarzeń | [09-EventHandler.md](09-EventHandler.md) |
| 10 | Cykl życia subskrypcji | [10-EventSubscriptions.md](10-EventSubscriptions.md) |

Kolejne lekcje rozwijają poprzednie: nie zaczynaj od czystego projektu, tylko od stanu, który zostawiła poprzednia lekcja.

## Diagramy

Diagramy pokazują uproszczone modele zachowania. Nie oddają wszystkich szczegółów implementacji.

- [00-starter.svg](Diagrams/00-starter.svg) – stan początkowy aplikacji.
- [01-delivery.svg](Diagrams/01-delivery.svg) – wybór kanału dostarczenia przez delegat.
- [02-action.svg](Diagrams/02-action.svg) – `Action<string>`.
- [03-func.svg](Diagrams/03-func.svg) – `Func<string, string>`.
- [04-lambda.svg](Diagrams/04-lambda.svg) – wyrażenia lambda.
- [05-predicate.svg](Diagrams/05-predicate.svg) – `Predicate<string>` jako bramka walidacji.
- [06-closures.svg](Diagrams/06-closures.svg) – przechwytywanie zmiennych.
- [07-multicast.svg](Diagrams/07-multicast.svg) – delegaty wielokrotne.
- [08-events.svg](Diagrams/08-events.svg) – zdarzenia.
- [09-eventhandler.svg](Diagrams/09-eventhandler.svg) – `EventHandler<ReportSentEventArgs>`.
- [10-subscriptions.svg](Diagrams/10-subscriptions.svg) – cykl życia subskrypcji.

## Wymagania

- .NET 10 SDK (`dotnet --version` powinno zwrócić wersję 10.x).
- Edytor z obsługą C# (Visual Studio, Rider lub VS Code z rozszerzeniem C# Dev Kit).

## Uruchomienie

Z katalogu głównego repozytorium:

```bash
dotnet run --project src/AgentHub
```

Aplikacja wypisuje kolorowe komunikaty z czasem, numerem wątku i czasem wykonania. Kolory odpowiadają typom komunikatów zdefiniowanym w `src/AgentHub/MessageType.cs`.

## Pliki, z którymi pracujemy

- `src/AgentHub/ReportSender.cs` – wysyłanie raportu, metody dostarczania i formatowania, zdarzenie `ReportSent`.
- `src/AgentHub/Program.cs` – składanie całego przepływu: walidacja, formatowanie, dostarczenie i subskrypcje.
- `src/AgentHub/ConsoleExtensions.cs` – metoda rozszerzająca `WriteLine` z kolorami i diagnostyką.
- `src/AgentHub/MessageType.cs` – typy komunikatów.

## Opis zadania modułu

Pełny opis zadania modułu znajdziesz w pliku [https://github.com/sulmar/AgentHub.Training/blob/main/tasks/TASK-01-DelegatesAndEvents.md](https://github.com/sulmar/AgentHub.Training/blob/main/tasks/TASK-01-DelegatesAndEvents.md).

## Pojęcia w grafie wiedzy

- [[Pojecia/Delegaty i zdarzenia|Delegaty i zdarzenia]]
