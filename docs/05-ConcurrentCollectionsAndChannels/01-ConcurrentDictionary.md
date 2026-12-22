# Lekcja 01 – Cache odpowiedzi agentów

**Projekt:** AgentHub (`src/AgentHub`)
**Cel:** Zapamiętać odpowiedź modelu AI dla danego promptu i zwracać ją bez ponownego wywołania dostawcy, bezpiecznie przy wielu wątkach.

## 1. Wymaganie biznesowe

Trzech agentów (finansowy, ryzyka, techniczny) często zadaje modelowi AI to samo pytanie. Każde zapytanie kosztuje czas i pieniądze, a odpowiedź na identyczny prompt nie zmienia się w ciągu sesji.

Wymagania:

- odpowiedź dla danego promptu jest pobierana od dostawcy tylko raz,
- kolejne identyczne prompty dostają zapamiętaną odpowiedź,
- wielu agentów może korzystać z cache'u równolegle bez uszkodzenia danych,
- błędne zapytanie nie może zostać zapamiętane na zawsze.

## 2. Zastanów się

**Pytanie:** Dlaczego zwykły `Dictionary<string, string>` z `if (!dict.ContainsKey(prompt))` nie nadaje się do cache'u współdzielonego przez agentów działających równolegle?

**Odpowiedź:** Sprawdzenie `ContainsKey` i dodanie wpisu to dwie osobne operacje. Dwa wątki mogą jednocześnie uznać, że klucza brak, i oba wykonają zapytanie, a `Dictionary` podczas równoległego zapisu może nawet ulec uszkodzeniu. `ConcurrentDictionary` gwarantuje bezpieczny dostęp do pojedynczych operacji, ale złożona sekwencja nadal wymaga właściwej metody (np. `GetOrAdd`).

## 3. Stan początkowy

- `src/AgentHub/Agents/AiClient.cs` ma `SendAsync(prompt, token)`, które za każdym razem wysyła `PostAsync` do `/generate`.
- Limit równoległości (`SemaphoreSlim(2, 2)`) z lekcji 05 modułu 04 nadal działa, ale nie ogranicza liczby zapytań, tylko ich równoległość.
- Każde wywołanie `SendAsync` z tym samym promptem jest traktowane jak nowe, więc trzy agenty wysyłają trzy identyczne zapytania.

Ten kod działa, ale nie wykorzystuje faktu, że odpowiedź dla tego samego promptu jest powtarzalna.

## 4. Zmiany w kodzie

**Krok 1. Prosty cache z `ConcurrentDictionary`.** Utwórz `src/AgentHub/Agents/AiResponseCache.cs`:

```csharp
using System.Collections.Concurrent;

namespace AgentHub.Agents;

public class AiResponseCache
{
    private readonly ConcurrentDictionary<string, string> _responses = new(StringComparer.Ordinal);

    public bool TryGet(string prompt, out string? response)
        => _responses.TryGetValue(prompt, out response);

    public bool TryAdd(string prompt, string response)
        => _responses.TryAdd(prompt, response);
}
```

**Krok 2. Jednokrotne wykonanie fabryki.** `GetOrAdd(key, factory)` może wykonać `factory` więcej niż raz, gdy dwa wątki trafią w pusty klucz jednocześnie. Zamiast przechowywać wynik, przechowujemy `Lazy<Task<string>>`. Tworzenie obiektu `Lazy` jest tanie, a zapytanie uruchamia się dopiero przy `Value`:

```csharp
using System.Collections.Concurrent;

namespace AgentHub.Agents;

public class AiResponseCache
{
    private readonly ConcurrentDictionary<string, Lazy<Task<string>>> _cache = new(StringComparer.Ordinal);

    public Task<string> GetOrFetchAsync(string prompt, Func<string, Task<string>> fetch)
    {
        Lazy<Task<string>> entry = _cache.GetOrAdd(prompt, p => new Lazy<Task<string>>(() => fetch(p)));

        return entry.Value;
    }

    public void Remove(string prompt) => _cache.TryRemove(prompt, out _);
}
```

