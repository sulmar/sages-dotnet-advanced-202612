# Moduł 08 – Dependency Injection

## O module

Moduł pokazuje, jak składać aplikację z luźno powiązanych elementów: rejestrację usług w kontenerze `ServiceCollection`, czasy życia (`Transient`, `Scoped`, `Singleton`), typowanego klienta HTTP (`AddHttpClient`), dekorator z biblioteki Scrutor oraz testy integracyjne z `WebApplicationFactory`.

Pracujemy na tej samej aplikacji **AgentHub**. Klient AI (`IAiClient`), sesja agenta (`AgentSession`) i agenci nie tworzą swoich zależności sami. Ich konfiguracją zajmuje się kontener, a kod korzysta tylko z interfejsów.

## Cele edukacyjne

Po zakończeniu modułu potrafisz:

- zarejestrować usługi w `ServiceCollection` i pobrać je przez `GetRequiredService<T>()`,
- wybrać czas życia usługi (`Transient`, `Scoped`, `Singleton`) i przewidzieć, czy dwa miejsca dostaną ten sam obiekt,
- wyjaśnić, dlaczego singleton nie powinien trzymać zależności scoped i jak to wykryć (`ValidateScopes`),
- zarejestrować klienta HTTP przez `AddHttpClient` i podmienić jego handler w symulacji,
- dodać cache jako dekorator (`Decorate`) bez zmiany klasy bazowej,
- przetestować aplikację przez `WebApplicationFactory` i nadpisać rejestracje w `ConfigureTestServices`.

## Lekcje

| # | Lekcja | Plik |
| --- | --- | --- |
| 01 | Rejestracja usług | [01-ServiceRegistration.md](01-ServiceRegistration.md) |
| 02 | Cykl życia usług | [02-Lifetimes.md](02-Lifetimes.md) |
| 03 | Klient HTTP | [03-HttpClientFactory.md](03-HttpClientFactory.md) |
| 04 | Dekorator | [04-Decorator.md](04-Decorator.md) |
| 05 | Testy integracyjne | [05-IntegrationTests.md](05-IntegrationTests.md) |

Kolejne lekcje rozwijają poprzednie: nie zaczynaj od czystego projektu, tylko od stanu, który zostawiła poprzednia lekcja.

## Diagramy

- [01-registration.svg](Diagrams/01-registration.svg) – rozwiązanie `IAiClient` (lekcja 01).
- [02-lifetimes.svg](Diagrams/02-lifetimes.svg) – singleton i scope (lekcja 02).
- [03-httpclient.svg](Diagrams/03-httpclient.svg) – `HttpClient` i handler (lekcja 03).
- [04-decorator.svg](Diagrams/04-decorator.svg) – łańcuch dekoratora (lekcja 04).
- [05-integration-tests.svg](Diagrams/05-integration-tests.svg) – nadpisanie rejestracji w teście (lekcja 05).

## Wymagania

- .NET 10 SDK (`dotnet --version` powinno zwrócić wersję 10.x).
- Pakiety z `src/AgentHub/AgentHub.csproj`: `Microsoft.Extensions.DependencyInjection`, `Microsoft.Extensions.Http`, `Scrutor`.
- Do testów integracyjnych: `Microsoft.AspNetCore.Mvc.Testing` (projekt `tests/AgentHub.IntegrationTests`).

## Uruchomienie

Z katalogu głównego repozytorium:

```bash
dotnet run --project src/AgentHub
```

Aplikacja wypisuje w konsoli identyfikatory dwóch sesji w scope oraz informację, czy to ten sam obiekt. Testy uruchamiamy poleceniem:

```bash
dotnet test
```

## Pliki, z którymi pracujemy

- `src/AgentHub/Program.cs` – rejestracja usług konsoli: `AddHttpClient`, `Decorate`, `AddScoped`, demonstracja scope.
- `src/AgentHub/Agents/IAiClient.cs` i `AiClient.cs` – interfejs klienta AI i jego implementacja korzystająca z `HttpClient`.
- `src/AgentHub/Agents/CacheAiClient.cs` – dekorator z cache odpowiedzi.
- `src/AgentHub/SimulatedHttpMessageHandler.cs` – symulowany handler HTTP, podmieniany w rejestracji.
- `src/AgentHub/Agents/AgentSession.cs` – klasa, na której pokazujemy czasy życia.
- `src/AgentHub.Api/Program.cs` – `AddScoped<AgentSession>()` i endpoint `/api/sessions` w API.
- `tests/AgentHub.Tests/ScopeTests.cs` – testy czasów życia bez serwera HTTP.
- `tests/AgentHub.IntegrationTests/WebApiTests.cs` – testy całej aplikacji przez `WebApplicationFactory`.

## Pojęcia w grafie wiedzy

- [[Pojecia/Dekorator|Dekorator]]
- [[Pojecia/Kontener i czas życia|Kontener i czas życia]]
- [[Pojecia/Testy jednostkowe|Testy jednostkowe]]
