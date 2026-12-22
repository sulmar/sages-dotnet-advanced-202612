# Lekcja 08 – Wiele procesów

**Projekt:** AgentHub
**Mechanizmy:** `Mutex` (nazwany)
**Checkpoint:** sync-08

## 1. Cel

Zsynchronizować zapis do jednego pliku między procesami, a nie tylko między wątkami. Obsłużyć porzucony mutex i zrozumieć zachowanie na różnych platformach.

## 2. Wymaganie biznesowe

Raporty z AgentHub są zapisywane do pliku `reports.txt`. Może z niego korzystać więcej niż jedna instancja aplikacji (np. na dwóch stanowiskach). Zapisy nie mogą się przeplatać.

## 3. Stan początkowy

- Lekcja 07 zakończona.
- `src/AgentHub/ReportStorage.cs` już zawiera `Mutex` o nazwie `AgentHub.ReportStorage`, `WaitOne()` i `ReleaseMutex()` w `finally`, a także `Thread.Sleep(5000)` przed zapisem do pliku.

> Uwaga o repozytorium: kod jest już w stanie tej lekcji. Ta lekcja opisuje, co w nim jest, i dodaje obsługę `AbandonedMutexException`, której obecnie brakuje.

## 4. Diagram

![Wiele procesów](Diagrams/08-sync.svg)

[Diagrams/08-sync.svg](Diagrams/08-sync.svg)

Diagram pokazuje dwa procesy, które zapisują do tego samego pliku, chronione nazwanym mutexem.

## 5. Kroki zmian w kodzie

1. Otwórz `ReportStorage.cs` i przeczytaj blok `using var mutex = new Mutex(false, "AgentHub.ReportStorage");`. Zauważ, że `Mutex` z nazwą jest widoczny dla innych procesów.
2. Uruchom dwie instancje aplikacji w dwóch terminalach jednocześnie:
   ```bash
   dotnet run --project src/AgentHub
   ```
   Zaobserwuj komunikat „Waiting for mutex” w drugiej instancji.
3. Dodaj obsługę porzuconego mutexu. Jeśli proces zakończy się w trakcie trzymania mutexu, `WaitOne` w innym procesie rzuci `AbandonedMutexException`. Oznacza to, że mutex został przejęty, ale dane mogły być zapisane tylko częściowo:
   ```csharp
   try
   {
       mutex.WaitOne();
   }
   catch (AbandonedMutexException)
   {
       "Previous owner exited without releasing the mutex. Continuing.".WriteLine(MessageType.Error);
   }
   ```
   Pamiętaj, że po wyjątku wątek i tak jest właścicielem mutexu i musi go zwolnić.
4. Zamknij jedną instancję w trakcie zapisu (`Ctrl+C` w czasie `Thread.Sleep`) i zaobserwuj drugą.
5. Sprawdź, czy `Mutex` z nazwą działa na Twojej platformie. Porównaj zachowanie Windows i macOS/Linux w dokumentacji .NET; prefiks `Global\` jest specyficzny dla Windows.

## 6. Oczekiwany rezultat

- Zapisy z dwóch procesów nie przeplatają się, a każdy raport trafia do pliku w całości.
- Po zakończeniu procesu w trakcie zapisu inna instancja nie zawiesza się na zawsze; obsługuje porzucony mutex i kontynuuje.
- Nazwa mutexu jest wspólna dla procesów na tej samej maszynie i w tym samym zakresie (użytkownik, sesja – zależnie od platformy).

## 7. Pułapki

- **Mutex w zakresie wątku.** `Mutex` może zwolnić tylko wątek, który go zdobył. `ReleaseMutex` z innego wątku rzuci wyjątek.
- **Brak `finally`.** Bez `ReleaseMutex` w `finally` wyjątek w zapisie zablokuje wszystkie inne procesy.
- **Różnice platform.** Nazwane mutexy mają inny zakres i nazewnictwo na Windows i na Unix. Nie zakładaj, że ta sama nazwa zachowuje się identycznie wszędzie.
- **`AbandonedMutexException` to nie błąd krytyczny, ale sygnał.** Dane mogły zostać zapisane częściowo – sprawdź plik.
- **Mutex jest droższy niż `lock`.** Do synchronizacji między wątkami w jednym procesie użyj `lock`.

## 8. Zastanów się…

- Dlaczego `Mutex` może chronić między procesami, a `lock` nie?

  **Odpowiedź:** Mutex nazwany jest zasobem systemowym widocznym dla wielu procesów. `lock` działa tylko na obiektach w pamięci jednego procesu.
- Co oznacza, że `AbandonedMutexException` jest rzucany do procesu, który *przejął* mutex, a nie do tego, który go porzucił?

  **Odpowiedź:** Wyjątek dostaje wątek, który przejął mutex, bo poprzedni właściciel zakończył się bez jego zwolnienia. Ten, który porzucił mutex, już nic nie dostaje. Dane mogą być niespójne, więc przejmujący musi je sprawdzić.
- Jak zachowa się aplikacja, jeśli dwie instancje użyją różnych nazw mutexu?

  **Odpowiedź:** Każda instancja blokuje własny mutex, więc nie wzajemnie się nie synchronizują. Aby synchronizacja działała, nazwa musi być identyczna.

## 9. Podsumowanie

- Nazwany `Mutex` synchronizuje procesy na tej samej maszynie.
- Zawsze zwalniaj mutex w `finally` i obsługuj `AbandonedMutexException`.
- Sprawdzaj zachowanie na platformie docelowej.

## 10. Przejście dalej

Lekcja 09 – [Sygnalizowanie gotowości](09-EventSignaling.md): oczekiwanie na gotowość bazy wiedzy, najpierw synchronicznie, potem przez `TaskCompletionSource`.
