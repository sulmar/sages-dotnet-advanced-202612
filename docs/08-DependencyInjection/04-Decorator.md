# 04. Dekorator

## Wymaganie biznesowe

Te same prompty wysyłane są wielokrotnie przez różnych agentów. Każde wywołanie do API AI kosztuje czas i pieniądze, więc odpowiedzi trzeba zapamiętać. Logika cache ma jednak nie zmieniać kodu `AiClient` ani agentów.

## Stan początkowy

`AiClient` wysyła każdy prompt do API. Nie ma żadnego cache.

## Dekorator

`CacheAiClient` implementuje ten sam interfejs i przyjmuje wewnętrzny klient w konstruktorze:

```csharp
public class CacheAiClient(IAiClient inner) : IAiClient
{
    private readonly ConcurrentDictionary<string, string> _cache = new();

    public async Task<string> SendAsync(string prompt, CancellationToken token = default)
    {
        if (_cache.TryGetValue(prompt, out var cached))
            return cached;

        var result = await inner.SendAsync(prompt, token);
        return _cache.GetOrAdd(prompt, result);
    }
}
```

Dekorator sprawdza cache, a w razie braku deleguje do `inner`.

## Rejestracja z Scrutor

Zwykłe `AddSingleton<IAiClient>(sp => new CacheAiClient(...))` zastąpiłoby rejestrację `AiClient`. Biblioteka Scrutor pozwala owinąć istniejącą rejestrację:

```csharp
services.Decorate<IAiClient, CacheAiClient>();
```

Po tej linii `IAiClient` wskazuje na `CacheAiClient`, który wewnątrz używa oryginalnego `AiClient` z `AddHttpClient`.

## Zasada

Dekorator implementuje ten sam interfejs co dekorowany obiekt, więc kod wywołujący go nie zauważa. Można nakładać kolejne dekoratory (logowanie, retry) bez zmiany klas bazowych.

## Diagram

![Dekorator: CacheAiClient owija AiClient](Diagrams/04-decorator.svg)

Agent wywołuje `IAiClient`, a `CacheAiClient` albo zwraca wynik z pamięci (hit), albo deleguje do `AiClient` (miss).

## Podsumowanie

Dekorator dodaje zachowanie wokół istniejącej usługi. Scrutor sprawia, że rejestracja pozostaje jedną linijką, a kolejność owijania wynika z kolejności `Decorate`.
