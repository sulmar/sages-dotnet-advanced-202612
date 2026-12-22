# Lekcja 09 – Sygnalizowanie gotowości

**Projekt:** AgentHub
**Mechanizmy:** `ManualResetEventSlim`, `AutoResetEvent`, `TaskCompletionSource`
**Checkpoint:** sync-09

## 1. Cel

Pokazać, jak jeden wątek sygnalizuje innym gotowość, najpierw przez blokujące czekanie, a potem przez asynchroniczne zadanie, i porównać oba podejścia.

## 2. Wymaganie biznesowe

Baza wiedzy musi zostać zainicjalizowana, zanim agenci zaczną z niej korzystać. Agenci mają czekać na sygnał gotowości, a nie sprawdzać stanu w pętli.

## 3. Stan początkowy

- Lekcja 08 zakończona.
- `KnowledgeBase` z lekcji 07 istnieje. Inicjalizacja jest symulowana (np. `Thread.Sleep` albo `Task.Delay`).
- Nowy plik nie jest konieczny; zmiany są w `KnowledgeBase.cs` i `Program.cs`.

## 4. Diagram

![Sygnalizowanie gotowości](Diagrams/09-sync.svg)

[Diagrams/09-sync.svg](Diagrams/09-sync.svg)

Diagram pokazuje etap inicjalizacji, sygnał gotowości i agentów, którzy na niego czekają.

## 5. Kroki zmian w kodzie

1. W `KnowledgeBase.cs` dodaj zdarzenie gotowości i metodę inicjalizacji:
   ```csharp
   private readonly ManualResetEventSlim _ready = new(false);

   public void Initialize()
   {
       Thread.Sleep(TimeSpan.FromSeconds(2)); // symulacja ładowania indeksu
       _ready.Set();
   }

   public void WaitUntilReady(TimeSpan timeout) => _ready.Wait(timeout);
   ```
   `_ready.Wait(timeout)` zwraca `bool`, sprawdź go.
2. W `Program.cs` na czas lekcji uruchom `Initialize` w tle i trzech agentów, które wołają `WaitUntilReady` przed zapytaniem.
3. Zamień `ManualResetEventSlim` na `AutoResetEvent`. Zauważ, że `Set` budzi tylko jednego czekającego, a stan po wybudzeniu zostaje zresetowany.
4. Dodaj wersję asynchroniczną z `TaskCompletionSource<bool>`:
   ```csharp
   private readonly TaskCompletionSource _readyTcs = new(TaskCreationOptions.RunContinuationsAsynchronously);

   public Task WaitUntilReadyAsync() => _readyTcs.Task;

   // w Initialize, po załadowaniu: _readyTcs.TrySetResult();
   ```
   Zauważ, że `await` nie blokuje wątku.
5. Porównaj oba podejścia: czy inny wątek ma „zablokowany” wątek roboczy, czy tylko oczekującą operację.

## 6. Oczekiwany rezultat

- Agenci wywołujący `WaitUntilReady` czekają na inicjalizację i startują po jej zakończeniu.
- `ManualResetEventSlim` po `Set` przepuszcza wszystkich kolejnych czekających, dopóki nie zostanie wywołany `Reset`.
- `AutoResetEvent` przepuszcza jednego czekającego na jedno `Set`; pozostali czekają dalej.
- Wersja z `TaskCompletionSource` nie blokuje wątku w oczekiwaniu.

## 7. Pułapki

- **Blokujące `Wait` w kodzie asynchronicznym.** Czekanie przez `Wait` w `async` blokuje wątek puli. Dla kodu asynchronicznego użyj `TaskCompletionSource`.
- **`AutoResetEvent` przy wielu czekających.** Jedno `Set` budzi tylko jednego; pozostali zostają uśpieni.
- **Zapomniany `Set`.** Agenci czekają do timeoutu albo na zawsze. Zawsze sprawdzaj wynik `Wait` (`bool`).
- **Ponowne `TrySetResult` / `SetResult`.** `SetResult` na już ukończonym `TaskCompletionSource` rzuca wyjątek; użyj `TrySetResult`.
- **Brak `RunContinuationsAsynchronously`.** Kontynuacje mogą wykonać się synchronicznie w wątku, który wywołał `SetResult`.

## 8. Zastanów się…

- Kiedy `ManualResetEventSlim` jest lepszy od `AutoResetEvent`?

  **Odpowiedź:** `ManualResetEventSlim` pozostaje w stanie sygnalizowanym, aż ktoś go zresetuje, więc budzi wszystkich czekających. `AutoResetEvent` budzi jeden wątek i sam się resetuje.
- Czego brakuje w `ManualResetEventSlim`, żeby użyć go w `await`?

  **Odpowiedź:** Brakuje metody asynchronicznej. `ManualResetEventSlim` ma tylko blokujące `Wait`, więc nie da się go użyć w `await` bez blokowania wątku.
- Czy `TaskCompletionSource` nadaje się do wielokrotnej sygnalizacji? Co wtedy?

  **Odpowiedź:** Nie nadaje się. `TaskCompletionSource` można ustawić tylko raz: `SetResult` przy drugim wywołaniu rzuca wyjątek, a `TrySetResult` zwraca `false`. Do wielokrotnej sygnalizacji lepsze jest zdarzenie albo nowy `TaskCompletionSource` na każdą fazę.

## 9. Podsumowanie

- Zdarzenia sygnalizują zmianę stanu między wątkami.
- `ManualResetEventSlim` i `AutoResetEvent` blokują; `TaskCompletionSource` działa asynchronicznie.
- Wybór zależy od tego, czy czekający może być zablokowany, i od liczby czekających.

## 10. Przejście dalej

Lekcja 10 – [Synchronizacja faz](10-Barrier.md): stała grupa workerów przechodzi przez fazy indeksowania.
