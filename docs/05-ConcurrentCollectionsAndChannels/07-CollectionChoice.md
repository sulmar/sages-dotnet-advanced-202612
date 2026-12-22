# Lekcja 07 – Dobór kolekcji i pułapki

**Projekt:** AgentHub (`src/AgentHub`)
**Cel:** Dobrać kolekcję i mechanizm synchronizacji do wzorca dostępu oraz rozpoznać pułapki kolekcji współbieżnych.

## 1. Wymaganie biznesowe

Zespół przegląda kod modułu i chce mieć jasną regułę: którą kolekcję użyć dla cache'u, kolejki, kanału i stanu, który musi zmieniać się razem. Każda zmiana musi być uzasadniona wzorcem dostępu, a nie przyzwyczajeniem. Wymagania:

- statystyki raportów (liczniki, lista ostatnich raportów) mają być spójne przy równoległych zapisach,
- przelew kwoty między dwoma kontami budżetowymi ma być atomowy jako całość,
- dokumentacja modułu musi wskazywać pułapki, które łatwo przeoczyć.

## 2. Zastanów się

**Pytanie:** Dlaczego `ConcurrentDictionary` nie zastąpi `lock` przy przelewie między dwoma kluczami?

**Odpowiedź:** Każda operacja na `ConcurrentDictionary` jest bezpieczna osobno, ale dwie operacje na różnych kluczach (odjęcie z jednego, dodanie do drugiego) nie tworzą jednej atomowej całości. Inny wątek może zobaczyć stan pośredni, dlatego potrzebna jest blokada obejmująca obie zmiany.

## 3. Stan początkowy

- Lekcje 01–06 dodały `ConcurrentDictionary` (cache i sesje), `ConcurrentQueue` (raporty), `BlockingCollection`, `Channel` i workery.
- `Budget.cs` (moduł 04) chroni saldo przez `lock (_gate)` z `System.Threading.Lock`.
- Brakuje jasnego wyboru: kiedy kolekcja współbieżna wystarcza, a kiedy lepsza jest zwykła kolekcja pod blokadą.

## 4. Zmiany w kodzie

**Krok 1. Pułapka: `Count` i `ToArray` w `ConcurrentDictionary`.** Dodaj eksperyment z równoległym zapisem i odczytem. Wynik `Count` lub `ToArray` odnosi się do stanu w chwili odczytu, ale nie jest gwarancją spójności z innymi operacjami w tym samym czasie:

```csharp
var stats = new ConcurrentDictionary<string, int>();

var writers = Enumerable.Range(0, 4).Select(i => Task.Run(() =>
{
    for (int n = 0; n < 1_000; n++)
    {
        stats.AddOrUpdate($"k{n}", 1, (_, v) => v + 1);
    }
}));

var snapshot = stats.ToArray(); // może nie odpowiadać jednemu momentu
$"Count w trakcie zapisu: {stats.Count}".WriteLine(MessageType.Diagnostic);

await Task.WhenAll(writers);
```

Nie używaj `Count` do decyzji typu "jeśli Count == 0, zrób X" bez dodatkowej synchronizacji.

**Krok 2. Pułapka: modyfikacja zwykłej kolekcji podczas iteracji.** Zwykły `Dictionary` nie chroni przed modyfikacją w trakcie `foreach`:

```csharp
var dict = new Dictionary<int, int> { [1] = 1, [2] = 2 };

foreach (var key in dict.Keys)
{
    dict[key + 10] = 0; // InvalidOperationException: Collection was modified
}
```

`ConcurrentDictionary` nie rzuca tym wyjątkiem, ale jego enumeracja nie jest migawką, a zmiany mogą być widoczne lub nie.

**Krok 3. Pułapka: złożona operacja na kilku kluczach.** Przelew jest niepodzielny tylko pod blokadą:

```csharp
using System.Threading;

public class TransferBudget
{
    private readonly Dictionary<string, decimal> _balances = new() { ["A"] = 100m, ["B"] = 0m };
    private readonly Lock _gate = new();

    public bool TryTransfer(string from, string to, decimal amount)
    {
        lock (_gate)
        {
            if (_balances[from] < amount) return false;

            _balances[from] -= amount;
            _balances[to] += amount;

            return true;
        }
    }
}
```

**Krok 4. Porównanie.** Zapisz w notatkach, która struktura odpowiada któremu wzorcowi (patrz tabela w sekcji 5).

## 5. Oczekiwany rezultat

Po lekcji uczestnik ma przy sobie regułę wyboru narzędzia:

| Wzorzec dostępu | Narzędzie |
|---|---|
| Wiele wątków, niezależne klucze, `GetOrAdd`, `AddOrUpdate` (cache, liczniki per klucz) | `ConcurrentDictionary` |
| FIFO bez blokowania, kolejka raportów | `ConcurrentQueue<T>` |
| Producent–konsument z ograniczeniem w kodzie synchronicznym | `BlockingCollection<T>` |
| Producent–konsument w kodzie asynchronicznym | `Channel<T>` |
| Kilka kluczy lub pól zmienianych razem, inwarianty między nimi | `lock` (`Lock`) + zwykła kolekcja |
| Rzadkie zapisy, prosty stan, mały ruch | `lock` + zwykła kolekcja (często prostsze i wystarczające) |

**Pytanie:** Kiedy zwykła kolekcja pod `lock` jest lepszym wyborem niż `ConcurrentDictionary`?

**Odpowiedź:** Gdy kilka operacji musi zmienić stan razem, np. przelew lub aktualizacja kilku pól zależnych od siebie, albo gdy rywalizacja jest mała i kod pod blokadą jest prosty. Blokada obejmuje wtedy całą logiczną operację, a nie pojedynczy klucz.

## 6. Diagram

![Dobór kolekcji](Diagrams/07-choice.svg)

Wybór kolekcji zależy od wzorca dostępu: cache, kolejka, kanał albo wspólny stan pod blokadą.

## 7. Pułapki

- **`Count` i `ToArray` nie są migawką atomową.** Przy równoległych zapisach wynik odpowiada stanowi w pewnym momencie, a nie spójnemu widokowi wszystkich operacji.
- **Modyfikacja zwykłej kolekcji podczas iteracji.** `Dictionary` i `List` rzucają wyjątek lub zachowują się nieprzewidywalnie. Zbieraj zmiany do osobnej listy i zastosuj je po pętli.
- **Sprawdzaj, potem zapisuj.** `if (!dict.ContainsKey(k)) dict[k] = v;` jest wyścigiem. Użyj `TryAdd` lub `GetOrAdd`.
- **Nie mieszaj mechanizmów na tym samym stanie.** Dostęp do jednej kolekcji przez `lock` w jednym miejscu i bez blokady w innym daje wyścig.

## 8. Podsumowanie

- Kolekcja współbieżna chroni pojedyncze operacje, a nie złożone sekwencje na wielu kluczach.
- Wybór zależy od wzorca dostępu: cache, kolejka, kanał lub stan pod blokadą.
- `Count`, `ToArray` i enumeracja nie są gwarancją spójnego stanu w danej chwili.
- Gdy kilka zmian musi być atomowych razem, sięgnij po `lock` i zwykłą kolekcję.

## 9. Dalej

Moduł 06 – [Reflection i atrybuty](../06-ReflectionAndAttributes/README.md): kolejny etap roadmapy, w którym AgentHub zyska mechanizmy odkrywania typów i metadanych.
