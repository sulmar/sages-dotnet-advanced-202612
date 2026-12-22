# Lekcja 11 – Buforowanie kontra strumieniowanie

**Projekt:** `src/AgentHub`
**Cel:** porównać `Task<List<T>>` (buforowanie całości) z `IAsyncEnumerable<T>` (strumieniowanie) i odbierać elementy przez `await foreach`.

## 1. Cel lekcji

Zobaczysz, że strumieniowanie zmienia moment, w którym użytkownik widzi pierwszy fragment, ale nie skraca całkowitego czasu. Poznasz `yield return` i `await foreach`.

## 2. Wymaganie biznesowe

Agent generuje odpowiedź w częściach. Użytkownik chce widzieć fragmenty na bieżąco, zamiast czekać na cały tekst. Wysyłka raportu nadal wymaga pełnej treści.

- Generowanie: 6 s, fragmenty co 1 s.
- Wysyłka pełnego raportu: 4 s.

Czasy są modelowe, zgodne z diagramami 11a i 11b.

## 3. Zastanów się

**Pytanie:** czy strumieniowanie skraca czas generowania?

**Odpowiedź:** nie. Całość nadal trwa 6 s. Zmienia się czas do pierwszego widocznego fragmentu: z 6 s na 1 s.

**Pytanie:** czy można nie trzymać całego wyniku w pamięci?

**Odpowiedź:** tak, jeśli fragmenty da się przetworzyć i odrzucić po drodze. Jeśli wysyłka wymaga pełnego tekstu, trzeba go złożyć, ale użytkownik widzi postęp wcześniej.

## 4. Stan początkowy

Stan po lekcji 09 to zadania zwracające jeden wynik. Odpowiedź agenta jest buforowana: metoda czeka na cały tekst, zanim cokolwiek zwróci.

```csharp
string report = await agent.GenerateAsync(prompt, token);
```

**Rezultat:** użytkownik nic nie widzi przez 6 s, a dopiero potem pojawia się cały tekst.

## 5. Diagramy oczekiwanego zachowania

![Buffered](Diagrams/11a-buffered.svg)

![Streaming](Diagrams/11b-streaming.svg)

Diagram 11a pokazuje cały tekst po 6 s. Diagram 11b pokazuje fragmenty 1–6 dostępne co sekundę.

![await foreach](Diagrams/11c-await-foreach.svg)

Diagram 11c pokazuje, jak `await foreach` pobiera kolejne fragmenty: producent wysyła `yield`, a konsument wyświetla każdy fragment, zanim zacznie czekać na następny.

## 6. Zmiany w kodzie

### Szkic: buforowanie – `Task<List<T>>`

Metoda zbiera wszystkie fragmenty i zwraca listę po zakończeniu:

```csharp
public async Task<List<string>> GenerateChunksAsync(string prompt, CancellationToken token)
{
    var chunks = new List<string>();

    for (var i = 1; i <= 6; i++)
    {
        await Task.Delay(TimeSpan.FromSeconds(1), token);

        chunks.Add($"fragment {i}");
    }

    return chunks;
}
```

### Szkic: strumieniowanie – `IAsyncEnumerable<T>`

Metoda iteratorowa z `yield return` zwraca fragmenty w miarę ich powstawania:

```csharp
public async IAsyncEnumerable<string> GenerateStreamAsync(
    string prompt,
    [EnumeratorCancellation] CancellationToken token = default)
{
    for (var i = 1; i <= 6; i++)
    {
        await Task.Delay(TimeSpan.FromSeconds(1), token);

        yield return $"fragment {i}";
    }
}
```

Konsument odbiera fragmenty przez `await foreach`:

```csharp
await foreach (string fragment in agent.GenerateStreamAsync(prompt).WithCancellation(token))
{
    fragment.WriteLine(MessageType.Progress);
}
```

**Pytanie:** dlaczego potrzebny jest `[EnumeratorCancellation]` i `WithCancellation(token)`?

**Odpowiedź:** token z `WithCancellation` trafia do iteratora dzięki atrybutowi `[EnumeratorCancellation]`. Bez tego anulowanie od konsumenta nie dociera do `Task.Delay` w środku metody.

## 7. Oczekiwany rezultat

Strumieniowanie, z czasami orientacyjnymi:

```
[01.004s] [#04] fragment 1
[02.006s] [#04] fragment 2
...
[06.012s] [#04] fragment 6
```

Pierwszy fragment po 1 s zamiast 6 s. Całość nadal po 6 s.

## 8. Pułapki

- **Leniwość.** Wywołanie `GenerateStreamAsync(prompt)` bez `await foreach` nic nie robi. Iterator zaczyna pracę dopiero przy pierwszym pobraniu elementu. To odpowiednik pominiętego `await` z lekcji 01.
- **`yield return` w `try` z `catch`.** C# nie pozwala na `yield return` w bloku `try`, który ma `catch`. Obsługę błędów zrób wokół `await foreach` albo w osobnej metodzie.
- **Bez tokenu.** Bez `[EnumeratorCancellation]` i `WithCancellation` anulowanie nie przerwie strumienia (lekcja 06).
- **Strumień nie skraca całości.** Zmienia moment pierwszego fragmentu, nie czas wykonania.

## 9. Podsumowanie

| Cecha | Buforowanie (`Task<List<T>>`) | Strumieniowanie (`IAsyncEnumerable<T>`) |
|---|---|---|
| Typ zwracany | `Task<List<string>>` | `IAsyncEnumerable<string>` |
| Pierwszy fragment (model) | 6 s | 1 s |
| Całkowity czas (model) | 6 s | 6 s |
| Pamięć | Cały wynik naraz | Fragment po fragmencie, jeśli konsument ich nie zbiera |
| Odbiór | `await` | `await foreach` |
| Anulowanie | Token w każdej operacji | Token w iteratorze i `WithCancellation` |

- `Task<List<T>>` zwraca wszystko po zakończeniu.
- `IAsyncEnumerable<T>` zwraca elementy w miarę ich powstawania.
- Pominięcie `await foreach` oznacza, że strumień się nie wykona.

## 10. Dalej

Lekcja 12: po wygenerowaniu raportu trzeba go zapisać i powiadomić o nim. Te dwie operacje nie zależą od siebie.

[Przejdź do lekcji 12 – Callbacki](12-Callbacks.md)
