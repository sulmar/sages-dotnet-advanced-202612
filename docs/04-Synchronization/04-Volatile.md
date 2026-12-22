# Lekcja 04 – Widoczność zmian

**Projekt:** AgentHub
**Mechanizmy:** `volatile`, `Volatile.Read`, `Volatile.Write`
**Checkpoint:** sync-04

## 1. Cel

Pokazać, że wątek może nie zobaczyć zmiany zrobionej przez inny wątek, oraz że `volatile` rozwiązuje problem widoczności, ale nie atomowość złożonych operacji.

## 2. Wymaganie biznesowe

Administrator może zatrzymać przyjmowanie nowej pracy przez agentów (np. przed wyłączeniem platformy). Zmiana flagi musi być widoczna dla wszystkich workerów w rozsądnym czasie.

## 3. Stan początkowy

- Lekcja 03 zakończona, klasa `ReservationStatistics` istnieje (lub jej odpowiednik).
- Nie ma jeszcze mechanizmu zatrzymywania przyjmowania pracy.
- Nowy plik: `src/AgentHub/WorkIntake.cs` z klasą `WorkIntake`. Nie zmieniamy `Budget` ani agentów.

## 4. Diagram

![Widoczność zmian](Diagrams/04-sync.svg)

[Diagrams/04-sync.svg](Diagrams/04-sync.svg)

Diagram pokazuje administratora, który zmienia flagę, i workera, który ją odczytuje. Pytanie brzmi: czy worker zobaczy zmianę?

## 5. Kroki zmian w kodzie

1. Utwórz `src/AgentHub/WorkIntake.cs`:
   ```csharp
   namespace AgentHub;

   public class WorkIntake
   {
       private bool _acceptingWork = true;

       public bool IsAcceptingWork => _acceptingWork;

       public void StopAcceptingWork() => _acceptingWork = false;

       public void RunWorker(CancellationToken token)
       {
           int processed = 0;
           while (_acceptingWork)
           {
               processed++;
               Thread.SpinWait(1_000);
           }
           $"Worker stopped after {processed} iterations.".WriteLine(MessageType.Info);
       }
   }
   ```
2. W `Program.cs` na czas lekcji uruchom `Task.Run(() => intake.RunWorker(default))`, odczekaj 1 sekundę, wywołaj `intake.StopAcceptingWork()` i poczekaj na zakończenie zadania (z limitem czasu, np. `Task.WaitAsync(TimeSpan.FromSeconds(5))`).
3. Uruchom w konfiguracji **Release** (`dotnet run -c Release --project src/AgentHub`). Obserwuj, czy worker się kończy.
4. Dodaj `volatile` do pola `_acceptingWork` i uruchom ponownie.
5. Wersja alternatywna: usuń `volatile` i użyj `Volatile.Read` / `Volatile.Write`:
   ```csharp
   private bool _acceptingWork = true;

   public bool IsAcceptingWork => Volatile.Read(ref _acceptingWork);

   public void StopAcceptingWork() => Volatile.Write(ref _acceptingWork, false);

   // w pętli: while (IsAcceptingWork) { ... }
   ```
6. Dopisz metodę `TryReserveIfAccepting(decimal amount)` i zastanów się, czy samo `volatile` wystarczy do sprawdzenia flagi i rezerwacji w jednym kroku (odpowiedź w sekcji 7 i 8).

## 6. Oczekiwany rezultat

- W konfiguracji Release bez `volatile` worker może nie zakończyć pętli: kompilator lub JIT może wyciągnąć odczyt flagi przed pętlę. To jest błąd widoczności.
- Z `volatile` lub `Volatile.Read` worker zatrzymuje się po zmianie flagi.
- Flaga widoczności nie daje gwarancji, że sprawdzenie flagi i późniejsza operacja są jedną niepodzielną operacją.

## 7. Pułapki

- **`volatile` nie jest atomowością.** `if (IsAcceptingWork) Reserve(...)` to dwa kroki; między nimi może zajść zmiana flagi.
- **`volatile` nie obsługuje `decimal`.** Typy dozwolone to m.in. prymitywy, referencje i enumy o rozmiarze prymitywu. `decimal` wymaga blokady albo `Interlocked` (w groszach).
- **Wynik zależy od konfiguracji.** Błąd może nie pojawić się w Debug. Testuj w Release.
- **`Thread.SpinWait` w pętli to przykład wyłącznie do demonstracji.** W produkcyjnym kodzie użyj `CancellationToken` albo zdarzenia (lekcja 09).

## 8. Zastanów się…

- Jaką różnicę widzisz między `volatile` a `Volatile.Read/Write`? Kiedy wolisz każdą z form?

  **Odpowiedź:** `volatile` jest atrybutem pola i obowiązuje przy każdym dostępie. `Volatile.Read` i `Volatile.Write` działają na konkretnych odczytach i zapisach, np. gdy pola nie da się oznaczyć. Wolimy wtedy metody, a w pozostałych przypadkach `volatile`.
- Czy `volatile` zapewnia, że dwa wątki nie zmienią stanu równocześnie? Dlaczego nie?

  **Odpowiedź:** Nie. `volatile` zapewnia widoczność i kolejność pojedynczych odczytów i zapisów, ale nie czyni operacji niepodzielnej. Dwa wątki nadal mogą równocześnie wykonać `x++`.
- Jak połączyć sprawdzenie flagi z rezerwacją budżetu bez zakłócania sekcji krytycznej z lekcji 02?

  **Odpowiedź:** Flagę można sprawdzić przed wejściem do sekcji krytycznej, ale rezerwację budżetu (sprawdzenie i odjęcie) nadal chroni `lock`, tak jak w lekcji 02.

## 9. Podsumowanie

- Widoczność to osobny problem od atomowości.
- `volatile` i `Volatile.Read/Write` zapewniają, że zmiana jest widoczna dla innych wątków.
- Złożone reguły (sprawdź i zmień) nadal wymagają blokady lub operacji atomowej.

## 10. Przejście dalej

Lekcja 05 – [Limity dostawców](05-SemaphoreSlim.md): ograniczymy liczbę równoległych zapytań do modelu AI.