**Krok 3. Podłączenie do klienta.** W `AiClient.cs` dodaj pole `private readonly AiResponseCache _cache = new();` i zmień publiczną metodę. Dotychczasową treść przenieś do metody prywatnej `FetchAsync`:

```csharp
public Task<string> SendAsync(string prompt, CancellationToken token = default)
    => _cache.GetOrFetchAsync(prompt, p => FetchAsync(p, token));
```

**Krok 4. Statystyka trafień.** Dodaj w `AiResponseCache` licznik zapytań z `AddOrUpdate`:

```csharp
private readonly ConcurrentDictionary<string, int> _requests = new(StringComparer.Ordinal);

public void CountRequest(string prompt)
    => _requests.AddOrUpdate(prompt, 1, (_, count) => count + 1);
```

**Krok 5. Test.** W `Program.cs` wyślij ten sam prompt trzy razy równolegle (`Task.WhenAll`) i sprawdź w logach, ile razy pojawia się komunikat `HTTP Request`.

## 5. Oczekiwany rezultat

- Dla identycznego promptu komunikat `HTTP Request` pojawia się jeden raz, a kolejne wywołania zwracają tę samą odpowiedź.
- Dla różnych promptów każdy klucz ma osobny wpis.
- Liczba zapytań do dostawcy przy równoległych, identycznych wywołaniach jest równa 1 w wersji z `Lazy` (w wersji prostej może być większa, zależnie od maszyny i momentu startu wątków).

**Pytanie:** Dlaczego `Lazy<Task<string>>` nie wykona zapytania HTTP już w momencie wywołania `GetOrAdd`?

**Odpowiedź:** `Lazy<T>` odracza wykonanie fabryki do momentu odczytu `Value`. Nawet jeśli `GetOrAdd` przy wyścigu utworzy kilka obiektów `Lazy`, tylko jeden z nich zostanie zapisany w słowniku, a jego `Value` wykona zapytanie raz.

## 6. Diagram

![Cache odpowiedzi: GetOrAdd](Diagrams/01-cache.svg)

Dwa wywołania z tym samym kluczem: API wołane raz, drugi agent dostaje wynik z pamięci.

## 7. Pułapki

- **Fabryka w `GetOrAdd` nie jest gwarantowana jako jednorazowa.** Dla kosztownych operacji opakuj wynik w `Lazy`.
- **Zapamiętany błąd.** Jeśli zadanie zakończy się wyjątkiem, `Task` zostanie w cache jako nieudany. Usuń wpis (`Remove`) po błędzie, inaczej każdy kolejny identyczny prompt dostanie ten sam wyjątek.
- **Token pierwszego wywołania.** `FetchAsync` używa tokenu z pierwszego wywołania. Jeśli ten token zostanie anulowany, wszyscy oczekujący na ten sam prompt dostaną anulowanie. Rozważ osobny token dla pobierania.
- **Brak limitu rozmiaru.** Cache rośnie bez końca. Dla produkcji potrzebna jest polityka wygaśnięcia; tu pokazujemy mechanizm, nie pełną politykę.

## 8. Podsumowanie

- `ConcurrentDictionary` bezpiecznie obsługuje równoległe operacje na pojedynczych kluczach.
- `GetOrAdd` z fabryką może uruchomić fabrykę więcej niż raz; przechowanie `Lazy` gwarantuje jedno wykonanie.
- `AddOrUpdate` łączy dodanie i aktualizację w jednej operacji atomowej dla klucza.
- Cache wymaga obsługi błędów: nieudany wynik nie może zostać zapamiętany.

## 9. Dalej

Lekcja 02 – [Kolejka raportów do wysłania](02-ConcurrentQueue.md): raporty trafiają do kolejki FIFO i są wysyłane w kolejności zgłoszenia.
