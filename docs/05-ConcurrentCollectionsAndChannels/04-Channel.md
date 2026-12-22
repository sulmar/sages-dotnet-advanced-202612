# Lekcja 04 – Kanał zamiast blokującej kolejki

**Projekt:** AgentHub (`src/AgentHub`)
**Cel:** Przenieść wzorzec producent–konsument na `Channel<T>` z `System.Threading.Channels` i porównać go z `BlockingCollection<T>`.

## 1. Wymaganie biznesowe

Ten sam limit 3 raportów z lekcji 03 musi działać w aplikacji, która jest w całości asynchroniczna: generowanie raportów używa `await`, a wysyłka używa `Task.Delay` lub `await` na `HttpClient`. Blokowanie wątku w takim miejscu marnuje pulę wątków i utrudnia anulowanie.

Wymagania:

- producent czeka asynchronicznie, gdy kanał jest pełny,
- konsument czeka asynchronicznie, gdy kanał jest pusty,
- zakończenie danych jest sygnalizowane przez `Complete`,
- można zamknąć kanał z wyjątkiem, aby konsument nie czekał w nieskończoność.

## 2. Zastanów się

**Pytanie:** Czym różni się czekanie w `BlockingCollection.Take` od czekania w `ChannelReader.ReadAsync`, z punktu widzenia wątku?

**Odpowiedź:** `Take` blokuje wątek, który po prostu stoi i czeka. `ReadAsync` zwraca `ValueTask`, a wątek wraca do puli, dopóki dane nie pojawią się. Dzięki temu ten sam wątek może obsłużyć inną pracę.

## 3. Stan początkowy

- Lekcja 03 pokazała `BlockingCollection<T>` z ograniczeniem i `CompleteAdding`, ale w tym przykładzie konsument i producent blokują wątki.
- `Program.cs` działa na `await`, więc blokujące wywołanie w środku przepływu zmniejsza skalowalność i utrudnia anulowanie.
- Potrzebny jest mechanizm asynchroniczny o tym samym znaczeniu: ograniczenie, zamknięcie i odczyt do końca.

## 4. Zmiany w kodzie

**Krok 1.** Utwórz kanał z pojemnością 3 i opcjami określającymi role. Przykład w `Program.cs` jest samodzielny:

```csharp
using System.Threading.Channels;

var channel = Channel.CreateBounded<string>(new BoundedChannelOptions(3)
{
    FullMode = BoundedChannelFullMode.Wait, // WriteAsync czeka, gdy kanał jest pełny
    SingleReader = true,
    SingleWriter = true
});

var producer = Task.Run(async () =>
{
    try
    {
        for (int i = 1; i <= 10; i++)
        {
            await channel.Writer.WriteAsync($"Raport {i}");

            $"Dodano raport {i}".WriteLine(MessageType.Info);
        }
    }
    finally
    {
        channel.Writer.Complete(); // sygnał: koniec danych
    }
});

var consumer = Task.Run(async () =>
{
    await foreach (var report in channel.Reader.ReadAllAsync())
    {
        $"Wysyłam {report}".WriteLine(MessageType.Started);

        await Task.Delay(500); // symulacja wysyłki
    }
});

await Task.WhenAll(producer, consumer);
```

**Krok 2.** Zasymuluj błąd producenta: w `catch` wywołaj `channel.Writer.TryComplete(ex)` zamiast `Complete()`, tak aby wyjątek został przekazany konsumentowi. Zobacz, co dzieje się z `ReadAllAsync` po stronie konsumenta.

**Krok 3.** Porównaj ten kod z lekcją 03: zamiast `CompleteAdding` jest `Complete`, zamiast `GetConsumingEnumerable` jest `ReadAllAsync`, a zamiast `Add` jest `WriteAsync`.

## 5. Oczekiwany rezultat

- Zachowanie jest takie samo jak w lekcji 03: kolejka ma maksymalnie 3 elementy, a producent czeka, gdy jest pełna.
- Czekanie nie blokuje wątku; w trakcie `await` wątek może wykonać inną pracę.
- Po `Complete` i opróżnieniu kanału `ReadAllAsync` kończy się bez wyjątku.
- Po `TryComplete(ex)` konsument dostaje wyjątek, a nie zawisa.

**Pytanie:** Dlaczego w przykładzie `SingleReader = true` wymaga, żeby tylko jeden konsument czytał kanał?

**Odpowiedź:** To wskazówka dla implementacji, która może używać uproszczonej synchronizacji, gdy jest jeden czytelnik. Jeśli czytałoby wielu, zachowanie może być niepoprawne. W lekcji 05 użyjemy wielu workerów, więc flagę trzeba wtedy ustawić na `false`.

## 6. Diagram

![Kanał Channel<T>](Diagrams/04-channel.svg)

Kanał działa jak kolejka z limitem, ale czekanie jest asynchroniczne (`await`), a koniec sygnalizuje `Complete`.

## 7. Pułapki

- **`SingleReader`/`SingleWriter` jako wymuszenie.** To tylko optymalizacja. Łamanie tej obietnicy może prowadzić do błędnego zachowania.
- **Zapomniane `Complete`.** Konsument czeka w `ReadAllAsync` bez końca. Zawsze zamykaj kanał w `finally` lub użyj `TryComplete(ex)` przy błędzie.
- **`TryWrite` zamiast `WriteAsync`.** `TryWrite` zwraca `false` przy pełnym kanale i nie czeka. Użyj go tylko, gdy odrzucenie elementu jest dopuszczalne.
- **Kanał nieograniczony.** `Channel.CreateUnbounded<T>()` nie blokuje producenta, więc przywraca problem z pamięcią z lekcji 03. Wybieraj ograniczony kanał, gdy tempo producenta musi być kontrolowane.

## 8. Podsumowanie

- `Channel<T>` realizuje wzorzec producent–konsument w pełni asynchronicznie.
- `WriteAsync` i `ReadAllAsync` czekają bez blokowania wątku, a `Complete` sygnalizuje koniec.
- `TryComplete(ex)` przekazuje błąd producenta do konsumenta.
- Różnice względem `BlockingCollection<T>` dotyczą modelu wątków i nazw, a nie idei.

## 9. Dalej

Lekcja 05 – [Workery wysyłające raporty](05-Workers.md): kilku asynchronicznych workerów czyta jeden kanał, a zamykanie odbywa się przez `Complete` i `CancellationToken`.
