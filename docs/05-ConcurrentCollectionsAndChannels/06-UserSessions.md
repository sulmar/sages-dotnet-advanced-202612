# Lekcja 06 – Sesje użytkowników

**Projekt:** AgentHub (`src/AgentHub`)
**Cel:** Przechowywać sesje użytkowników w `ConcurrentDictionary`, wygaszać je po czasie bezczynności i sprzątać okresowo, bez zewnętrznych pakietów.

## 1. Wymaganie biznesowe

Użytkownicy korzystają z AgentHub przez kilka minut i przerywają pracę. Ich sesja ma wygasać po 15 minutach bezczynności, a pamięć nie może rosnąć z każdym zalogowaniem. Sesje są odnawiane przy każdym zapytaniu. Odczyty są częste, zapisy rzadsze, a wielu użytkowników działa równolegle.

Wymagania:

- sesja jest odnawiana przy każdym zapytaniu użytkownika,
- sesja bez aktywności przez 15 minut przestaje być aktywna,
- nieaktywne sesje są usuwane okresowo w tle,
- sprzątanie nie usuwa sesji, która właśnie została odnowiona.

## 2. Zastanów się

**Pytanie:** Dlaczego samo sprawdzanie wygaśnięcia przy odczycie nie wystarcza i potrzebne jest też okresowe sprzątanie?

**Odpowiedź:** Sesja, której nikt już nie odczyta, nigdy nie zostanie sprawdzona, więc zajmuje pamięć w nieskończoność. Okresowe sprzątanie usuwa takie wpisy, nawet gdy nikt o nie nie pyta.

## 3. Stan początkowy

- AgentHub nie przechowuje informacji o użytkownikach; każde zapytanie jest niezależne.
- `Program.cs` nie ma pojęcia identyfikatora użytkownika ani czasu ostatniej aktywności.
- Brak mechanizmu wygaśnięcia oznacza, że dodanie sesji bez sprzątania prowadziłoby do wycieku pamięci.

## 4. Zmiany w kodzie

**Krok 1.** Utwórz `src/AgentHub/SessionStore.cs`:

```csharp
using System.Collections.Concurrent;

namespace AgentHub;

public sealed record UserSession(string UserId, DateTime LastSeenUtc);

public sealed class SessionStore : IAsyncDisposable
{
    private readonly ConcurrentDictionary<string, UserSession> _sessions = new(StringComparer.Ordinal);
    private readonly TimeSpan _timeToLive;
    private readonly CancellationTokenSource _cts = new();
    private readonly Task _cleanupTask;

    public SessionStore(TimeSpan timeToLive, TimeSpan cleanupInterval)
    {
        _timeToLive = timeToLive;
        _cleanupTask = CleanupLoopAsync(cleanupInterval, _cts.Token);
    }

    public void Touch(string userId)
    {
        var now = DateTime.UtcNow;

        _sessions.AddOrUpdate(userId,
            _ => new UserSession(userId, now),
            (_, _) => new UserSession(userId, now));
    }

    public bool IsActive(string userId)
        => _sessions.TryGetValue(userId, out var session)
           && DateTime.UtcNow - session.LastSeenUtc <= _timeToLive;

    public int Count => _sessions.Count;

    public void RemoveExpired()
    {
        var now = DateTime.UtcNow;

        foreach (var (userId, session) in _sessions)
        {
            if (now - session.LastSeenUtc > _timeToLive)
            {
                // Usuwa tylko wtedy, gdy wpis nadal jest tym samym obiektem
                _sessions.TryRemove(new KeyValuePair<string, UserSession>(userId, session));
            }
        }
    }

    private async Task CleanupLoopAsync(TimeSpan interval, CancellationToken token)
    {
        using var timer = new PeriodicTimer(interval);

        try
        {
            while (await timer.WaitForNextTickAsync(token))
            {
                RemoveExpired();
            }
        }
        catch (OperationCanceledException)
        {
            // zamknięcie sklepu sesji
        }
    }

    public async ValueTask DisposeAsync()
    {
        await _cts.CancelAsync();
        await _cleanupTask;
        _cts.Dispose();
    }
}
```

**Krok 2.** W `Program.cs` utwórz sklep z TTL 15 minut i sprzątaniem co 30 sekund, a sesje odnawiaj przy każdym zapytaniu:

```csharp
await using var sessions = new SessionStore(TimeSpan.FromMinutes(15), TimeSpan.FromSeconds(30));

sessions.Touch("user-1");
sessions.Touch("user-2");
```

**Krok 3.** Dla eksperymentu skróć TTL do 2 sekund i interwał sprzątania do 1 sekundy. Dodaj `Task.Delay(3000)` i sprawdź `sessions.Count` oraz `IsActive("user-1")`.

## 5. Oczekiwany rezultat

- Po `Touch` użytkownik jest aktywny przez czas TTL od ostatniego odnowienia.
- Po przekroczeniu TTL `IsActive` zwraca `false`, nawet zanim sprzątanie usunie wpis.
- Okresowe sprzątanie zmniejsza `Count`, gdy wpisy wygasną.
- Dokładny moment usunięcia zależy od interwału i od maszyny.

**Pytanie:** Dlaczego w `RemoveExpired` używamy wersji `TryRemove(KeyValuePair)`, a nie `TryRemove(userId, out _)`?

**Odpowiedź:** Wersja z parą klucz–wartość usuwa wpis tylko wtedy, gdy wartość w słowniku nadal jest tym samym obiektem. Gdy między odczytem a usunięciem użytkownik odnowi sesję, nowy obiekt zostanie zachowany, a nie usunięty przez pomyłkę.

## 6. Diagram

![Sesje z wygaśnięciem](Diagrams/06-sessions.svg)

Sesja wygasa po 15 minutach bez aktywności. Każde zapytanie ją odnawia, a sprzątanie co 5 minut usuwa wygasłe wpisy.

## 7. Pułapki

- **Usunięcie odnowionej sesji.** Sprzątanie, które sprawdza wygaśnięcie, a potem usuwa klucz, może skasować świeżo odnowioną sesję. Używaj `TryRemove(KeyValuePair)`.
- **`Count` nie jest migawką.** Liczba sesji w chwili odczytu może już być nieaktualna. Nie opieraj na niej decyzji o limicie bez dodatkowej synchronizacji.
- **Zapomniane zatrzymanie pętli.** `PeriodicTimer` działa w tle; bez `DisposeAsync` pętla nie kończy się przy zamknięciu aplikacji.
- **Zbyt częste sprzątanie.** Interwał krótszy niż potrzeba zwiększa obciążenie, a dłuższy zwiększa zużycie pamięci. Dobierz go do TTL.

## 8. Podsumowanie

- `ConcurrentDictionary` przechowuje sesje bez zewnętrznego cache'u.
- `AddOrUpdate` odnawia sesję atomowo dla jednego klucza.
- Wygaśnięcie sprawdza się przy odczycie, a sprzątanie w tle usuwa nieaktywne wpisy.
- `TryRemove(KeyValuePair)` chroni przed usunięciem sesji odnowionej w międzyczasie.

## 9. Dalej

Lekcja 07 – [Dobór kolekcji i pułapki](07-CollectionChoice.md): porównamy `ConcurrentDictionary`, `lock` z zwykłą kolekcją i kolejki, aby wybrać narzędzie do wzorca dostępu.
