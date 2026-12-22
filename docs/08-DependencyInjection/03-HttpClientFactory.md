# 03. Klient HTTP

## Wymaganie biznesowe

`AiClient` wysyła prompty do zewnętrznego API AI. Adres bazowy ma być ustawiony w jednym miejscu, a w testach i w symulacji odpowiedź ma pochodzić z podmienionego handlera, bez prawdziwej sieci.

## Stan początkowy

Ręczne `new HttpClient()` w każdej klasie prowadzi do wyczerpywania gniazd, a konfiguracja (adres, nagłówki, handler) rozprasza się po kodzie.

## Rozwiązanie

`AddHttpClient` rejestruje typowany klient, który dostaje `HttpClient` z fabryki:

```csharp
services.AddHttpClient<IAiClient, AiClient>(client =>
{
    client.BaseAddress = new Uri("https://ai.example.com");
})
.ConfigurePrimaryHttpMessageHandler<SimulatedHttpMessageHandler>();

services.AddTransient<SimulatedHttpMessageHandler>();
```

- Konstruktor `AiClient(HttpClient httpClient)` dostaje gotowy, skonfigurowany klient.
- `ConfigurePrimaryHttpMessageHandler` podmienia handler, który normalnie wysyła żądanie przez sieć. Tutaj jest to `SimulatedHttpMessageHandler`, który zwraca symulowaną odpowiedź.
- Sam handler też jest zarejestrowany w kontenerze, więc fabryka może go utworzyć.

## Dlaczego to ważne

Klasa `AiClient` nie wie, czy działa na prawdziwym API, czy na symulacji. Zmiana zachowania wymaga zmiany rejestracji, a nie kodu klienta.

## Diagram

![AddHttpClient: fabryka i handler](Diagrams/03-httpclient.svg)

`AiClient` dostaje `HttpClient` z fabryki. W symulacji handler zastępuje warstwę sieciową.

## Podsumowanie

`AddHttpClient` łączy trzy rzeczy: konfigurację adresu, zarządzanie czasem życia połączeń i możliwość podmiany handlera. Klasa klienta dostaje tylko `HttpClient` i nie zajmuje się resztą.
