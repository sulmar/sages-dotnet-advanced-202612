# Lekcja 06 – Kontrolowane oczekiwanie

**Projekt:** AgentHub
**Mechanizmy:** `Monitor` (`Enter`, `TryEnter`, `Exit`, `Wait`, `Pulse`, `PulseAll`)
**Checkpoint:** sync-06

## 1. Cel

Pokazać, jak czekać na warunek (np. wystarczające saldo) bez aktywnego pętlenia, oraz jak nie dać się zablokować na zawsze.

## 2. Wymaganie biznesowe

Agent, który chce zarezerwować 40 zł przy saldzie 20 zł, ma poczekać na uzupełnienie budżetu zamiast od razu zostać odrzucony. Czekanie ma mieć limit czasu.

## 3. Stan początkowy

- Lekcja 05 zakończona.
- `Budget` z lekcji 02 używa `Lock`. Ta lekcja wymaga zwykłego obiektu `object` jako blokady dla `Monitor.Wait`/`Pulse` – tak jak w zadaniu modułu.
- Nowa klasa może być osobnym plikiem `src/AgentHub/WaitingBudget.cs` (`WaitingBudget`), aby nie psuć `Budget`.

## 4. Diagram

![Kontrolowane oczekiwanie](Diagrams/06-sync.svg)

[Diagrams/06-sync.svg](Diagrams/06-sync.svg)

Diagram pokazuje agenta czekającego na uzupełnienie budżetu. Uzupełnienie budzi czekające wątki.

## 5. Kroki zmian w kodzie

1. Utwórz `src/AgentHub/WaitingBudget.cs`:
   ```csharp
   namespace AgentHub;

   public class WaitingBudget
   {
       private readonly object _sync = new();
       private decimal _balance;

       public WaitingBudget(decimal initialBalance) => _balance = initialBalance;

       public decimal Balance
       {
           get { lock (_sync) return _balance; }
       }

       public bool TryReserve(decimal amount, TimeSpan timeout)
       {
           var deadline = DateTime.UtcNow + timeout;

           if (!Monitor.TryEnter(_sync, timeout))
           {
               return false;
           }

           try
           {
               // Pętla, a nie if: po Wait warunek trzeba sprawdzić ponownie.
               while (_balance < amount)
               {
                   var remaining = deadline - DateTime.UtcNow;
                   if (remaining <= TimeSpan.Zero)
                   {
                       return false;
                   }

                   Monitor.Wait(_sync, remaining);
               }

               _balance -= amount;
               return true;
           }
           finally
           {
               Monitor.Exit(_sync);
           }
       }

       public void Deposit(decimal amount)
       {
           lock (_sync)
           {
               _balance += amount;
               Monitor.PulseAll(_sync);
           }
       }
   }
   ```
2. W `Program.cs` na czas lekcji: utwórz `WaitingBudget(20m)`, uruchom `TryReserve(40m, TimeSpan.FromSeconds(5))` w `Task.Run`, po 2 sekundach wywołaj `Deposit(40m)`. Wypisz wynik.
3. Zmień `PulseAll` na `Pulse` i zastanów się, co się zmienia, gdy czeka kilku agentów.
4. Uruchom wersję z `if` zamiast `while` i zaobserwuj, dlaczego to jest błędne (wyjaśnienie w sekcji 7).

## 6. Oczekiwany rezultat

- Rezerwacja czeka i kończy się sukcesem po uzupełnieniu budżetu, jeśli uzupełnienie nastąpi przed upływem limitu.
- Gdy uzupełnienia nie ma, `TryReserve` zwraca `false` po czasie, bez zawieszenia aplikacji.
- Wersja z `if` może zaakceptować rezerwację mimo niewystarczającego salda, gdy wątek wybudzi się bez spełnienia warunku.

## 7. Pułapki

- **`if` zamiast `while` przy `Wait`.** Wybudzenie nie gwarantuje, że warunek jest spełniony (inny wątek mógł zabrać saldo).
- **Brak limitu czasu.** `Monitor.Wait(_sync)` bez limitu może czekać bez końca.
- **`await` pod blokadą.** Nie wolno czekać asynchronicznie wewnątrz `lock` ani między `Monitor.Enter` a `Exit`. Jeśli potrzebujesz czekania asynchronicznego, użyj semafora (lekcja 05) albo innego mechanizmu.
- **Nie używaj `Lock` do `Monitor.Wait`.** Monitor działa na zwykłym obiekcie, tak jak w tej lekcji.
- **Zapomniany `Pulse`.** Wątek czeka do końca limitu, mimo że warunek został spełniony.

## 8. Zastanów się…

- Dlaczego `Monitor.Wait` musi być wywołany, gdy trzymamy blokadę, a po wybudzeniu wątek ją ponownie zdobywa?

  **Odpowiedź:** `Monitor.Wait` zwalnia blokadę na czas czekania. Po wybudzeniu wątek musi ją ponownie zdobyć, bo dopiero wtedy może bezpiecznie sprawdzić stan.
- Czym różni się `Pulse` od `PulseAll`? Kiedy `Pulse` może zgubić wybudzenie właściwego wątku?

  **Odpowiedź:** `Pulse` budzi jeden czekający wątek, a `PulseAll` wszystkie. `Pulse` gubi wybudzenie, gdy nikt nie czeka albo budzony wątek nie może wykonać pracy (np. warunek nadal nie jest spełniony). Dlatego czekanie robimy w pętli `while` z warunkiem.
- Co daje `Monitor.TryEnter` z limitem czasu w porównaniu z `Monitor.Enter`?

  **Odpowiedź:** `Monitor.Enter` czeka bez końca. `Monitor.TryEnter` z limitem czasu zwraca `false` po upływie czasu, co pozwala obsłużyć brak dostępu zamiast zawiesić aplikację.

## 9. Podsumowanie

- `Monitor.Wait` zwalnia blokadę i czeka na sygnał; po sygnale wątek ponownie sprawdza warunek w pętli.
- Każde czekanie powinno mieć limit czasu.
- Sygnał (`Pulse`/`PulseAll`) wysyłamy po zmianie stanu, pod blokadą.

## 10. Przejście dalej

Lekcja 07 – [Wspólna baza wiedzy](07-ReaderWriterLockSlim.md): wielu czytników i rzadkie aktualizacje dokumentów.
