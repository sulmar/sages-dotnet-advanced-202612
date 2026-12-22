# Moduł 09 – CQRS

## O module

Moduł pokazuje, jak rozdzielić w aplikacji **AgentHub** operacje zmieniające stan od operacji tylko odczytujących. Generowanie raportu przez agenta AI jest komendą (`GenerateReportCommand`) i zapisuje dane. Pobieranie raportu jest zapytaniem (`GetReportQuery`) i zwraca płaski DTO. Każda strona ma własny obiekt i handler, a magazyn raportów jest wspólny.

> To realizacja wzorca **CQRS** (Command Query Responsibility Segregation).

## Cele edukacyjne

Po zakończeniu modułu potrafisz:

- wskazać, które operacje są komendami (zmieniają stan), a które zapytaniami (tylko odczyt),
- opisać przepływ żądania od REST API przez handler do bazy danych,
- wyjaśnić, dlaczego odczyt może używać innego modelu (DTO) niż zapis (model domenowy),
- prześledzić w kolejności wywołań parę `POST /reports` i `GET /reports/{id}`.

## Lekcje

| # | Lekcja | Plik |
| --- | --- | --- |
| 01 | Przepływ warstwowy (punkt wyjścia) | [01-LayeredFlow.md](01-LayeredFlow.md) |
| 02 | Podział na komendy i zapytania | [02-SplitReadWrite.md](02-SplitReadWrite.md) |
| 03 | Sekwencja komenda i zapytanie | [03-Sequence.md](03-Sequence.md) |

Lekcje rozwijają się kolejno: najpierw widzisz jeden serwis, potem jego rozdzielenie, a na końcu przebieg wywołań.

## Wymagania

- .NET 10 SDK (`dotnet --version` powinno zwrócić wersję 10.x).

## Uruchomienie

Z katalogu głównego repozytorium:

```bash
dotnet run --project src/AgentHub.Api
```

## Pliki, z którymi pracujemy

- `src/AgentHub.Api/Commands/GenerateReportCommand.cs` – komenda generowania raportu.
- `src/AgentHub.Api/CommandHandlers/GenerateReportCommandHandler.cs` – handler komendy, zapisuje raport w kontekście bazy.
- `src/AgentHub.Api/Program.cs` – rejestracja usług API.

Zapytanie `GetReportQuery` i jego handler są opisane w lekcjach, ale w kodzie repozytorium jeszcze ich nie ma.

## Pojęcia w grafie wiedzy

- [[Pojecia/CQRS|CQRS]]
