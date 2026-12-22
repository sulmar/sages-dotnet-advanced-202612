# Lekcja 11 – Zakleszczenie

**Projekt:** AgentHub
**Mechanizmy:** deadlock, lock contention
**Checkpoint:** sync-11

## 1. Cel

Zobaczyć zakleszczenie spowodowane odwrotną kolejnością blokad, wykryć je w kontrolowanym procesie z limitem czasu i naprawić przez ustalenie stałej kolejności.

## 2. Wymaganie biznesowe

Rezerwacja budżetu musi zaktualizować także metryki (liczba rezerwacji, suma). Dwa różne procesy biznesowe biorą obie blokady, jeden w kolejności „budżet → metryki”, drugi „metryki → budżet”. Platforma ma się nie zawieszać.

## 3. Stan początkowy

- Lekcja 10 zakończona.
- `Budget` (lekcja 02) ma blokadę `_gate`.
- Klasa metryk nie istnieje w repozytorium. Tworzymy `src/AgentHub/Metrics.cs` z własną blokadą `_sync` i licznikami.

## 4. Diagram

![Zakleszczenie](Diagrams/11-sync.svg)

[Diagrams/11-sync.svg](Diagrams/11-sync.svg)

Diagram pokazuje dwie strony: budżet i metryki, które czekają na siebie w przeciwnych kierunkach.

## 5. Kroki zmian w kodzie

1. Utwórz `src/AgentHub/Metrics.cs`:
   ```csharp
   namespace AgentHub;

   public class Metrics
   {
       private readonly object _sync = new();
       private int _reservations;

       public int Reservations
       {
           get { lock (_sync) return _reservations; }
       }

       public void Record()
       {
           lock (_sync)
           {
               _reservations++;
           }
       }
   }
   ```
2. Dodaj w `Program.cs` (lub w osobnym pliku `DeadlockDemo.cs`) dwie operacje z odwrotną kolejnością blokad:
   ```csharp
   void ReserveThenRecord(Budget budget, Metrics metrics)
   {
       lock (budget.SyncRoot)     // to musi być publiczna właściwość w Budget, np. private readonly object -> public
       {
           Thread.Sleep(100);
           lock (metrics.SyncRoot)
           {
               metrics.Record();
           }
       }
   }

   void RecordThenReserve(Budget budget, Metrics metrics)
   {
       lock (metrics.SyncRoot)
       {
           Thread.Sleep(100);
           lock (budget.SyncRoot)
           {
               // zapis do budżetu
           }
       }
   }
   ```
   W tym scenariuszu obie strony muszą mieć dostęp do blokad. Dla prostoty w tej lekcji udostępnij `SyncRoot` tylko w kontrolowanym demo, nie w produkcyjnym API.
3. Uruchom oba przepływy równolegle i czekaj na zakończenie z limitem czasu:
   ```csharp
   var t1 = Task.Run(() => ReserveThenRecord(budget, metrics));
   var t2 = Task.Run(() => RecordThenReserve(budget, metrics));
   bool finished = Task.WaitAll(new[] { t1, t2 }, TimeSpan.FromSeconds(5));
   "Deadlock detected: operations did not finish in time.".WriteLine(finished ? MessageType.Success : MessageType.Error);
   ```
   Uwaga: `Task.WaitAll` z timeoutem zwraca `bool`, ale nie zabija zakleszczonych wątków. Proces zostaje w tle – zakończ go ręcznie, a nie w kodzie produkcyjnym.
4. Napraw przez ustalenie jednej kolejności: zawsze najpierw budżet, potem metryki. Zmień `RecordThenReserve` tak, aby przyjmowała blokady w tej samej kolejności.
5. Uruchom ponownie i sprawdź, że oba zadania kończą się w czasie.
6. Opcjonalnie: użyj `Monitor.TryEnter(obj, timeout)` i zaobserwuj „lock contention” (liczba nieudanych prób).

## 6. Oczekiwany rezultat

- Przed poprawką: dwa zadania czekają na siebie, a `WaitAll` z limitem czasu zwraca `false`.
- Po poprawce: oba zadania kończą się, a `WaitAll` zwraca `true`.
- Kolejność blokad jest zapisana w jednym miejscu lub w komentarzu, a nie tylko w głowie programisty.

## 7. Pułapki

- **Ukryta blokada.** Wywołanie metody, która w środku bierze inną blokadę, może stworzyć zakleszczenie bez widocznej kolejności w kodzie.
- **Timeout nie zwalnia blokad.** `WaitAll` z limitem czasu tylko pokazuje problem. Nie zwalnia wątków zakleszczonych.
- **Publiczne `SyncRoot`.** Udostępnianie blokady na zewnątrz zwiększa ryzyko zakleszczenia. Traktuj to jak demo.
- **Lock contention.** Długie trzymanie blokady zamiast zakleszczenia też spowalnia całą aplikację. Mierz czas oczekiwania.
- **`Thread.Sleep` pod blokadą.** Zwiększa szansę na zakleszczenie i na contention.

## 8. Zastanów się…

- Dlaczego odwrotna kolejność jest groźna tylko wtedy, gdy oba wątki są w środku? Co się zmienia, gdy jeden zaczyna później?

  **Odpowiedź:** Zakleszczenie powstaje, gdy każdy wątek trzyma jedną blokadę i czeka na drugą. Jeśli jeden wątek zaczyna później, zdobywa blokady po kolei, zanim drugi zdąży którąkolwiek przejąć, więc cykl nie powstaje.
- Czy `Monitor.TryEnter` z limitem czasu zamienia zakleszczenie w błąd, który można obsłużyć? Jakie są konsekwencje?

  **Odpowiedź:** Zamienia zakleszczenie w błąd, który można obsłużyć, np. ponawiając operację. Nie zwalnia jednak blokad już trzymanych: trzeba je zwolnić w `finally`.
- Jak udokumentujesz kolejność blokad w zespole?

  **Odpowiedź:** Zapisać jedną zasadę, np. zawsze najpierw blokada budżetu, potem pliku, i opisać ją w kodzie i dokumentacji. Warto też sprawdzać ją w code review i testach.

## 9. Podsumowanie

- Zakleszczenie to czekanie w pętli: A czeka na B, B czeka na A.
- Najczęstsza przyczyna to odwrotna kolejność blokad.
- Naprawa: stała kolejność, krótkie sekcje krytyczne i timeouty w kodzie diagnostycznym.

## 10. Przejście dalej

Lekcja 12 – [Bezpieczna konsola](12-ThreadSafeConsole.md): wielu agentów pisze na jedną konsolę.
