# Lekcja 02 – Kolejka raportów do wysłania

**Projekt:** AgentHub (`src/AgentHub`)
**Cel:** Przechowywać gotowe raporty w kolejce FIFO i wysyłać je w kolejności zgłoszenia, bezpiecznie przy równoległym dodawaniu.

## 1. Wymaganie biznesowe

Raporty powstają w różnych momentach: raport z analizy finansowej, potem z ryzyka, potem techniczny. Dział obsługi klienta chce, żeby raporty wychodziły w tej samej kolejności, w jakiej zostały wygenerowane. Wysyłka trwa kilka sekund, więc nie może blokować generowania kolejnych raportów.

Wymagania:

- raport dodawany do kolejki nie czeka na wysyłkę,
- raporty są wysyłane w kolejności FIFO,
- gdy kolejka jest pusta, system nie zgłasza wyjątku, tylko przestaje wysyłać,
- kilka wątków może jednocześnie dodawać raporty.

## 2. Zastanów się

**Pytanie:** Dlaczego przy pustej kolejce `TryDequeue` zwraca `false` zamiast rzucać wyjątek, i jak to wpływa na pętlę wysyłającą?

**Odpowiedź:** Pusta kolejka jest normalnym stanem, a nie błędem. Metoda zwraca `false`, więc pętla może się zakończyć albo poczekać, bez obsługi wyjątku. Warunek sprawdza się bezpośrednio w `while`.

## 3. Stan początkowy

- `Program.cs` tworzy raport, sprawdza go `isValid` i od razu wywołuje `reportSender.SendAsync(...)`.
- Jeśli wcześniej wygenerowano więcej raportów, każdy z nich wymaga osobnego wywołania. Nic nie przechowuje kolejności ani zaległości.
- Zwykła `Queue<string>` nie jest bezpieczna przy równoległym `Enqueue` z kilku wątków.

## 4. Zmiany w kodzie

**Krok 1.** Utwórz `src/AgentHub/ReportOutbox.cs`:

```csharp
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;

namespace AgentHub;

public class ReportOutbox
{
    private readonly ConcurrentQueue<string> _queue = new();

    public bool IsEmpty => _queue.IsEmpty;

    public void Enqueue(string report) => _queue.Enqueue(report);

    public bool TryNext([MaybeNullWhen(false)] out string report) => _queue.TryDequeue(out report);
}
```

**Krok 2.** W `Program.cs` utwórz kolejkę i dodaj raport zamiast wysyłać go od razu:

```csharp
var outbox = new ReportOutbox();

// po wygenerowaniu i sprawdzeniu raportu:
outbox.Enqueue(report);
```

**Krok 3.** Dodaj wysyłkę w pętli, która opróżnia kolejkę w kolejności FIFO:

```csharp
while (outbox.TryNext(out var next))
{
    await reportSender.SendAsync(next, delivery, pipeline, TimeSpan.FromSeconds(1));
}
```

**Krok 4.** Dla eksperymentu dodaj trzy raporty pod rząd (np. z trzech pętli `Task.Run`), wypisuj numer w kolejności dodania i porównaj z kolejnością wysyłki.

**Przykład: wielu producentów i jeden konsument.** Poniższy kod pokazuje ten sam wzorzec w pełnej postaci. Producenci dodają raporty równolegle, a jeden wątek je wysyła. Kod nie wymaga zmian w `Program.cs`, można go uruchomić osobno, np. przez `await ReportQueueDemo.RunAsync();`.

