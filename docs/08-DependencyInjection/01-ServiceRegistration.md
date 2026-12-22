# 01. Rejestracja usług

## Wymaganie biznesowe

Agent techniczny potrzebuje klienta AI (`IAiClient`). Klient ma być tworzony w jednym miejscu, a agenci mają go tylko dostać. Ręczne `new AiClient(...)` w każdym agencie utrudnia zmianę implementacji i testowanie.

## Stan początkowy

```csharp
var client = new AiClient(new HttpClient { BaseAddress = new Uri("https://ai.example.com") });
var agent = new TechnicalAgent(client);
```

Każde miejsce, które potrzebuje klienta, musi znać jego konkretną klasę i sposób budowy.

## Rozwiązanie

Rejestrujemy usługi w kontenerze, a potem pobieramy je tam, gdzie są potrzebne:

```csharp
var services = new ServiceCollection();

services.AddHttpClient<IAiClient, AiClient>(client =>
{
    client.BaseAddress = new Uri("https://ai.example.com");
});

services.AddScoped<AgentSession>();

using var provider = services.BuildServiceProvider();

IAiClient client = provider.GetRequiredService<IAiClient>();
```

- `ServiceCollection` to lista rejestracji (opis, jak zbudować obiekt).
- `BuildServiceProvider()` tworzy kontener z tej listy.
- `GetRequiredService<T>()` zwraca usługę albo rzuca wyjątek, jeśli nie została zarejestrowana. Wersja `GetService<T>()` zwraca `null`, co ukrywa błąd konfiguracji.

## Zasada

Kod zależy od interfejsu (`IAiClient`), a nie od implementacji. Kontener wie, którą klasę użyć i jak ją zbudować, więc zmiana implementacji wymaga zmiany jednej linii rejestracji.

> To realizacja zasady **Dependency Inversion Principle** (DIP) z SOLID.

## Diagram

![Rejestracja i rozwiązanie zależności](Diagrams/01-registration.svg)

Kontener zna tylko rejestrację. Agent pobiera `IAiClient`, a kontener buduje `AiClient` razem z jego zależnościami.

## Podsumowanie

Rejestracja opisuje, *co* ma być dostępne. Kontener decyduje, *kiedy* i *jak* to utworzyć. Kolejna lekcja pokazuje, jak długo taki obiekt żyje.
