# Lekcja 03 – Producent i konsument z limitem

**Projekt:** AgentHub (`src/AgentHub`)
**Cel:** Ograniczyć liczbę raportów oczekujących na wysyłkę i poprawnie zamknąć przepływ przez `CompleteAdding`.

## 1. Wymaganie biznesowe

Generowanie raportów jest szybkie, a wysyłka wolna. Bez limitu kolejka rośnie bez kontroli, a w pamięci zalegają dziesiątki raportów. Zespół chce maksymalnie 3 raporty czekające na wysyłkę. Gdy kolejka jest pełna, generowanie ma zwolnić, a nie pominąć raport.

Wymagania:

- producent blokuje się, gdy w kolejce są 3 raporty,
- konsument wysyła raporty w kolejności,
- po wygenerowaniu wszystkich raportów konsument kończy pracę, a nie czeka w nieskończoność,
- po zamknięciu kolejki nie można do niej dopisywać.

## 2. Zastanów się

**Pytanie:** Dlaczego ograniczenie pojemności kolejki jest mechanizmem kontroli przepływu, a nie tylko zabezpieczeniem pamięci?

**Odpowiedź:** Gdy kolejka jest pełna, producent jest zmuszony czekać, więc tempo generowania dopasowuje się do tempa wysyłki. Bez ograniczenia producent mógłby generować raporty szybciej, niż system jest w stanie je wysłać, i problem narastałby bez końca.

## 3. Stan początkowy

- `Program.cs` generuje jeden raport i wysyła go przez `SendAsync`.
- Lekcja 02 dodała `ReportOutbox` oparty na `ConcurrentQueue<T>`, która nie ma limitu i nie blokuje.
- Brakuje mechanizmu, który zatrzyma producenta, gdy wysyłka nie nadąża, oraz sygnału dla konsumenta "nic więcej nie przyjdzie".

## 4. Zmiany w kodzie

**Krok 1.** W `Program.cs` utwórz kolejkę o pojemności 3 i dwa zadania: producenta i konsumenta. Przykład jest samodzielny, a nie częścią przepływu aplikacji:

```csharp
using System.Collections.Concurrent;

var queue = new BlockingCollection<string>(boundedCapacity: 3);

var producer = Task.Run(() =>
{
    try
    {
        for (int i = 1; i <= 10; i++)
        {
            queue.Add($"Raport {i}"); // blokuje, gdy w kolejce są 3 elementy

            $"Dodano raport {i}".WriteLine(MessageType.Info);
        }
    }
    finally
    {
        queue.CompleteAdding(); // sygnał: nic więcej nie przyjdzie
    }
});

var consumer = Task.Run(() =>
{
    foreach (var report in queue.GetConsumingEnumerable())
    {
        $"Wysyłam {report}".WriteLine(MessageType.Started);

        Thread.Sleep(500); // symulacja wysyłki
    }
});

await Task.WhenAll(producer, consumer);
```

**Krok 2.** Uruchom aplikację i obserwuj, że producent zatrzymuje się, gdy konsument jest wolniejszy.

**Krok 3.** Zamień `Add` na `TryAdd(report, TimeSpan.FromMilliseconds(100))` i sprawdź, co zwraca metoda, gdy kolejka jest pełna.

**Krok 4.** Usuń `CompleteAdding` i zobacz, że `foreach` nigdy się nie kończy.

## 5. Oczekiwany rezultat

- Liczba raportów w kolejce nie przekracza 3.
- Producent i konsument przeplatają się, a producent czeka, gdy kolejka jest pełna.
- Po `CompleteAdding` i wysłaniu ostatniego elementu `foreach` kończy się, a `Task.WhenAll` zwraca wynik.
- Szczegółowy przebieg i czasy zależą od maszyny.

**Pytanie:** Co się stanie, jeśli wywołasz `queue.Add` po `CompleteAdding`?

**Odpowiedź:** Metoda `Add` rzuci `InvalidOperationException`. Po zamknięciu kolejka przyjmuje już tylko odczyty, dlatego producent powinien zamykać ją w `finally`, aby sygnał nie został pominięty przy wyjątku.

## 6. Diagram

![BlockingCollection z limitem](Diagrams/03-blocking.svg)

Bufor ma limit 3. Gdy jest pełny, producent czeka, aż konsument zwolni miejsce.

## 7. Pułapki

- **Brak `CompleteAdding`.** Konsument czeka w `GetConsumingEnumerable` na zawsze. Zawsze zamykaj kolejkę po ostatnim elemencie, najlepiej w `finally`.
- **Blokowanie wątku.** `Add`, `Take` i `GetConsumingEnumerable` blokują wątek. W kodzie asynchronicznym (`await`) takie wywołanie zajmuje wątek, z którego mógłby korzystać inny kod. Dlatego w lekcji 04 pokażemy kanał.
- **Wiele producentów.** Każdy producent może wywołać `CompleteAdding`, ale kolejka zostanie zamknięta dla wszystkich. Zamykaj ją po zakończeniu wszystkich producentów, np. przez `Task.WhenAll`.
- **`TryTake` a `Take`.** `Take` czeka, `TryTake` nie. Wybór zależy od tego, czy pusta kolejka ma oznaczać "czekaj", czy "nic teraz".

## 8. Podsumowanie

- `BoundedCapacity` ogranicza kolejkę i wymusza czekanie producenta.
- `CompleteAdding` sygnalizuje konsumentowi koniec danych.
- `GetConsumingEnumerable` kończy się samo, gdy kolejka jest zamknięta i pusta.
- Mechanizm blokuje wątki, więc w kodzie asynchronicznym jest mniej wygodny niż kanał.

## 9. Dalej

Lekcja 04 – [Kanał zamiast blokującej kolejki](04-Channel.md): `Channel<T>` realizuje ten sam wzorzec bez blokowania wątków.
