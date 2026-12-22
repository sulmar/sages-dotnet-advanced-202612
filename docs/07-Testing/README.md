# Moduł 07 – Testy

## O module

Moduł pokazuje, jak sprawdzać kod aplikacji **AgentHub** testami jednostkowymi w xUnit. Testujemy agentów i harmonogram raportów bez prawdziwego AI i bez czekania na rzeczywisty czas: zależności zastępujemy prostymi implementacjami (podwójnikami), a czas sterujemy przez `FakeTimeProvider`.

Testy pokrywają ten sam scenariusz biznesowy co poprzednie moduły: generowanie raportu z analiz agentów i cykliczne wysyłanie raportów. Do testów integracyjnych całej aplikacji (`WebApplicationFactory`) wracamy w module 08.

## Cele edukacyjne

Po zakończeniu modułu potrafisz:

- napisać test jednostkowy w xUnit (`[Fact]`) w układzie Arrange–Act–Assert,
- nazwać test w konwencji `{Metoda}_{Scenariusz}_{OczekiwaneZachowanie}`,
- zastąpić zależność podwójnikiem (fake) i sprawdzić, co zostało wywołane,
- sterować czasem w testach przez `TimeProvider` i `FakeTimeProvider.Advance`, zamiast `Thread.Sleep`,
- napisać test metody asynchronicznej (`async Task`, `await`, timeout) bez blokowania wątku,
- sprawdzić wyjątek i anulowanie (`Assert.ThrowsAnyAsync`, `IsCanceled`) i odróżnić je od błędu.

## Lekcje

| # | Lekcja | Plik |
| --- | --- | --- |
| 01 | Testy jednostkowe i konwencja nazw | [01-UnitTests.md](01-UnitTests.md) |
| 02 | Podwójniki zależności | [02-TestDoubles.md](02-TestDoubles.md) |
| 03 | Testowanie metod asynchronicznych | [03-AsyncTests.md](03-AsyncTests.md) |
| 04 | Testowanie wyjątków i anulowania | [04-ExceptionTests.md](04-ExceptionTests.md) |
| 05 | Czas w testach | [05-VirtualTime.md](05-VirtualTime.md) |

Lekcje rozwijają się kolejno: najpierw pojedynczy test, potem zastąpienie zależności, operacje asynchroniczne i wyjątki, a na końcu sterowanie czasem, które te testy wykorzystują.

## Diagramy

- [01-arrange-act-assert.svg](Diagrams/01-arrange-act-assert.svg) – fazy testu i nazwa (lekcja 01).
- [02-test-doubles.svg](Diagrams/02-test-doubles.svg) – podwójniki zamiast prawdziwego agenta (lekcja 02).
- [03-async-tests.svg](Diagrams/03-async-tests.svg) – oczekiwanie na wynik z limitem czasu (lekcja 03).
- [04-exceptions.svg](Diagrams/04-exceptions.svg) – błąd kontra anulowanie (lekcja 04).
- [05-virtual-time.svg](Diagrams/05-virtual-time.svg) – czas rzeczywisty kontra wirtualny (lekcja 05).

## Wymagania

- .NET 10 SDK (`dotnet --version` powinno zwrócić wersję 10.x).
- Pakiety z `tests/AgentHub.Tests/AgentHub.Tests.csproj`: `xunit`, `Microsoft.NET.Test.Sdk`, `Microsoft.Extensions.TimeProvider.Testing`, `coverlet.collector`.

## Uruchomienie

Z katalogu głównego repozytorium:

```bash
dotnet test tests/AgentHub.Tests
```

## Pliki, z którymi pracujemy

- `tests/AgentHub.Tests/ReportAgentTests.cs` – testy `ReportAgent`: wynik, błąd agenta, anulowanie i raportowanie postępu.
- `tests/AgentHub.Tests/ReportSchedulerTests.cs` – test cyklicznego harmonogramu z wirtualnym czasem.
- `tests/AgentHub.Tests/ScopeTests.cs` – testy czasów życia usług (lekcja modułu 08).
- `src/AgentHub/Agents/ReportAgent.cs` – testowany agent raportu.
- `src/AgentHub/ReportScheduler.cs` – testowany harmonogram z `PeriodicTimer`.

## Pojęcia w grafie wiedzy

- [[Pojecia/Anulowanie|Anulowanie]]
- [[Pojecia/Czas i limity|Czas i limity]]
- [[Pojecia/Testy jednostkowe|Testy jednostkowe]]
- [[Pojecia/Zadania i async|Zadania i async]]
