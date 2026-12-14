# sages-dotnet-advanced-202612

Repozytorium szkoleniowe do kursu **Zaawansowany C# i .NET** (grudzień 2026).

Uczestnicy rozwijają wspólną aplikację **AgentHub** — prostą platformę agentów (m.in. finansowy, techniczny, ryzyka i raportowy), która rośnie wraz z kolejnymi tematami szkolenia.

## Zakres szkolenia

1. **Delegates & Events** – delegaty, wyrażenia lambda, walidacja, formatowanie i zdarzenia.
2. **Asynchronous Programming** – async/await, Task, orkiestracja agentów, postęp, anulowanie i streaming.
3. **Parallel Programming** – lokalna baza wiedzy, równoległe przetwarzanie dokumentów, Parallel i PLINQ.
4. **Synchronization** – współdzielony budżet, blokady, semafory i operacje atomowe.
5. **Concurrent Collections & Channels** – cache, kolejki zadań, sesje użytkowników i workery.
6. **HTTP & Resilience** – HttpClient, IHttpClientFactory, handlery i odporność na awarie.

Każdy temat wprowadza nowe wymaganie biznesowe, które uzasadnia użycie danego mechanizmu C# lub .NET.

## Struktura

- `AgentHub.sln` – rozwiązanie.
- `src/AgentHub/` – projekt aplikacji (kod startowy).
- `docs/` – dokumentacja.

## Wymagania

- .NET 10 SDK

## Uruchomienie

```bash
dotnet run --project src/AgentHub
```

## Stan startowy

Kod startowy to punkt wyjścia pracy na zajęciach. Po uruchomieniu aplikacja synchronicznie „wysyła” raport (symulacja `Thread.Sleep` przez 4 sekundy), a następnie wyświetla komunikat o dodatkowej pracy i czas wykonania. Zadaniem uczestników jest przepisanie tego scenariusza na kolejne mechanizmy platformy.
