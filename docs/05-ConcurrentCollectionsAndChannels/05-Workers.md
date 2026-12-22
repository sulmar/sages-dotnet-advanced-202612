# Lekcja 05 – Workery wysyłające raporty

**Projekt:** AgentHub (`src/AgentHub`)
**Cel:** Uruchomić kilku asynchronicznych workerów na jednym kanale i zamknąć je przez `Complete` oraz `CancellationToken`.

## 1. Wymaganie biznesowe

Wysyłka jednego raportu trwa kilka sekund. Przy wielu raportach jeden konsument nie nadąża. Zespół chce trzech równoległych workerów, które pobierają raporty z jednej kolejki. Aplikacja ma się kończyć czysto: po wygenerowaniu wszystkich raportów i wysłaniu ich, a w razie Ctrl+C lub przekroczenia 30 s workery mają przerwać pracę.

Wymagania:

- trzech workerów czyta ten sam kanał i każdy raport trafia do dokładnie jednego workera,
- po zakończeniu generowania producent zamyka kanał,
- Ctrl+C i limit czasu anulują workery przez `CancellationToken`,
- aplikacja czeka na zakończenie wszystkich workerów.

## 2. Zastanów się

**Pytanie:** Dlaczego to producent wywołuje `Complete`, a nie workery, i co się stanie, jeśli żaden worker nie zakończy pracy?

**Odpowiedź:** Tylko producent wie, że nie wygeneruje już raportów. Workery nie mogą same zdecydować o zakończeniu, bo nie wiedzą, czy nie nadejdzie kolejny element. Jeśli kanał nie zostanie zamknięty, workery czekają w `ReadAllAsync` bez końca.

## 3. Stan początkowy

- Lekcja 04 ma kanał z jednym konsumentem, a `SingleReader = true` jest ustawione dla tej roli.
- `Program.cs` tworzy `CancellationTokenSource` z limitem 30 s i obsługuje `Console.CancelKeyPress`.
- Wysyłka raportów jest jednowątkowa: `await reportSender.SendAsync(...)` w pętli.

## 4. Zmiany w kodzie

**Krok 1.** W `Program.cs` utwórz kanał dla raportów z kanałem wielokrotnego odczytu. Ustaw `SingleReader = false`, bo workerów będzie wielu:

```csharp
using System.Threading.Channels;

var reportChannel = Channel.CreateBounded<string>(new BoundedChannelOptions(10)
{
    FullMode = BoundedChannelFullMode.Wait,
    SingleReader = false,
    SingleWriter = true
});
```

**Krok 2.** Dodaj lokalną funkcję workera, która czyta kanał, dopóki nie zostanie zamknięty:

```csharp
async Task ReportWorkerAsync(int id, ChannelReader<string> reader, CancellationToken token)
{
    await foreach (var report in reader.ReadAllAsync(token))
    {
        $"Worker {id} wysyła raport".WriteLine(MessageType.Started);

        await reportSender.SendAsync(report, delivery, pipeline, TimeSpan.FromSeconds(1));
    }
}
```

**Krok 3.** Uruchom trzech workerów i zapisz ich zadania:

```csharp
var workers = Enumerable.Range(1, 3)
    .Select(id => ReportWorkerAsync(id, reportChannel.Reader, cts.Token))
    .ToArray();
```

**Krok 4.** Producent dodaje raporty, a po ostatnim wywołuje `Complete`. Następnie czeka na workerów:

```csharp
for (int i = 1; i <= 10; i++)
{
    await reportChannel.Writer.WriteAsync($"Raport {i}", cts.Token);
}

reportChannel.Writer.Complete();

await Task.WhenAll(workers);
```

**Krok 5.** Obsługa błędów producenta: jeśli generowanie się nie powiedzie, zamknij kanał z wyjątkiem, aby workery nie czekały bez końca. Użyj `TryComplete(ex)` w `catch` albo w `finally` z flagą sukcesu.

## 5. Oczekiwany rezultat

- Komunikaty "Worker 1/2/3 wysyła raport" przeplatają się; każdy raport jest obsłużony przez jednego workera.
- Po `Complete` i opróżnieniu kanału wszystkie workery kończą pętlę i `Task.WhenAll` zwraca wynik.
- Ctrl+C ustawia `cts.Cancel()`. Oczekujące `ReadAllAsync` i `WriteAsync` kończą się `OperationCanceledException`, a aplikacja loguje komunikat o anulowaniu.
- Kolejność wysyłki między workerami nie jest gwarantowana; zależy od maszyny i momentu zakończenia wysyłki.

**Pytanie:** Dlaczego anulowanie przez `CancellationToken` jest potrzebne, skoro producent i tak wywoła `Complete`?

**Odpowiedź:** `Complete` działa tylko przy normalnym przebiegu. Gdy użytkownik przerwie program lub minie limit czasu, producent może nie dojść do końca. Token pozwala przerwać oczekiwanie workerów niezależnie od stanu kanału.

## 6. Diagram

![Workery na jednym kanale](Diagrams/05-workers.svg)

Jeden kanał obsługuje trzech workerów. Każdy raport trafia do jednego z nich, a `Task.WhenAll` kończy pracę.

## 7. Pułapki

- **Kilku czytelników i `SingleReader = true`.** Ustawienie tej flagi przy wielu workerach łamie kontrakt kanału. Przy wielu konsumentach ustaw `SingleReader = false`.
- **Producent bez `Complete` po błędzie.** Workery zawisną. Zamykaj kanał w `finally` lub przez `TryComplete(ex)`.
- **Ignorowanie wyjątków workerów.** `Task.WhenAll` rzuci wyjątek, ale pozostałe zadania nadal działają, dopóki nie zostaną anulowane. Połącz workery z tokenem, który anuluje wszystkie po pierwszym błędzie.
- **Token w `WriteAsync`.** Jeśli producent używa tylko tokenu w `ReadAllAsync`, a nie w `WriteAsync`, przy pełnym kanale może czekać bez anulowania.

## 8. Podsumowanie

- Wielu workerów może czytać jeden kanał; każdy element trafia do jednego z nich.
- `Complete` zamyka przepływ z punktu widzenia producenta, a `ReadAllAsync` kończy się po opróżnieniu.
- `CancellationToken` przerywa oczekiwanie niezależnie od stanu kanału.
- `Task.WhenAll` czeka na wszystkie workery i pokazuje ich błędy.

## 9. Dalej

Lekcja 06 – [Sesje użytkowników](06-UserSessions.md): `ConcurrentDictionary` przechowuje sesje z czasem wygaśnięcia, a okresowe sprzątanie działa w tle.
