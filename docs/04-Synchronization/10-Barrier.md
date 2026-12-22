# Lekcja 10 – Synchronizacja faz

**Projekt:** AgentHub
**Mechanizmy:** `Barrier`, `CountdownEvent`
**Checkpoint:** sync-10

## 1. Cel

Zsynchronizować stałą grupę workerów, tak aby wszyscy zakończyli fazę przed startem kolejnej, oraz zapewnić, że awaria jednego workera nie zablokuje pozostałych.

## 2. Wymaganie biznesowe

Stała grupa workerów przygotowuje lokalne indeksy dokumentów (faza 1), a po zakończeniu wszystkich przechodzi do łączenia wyników (faza 2). Awaria jednego workera nie może zawiesić całej platformy.

## 3. Stan początkowy

- Lekcja 09 zakończona.
- Nie ma jeszcze indeksów. Symulujemy je jako prostą pracę na dokumentach (np. tablica `documents` z `Program.cs`).
- Nowy plik: `src/AgentHub/IndexingPipeline.cs`.

## 4. Diagram

![Synchronizacja faz](Diagrams/10-sync.svg)

[Diagrams/10-sync.svg](Diagrams/10-sync.svg)

Diagram pokazuje fazę 1, barierę i fazę 2. Żaden wątek nie przechodzi do fazy 2 przed wszystkimi innymi.

## 5. Kroki zmian w kodzie

1. Utwórz `src/AgentHub/IndexingPipeline.cs` z barierą dla N workerów i funkcją po fazie:
   ```csharp
   namespace AgentHub;

   public class IndexingPipeline
   {
       private readonly int _workers;
       private readonly Barrier _barrier;
       private readonly CountdownEvent _finished;

       public IndexingPipeline(int workers)
       {
           _workers = workers;
           _finished = new CountdownEvent(workers);
           _barrier = new Barrier(workers, b =>
           {
               $"Phase {b.CurrentPhaseNumber} completed by all workers.".WriteLine(MessageType.Progress);
           });
       }

       public void Run(string[] documents)
       {
           var threads = Enumerable.Range(0, _workers).Select(id => Task.Factory.StartNew(() => Worker(id, documents), TaskCreationOptions.LongRunning)).ToArray();
           Task.WaitAll(threads);
       }

       private void Worker(int id, string[] documents)
       {
           try
           {
               // Faza 1: lokalny indeks (bez współdzielonego stanu)
               $"Worker {id} indexing.".WriteLine(MessageType.Started);
               Thread.Sleep(500);

               _barrier.SignalAndWait();

               // Faza 2: łączenie wyników
               $"Worker {id} merging.".WriteLine(MessageType.Progress);
           }
           finally
           {
               _finished.Signal();
           }
       }
   }
   ```
2. W `Program.cs` na czas lekcji utwórz `new IndexingPipeline(4)` i uruchom `Run` na tablicy dokumentów.
3. Dodaj symulację awarii: jeden worker rzuca wyjątek przed `SignalAndWait`. Zaobserwuj, że pozostali czekają.
4. Napraw to: w `finally` wywołaj `_barrier.RemoveParticipant()` przy awarii, albo użyj `SignalAndWait(timeout)` i sprawdź wynik `bool`.
5. Użyj `CountdownEvent`, aby główny wątek czekał na zakończenie wszystkich workerów z limitem czasu (`_finished.Wait(timeout)`).

## 6. Oczekiwany rezultat

- Wszyscy workerzy kończą fazę 1, zanim którykolwiek zacznie fazę 2. Komunikat o zakończeniu fazy pojawia się raz na fazę.
- Awaria jednego workera bez zabezpieczenia prowadzi do zawieszenia pozostałych. Po poprawce pipeline kończy się kontrolowanie, a wyjątek jest widoczny.
- `CountdownEvent` pozwala czekać na zakończenie zadań bez zależności od kolejności.

## 7. Pułapki

- **Zapomniany `SignalAndWait` przy awarii.** Barrier czeka na wszystkich uczestników; brakujący zatrzyma całą grupę.
- **Zmiana liczby uczestników w trakcie fazy.** `RemoveParticipant` i `AddParticipant` mają konsekwencje dla bieżącej fazy – zachowaj ostrożność.
- **Wyjątek w akcji po fazie.** Wyjątek w funkcji `postPhaseAction` może uszkodzić barierę. Trzymaj tę funkcję prostą.
- **`Barrier` nie jest asynchroniczny.** Nie używaj `await` wewnątrz etapu bez przemyślenia; wątki zostaną zablokowane.
- **Dispose.** `Barrier` i `CountdownEvent` są `IDisposable`.

## 8. Zastanów się…

- Co się stanie, gdy liczba workerów jest większa niż liczba rdzeni? Jak to wpływa na czas fazy?

  **Odpowiedź:** Wątki konkurują o rdzenie, a faza trwa tak długo, jak najwolniejszy uczestnik. Więcej wątków niż rdzeni nie przyspieszy fazy i może ją wydłużyć przez przełączanie kontekstu.
- Czym różni się `CountdownEvent` od `Barrier`?

  **Odpowiedź:** `CountdownEvent` czeka, aż licznik spadnie do zera, i działa raz. `Barrier` powtarza synchronizację w kolejnych fazach, a wszyscy uczestnicy czekają na siebie przed następną.
- Kiedy `SignalAndWait` z timeoutem jest lepszy niż zwykłe czekanie?

  **Odpowiedź:** Timeout przydaje się, gdy faza może się przeciągnąć albo jeden uczestnik może zawiesić całą grupę. Pozwala wykryć problem zamiast czekać bez końca.

## 9. Podsumowanie

- `Barrier` synchronizuje fazy stałej grupy uczestników.
- Awaria uczestnika bez obsługi blokuje całą grupę – zabezpiecz to w `finally` lub limitem czasu.
- `CountdownEvent` czeka na N sygnałów, bez fazowania.

## 10. Przejście dalej

Lekcja 11 – [Zakleszczenie](11-Deadlock.md): odwrotna kolejność blokad budżetu i metryk.