```csharp
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;

namespace AgentHub;

public sealed class ReportJob
{
    public required string Title { get; init; }
    public DateTime SubmittedAt { get; init; } = DateTime.Now;

    public override string ToString() => $"📄 {Title} ({SubmittedAt:HH:mm:ss.fff})";
}

// Kolejka raportów oczekujących na wysyłkę. ConcurrentQueue<T> jest bezpieczna dla wielu producentów i konsumentów.
public sealed class ReportQueue
{
    private readonly ConcurrentQueue<ReportJob> _queue = new();

    public bool IsEmpty => _queue.IsEmpty;

    public void Enqueue(ReportJob job)
    {
        _queue.Enqueue(job);
        $"Queued: {job}".WriteLine(MessageType.Info);
    }

    public bool TryDequeue([MaybeNullWhen(false)] out ReportJob job) => _queue.TryDequeue(out job);
}

public static class ReportQueueDemo
{
    public static async Task RunAsync()
    {
        var queue = new ReportQueue();
        var titles = new[] { "Analiza kosztów", "Analiza techniczna", "Analiza ryzyka" };

        // Producenci: wiele równoległych agentów dodaje raporty do kolejki.
        var producing = Task.Run(() =>
            Parallel.For(0, 12, i =>
            {
                queue.Enqueue(new ReportJob { Title = titles[i % titles.Length] });
                Thread.Sleep(Random.Shared.Next(1, 10)); // symulacja różnego tempa
            }));

        // Konsument: jeden wątek wysyła raporty po kolei.
        // Pętla kończy się, gdy producenci skończyli i kolejka jest pusta.
        // IsCompleted to bezpieczny sposób zapytania o stan zadania, bez współdzielonej flagi bool.
        var consuming = Task.Run(() =>
        {
            while (!producing.IsCompleted || !queue.IsEmpty)
            {
                if (queue.TryDequeue(out var job))
                {
                    $"Sending: {job}".WriteLine(MessageType.Progress);
                    Thread.Sleep(100); // symulacja wysyłki
                }
                else
                {
                    Thread.Sleep(10);
                }
            }
        });

        await Task.WhenAll(producing, consuming);

        "All reports sent.".WriteLine(MessageType.Success);
    }
}
```

Zwróć uwagę na zakończenie pętli konsumenta. Warunek `!producing.IsCompleted || !queue.IsEmpty` opiera się na stanie zadania producentów, a nie na współdzielonej fladze `bool`. Flaga bez `volatile` nie gwarantuje, że drugi wątek zobaczy jej zmianę.

## 5. Oczekiwany rezultat

- Raporty są wysyłane w tej samej kolejności, w jakiej zostały dodane do kolejki przez pojedynczego producenta.
- Po opróżnieniu kolejki `TryNext` zwraca `false` i pętla kończy się bez wyjątku.
- Przy kilku producentach kolejność między nimi zależy od momentu dodania; kolejka zachowuje tylko kolejność w ramach jednej, wcześniejszej operacji `Enqueue`. Dokładna kolejność zależy od maszyny i harmonogramu wątków.

**Pytanie:** Czy `ConcurrentQueue` gwarantuje, że `IsEmpty` jest prawdziwe w momencie, gdy wykonasz następną instrukcję?

**Odpowiedź:** Nie. Między sprawdzeniem `IsEmpty` a `TryDequeue` inny wątek może dodać lub usunąć element. Dlatego w pętli używamy `TryDequeue` bezpośrednio, a nie `IsEmpty` przed nim.

## 6. Diagram

![Kolejka raportów FIFO](Diagrams/02-queue.svg)

Kolejka zachowuje kolejność FIFO: raporty wychodzą w kolejności wygenerowania.

## 7. Pułapki

- **Sprawdzanie `IsEmpty` przed `TryDequeue`.** To dwie operacje; wynik może się zmienić między nimi. Wystarczy `TryDequeue`.
- **`Count` jest kosztowny.** W `ConcurrentQueue<T>` odczyt `Count` wymaga przejścia po segmentach. Nie używaj go w gorącej pętli.
- **Brak blokowania.** `ConcurrentQueue` nie czeka na nowe elementy. Jeśli pusta kolejka ma oznaczać "czekaj", potrzebujesz innego mechanizmu (lekcje 03 i 04).
- **Kolejka w pamięci.** Raporty znikają po zamknięciu aplikacji. To celowe uproszczenie tego modułu.

## 8. Podsumowanie

- `ConcurrentQueue<T>` daje bezpieczne FIFO bez blokad po stronie kodu.
- `TryDequeue` łączy sprawdzenie i pobranie w jednej operacji, więc nie wymaga `IsEmpty`.
- Pusta kolejka to stan normalny, sygnalizowany wartością `false`.
- Kolejka nie czeka na elementy; to zadanie dla blokującej kolejki lub kanału.

## 9. Dalej

Lekcja 03 – [Producent i konsument z limitem](03-BlockingCollection.md): `BlockingCollection<T>` ogranicza liczbę raportów oczekujących na wysyłkę i potrafi zamknąć kolejkę.
