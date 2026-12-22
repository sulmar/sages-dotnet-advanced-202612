# Lekcja 05 – Najszybsza odpowiedź

**Projekt:** `src/AgentHub`
**Cel:** użyć `Task.WhenAny` do wyboru pierwszego zakończonego zadania i obsłużyć sytuację, w której pierwsze zakończenie jest błędem.

## 1. Cel lekcji

Zobaczysz, jak nie czekać na wszystkie operacje, tylko reagować na pierwszą, która się zakończy. Dowiesz się, że `WhenAny` nie zwraca wyniku, tylko zadanie, i że zakończenie nie oznacza sukcesu.

## 2. Wymaganie biznesowe

Użytkownik chce jak najszybciej zobaczyć odpowiedź. Ten sam prompt wysyłamy do trzech agentów, z których każdy korzysta z innego modelu (GPT, Claude, Gemini). Wystarczy pierwsza udana odpowiedź.

- GPT: 5 s.
- Claude: 2 s.
- Gemini: 4 s.
- Wysyłka raportu: 4 s.

Czasy są modelowe, zgodne z diagramem 05a. W repozytorium nie ma jeszcze agentów GPT, Claude i Gemini. Każdy byłby osobną implementacją `IAgent`. Kod w tej lekcji jest szkicem do ćwiczenia.

## 3. Zastanów się

**Pytanie:** czy trzeba czekać na wszystkie trzy odpowiedzi, żeby rozpocząć wysyłkę? Po ilu sekundach można ją rozpocząć?

**Odpowiedź:** nie. Wystarczy pierwsza udana odpowiedź, czyli Claude po 2 s. Odpowiedzi GPT i Gemini nie są już potrzebne.

## 4. Stan początkowy

Punktem wyjścia jest `CompositeAgent` z lekcji 04. Czeka na wszystkie agenty przez `Task.WhenAll`, więc najwolniejszy wyznacza czas:

```csharp
string[] results = await Task.WhenAll(agents.Select(a => a.GenerateAsync(prompt, token)));
```

**Ograniczenie:** użytkownik czeka 5 s na GPT, choć odpowiedź była gotowa po 2 s.

**Pytanie:** co zmieni się, jeśli zamiast `WhenAll` użyjemy czegoś, co kończy się przy pierwszym zadaniu?

**Odpowiedź:** dostaniemy wynik wcześniej, ale trzeba obsłużyć fakt, że pierwsze zakończenie może być błędem.

## 5. Diagram oczekiwanego zachowania

![Fastest response](Diagrams/05a-fastest-response.svg)

![First failure](Diagrams/05b-first-failure.svg)

Diagram 05a pokazuje pierwszy sukces (Claude, 2 s). Diagram 05b pokazuje przypadek, w którym Claude zawodzi po 2 s, a wybrana zostaje odpowiedź Gemini (4 s).

## 6. Zmiany w kodzie

### Szkic: `FastestResponseAgent`

`Task.WhenAny` zwraca `Task<Task<T>>`. Zewnętrzne zadanie kończy się, gdy dowolne z przekazanych zadań się zakończy. Jego wynik to zadanie, które skończyło się jako pierwsze. Dlatego potrzebny jest kolejny `await`:

```csharp
public class FastestResponseAgent(params IAgent[] agents) : IAgent
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        var pending = agents.Select(a => a.GenerateAsync(prompt, token)).ToList();

        Task<string> finished = await Task.WhenAny(pending);

        return await finished;
    }
}
```

Ta wersja zakłada, że pierwsze zakończenie jest sukcesem. Gdy nie jest, potrzebna jest pętla.

### Obsługa pierwszego błędu

```csharp
public async Task<string> GenerateAsync(string prompt, CancellationToken token)
{
    var pending = agents.Select(a => a.GenerateAsync(prompt, token)).ToList();

    while (pending.Count > 0)
    {
        Task<string> finished = await Task.WhenAny(pending);
        pending.Remove(finished);

        if (finished.IsCompletedSuccessfully)
        {
            return await finished;
        }

        "Agent failed, waiting for the next response.".WriteLine(MessageType.Error);
    }

    throw new InvalidOperationException("Żaden agent nie zwrócił poprawnej odpowiedzi.");
}
```

## 7. Oczekiwany rezultat

Przy scenariuszu z diagramu 05b, z czasami orientacyjnymi:

```
[00.003s] [#01] Prompt: ...
[02.010s] [#04] Agent failed, waiting for the next response.
[04.012s] [#05] Report sent: ...
[08.015s] [#01] Elapsed: 8.01s
```

Wynik to około 8 s: Gemini odpowiada po 4 s, a wysyłka trwa 4 s. Odpowiedź GPT (5 s) nie jest już potrzebna.

## 8. Pułapki

- **`WhenAny` nie rzuca wyjątku.** Zadanie kończy się, gdy dowolne z nich się zakończy: z sukcesem, błędem albo anulowaniem. Sprawdź `IsCompletedSuccessfully` przed użyciem wyniku.
- **Brak `Remove`.** Bez usunięcia zakończonego zadania `WhenAny` zwraca je w kółko i pętla się nie kończy.
- **Przegrane zadania działają dalej.** `WhenAny` nie anuluje pozostałych. Anulowanie omawiamy w lekcji 06.

## 9. Podsumowanie

| Cecha | `Task.WhenAll` (lekcja 04) | `Task.WhenAny` (lekcja 05) |
|---|---|---|
| Kiedy się kończy | Po zakończeniu wszystkich zadań | Po zakończeniu pierwszego z nich |
| Co zwraca | Tablicę wyników w kolejności argumentów | Zadanie, które zakończyło się jako pierwsze |
| Błąd | Wyjątek po zakończeniu wszystkich zadań | Wyjątek dopiero przy `await` na zwycięzcy |

- `WhenAny` wybiera pierwsze zakończone zadanie, niezależnie od wyniku.
- Po `WhenAny` potrzebny jest `await`, żeby odebrać wynik lub wyjątek.
- Pierwsze zakończenie nie musi być poprawne. Jeśli wymaganie to dopuszcza, wybierz kolejną udaną odpowiedź.

## 10. Dalej

Lekcja 06: po wybraniu odpowiedzi pozostali agenci nie powinni dalej pracować, a użytkownik powinien móc przerwać generowanie.

[Przejdź do lekcji 06 – Anulowanie](06-Cancellation.md)
