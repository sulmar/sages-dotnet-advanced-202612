# Lekcja 05 – Limity dostawców

**Projekt:** AgentHub
**Mechanizmy:** `SemaphoreSlim`, `Semaphore`
**Checkpoint:** sync-05

## 1. Cel

Ograniczyć liczbę równoległych zapytań do jednego dostawcy modelu AI i poprawnie zwolnić pozwolenie, także gdy oczekiwanie zostanie anulowane.

## 2. Wymaganie biznesowe

Dostawca modelu AI przyjmuje najwyżej kilka równoległych zapytań od jednego klienta. Pozostałe zapytania czekają w kolejce. Anulowanie zapytania nie może zablokować ani zmniejszyć limitu.

## 3. Stan początkowy

- Lekcja 04 zakończona.
- `src/AgentHub/Agents/AiClient.cs` ma pole `private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(2, 2);`, metodę `SendAsync` i wywołanie `_semaphore.WaitAsync()` oraz `Release()` w `finally`.

> Uwaga o repozytorium: `WaitAsync()` stoi wewnątrz `try`, a `Release()` jest w `finally`. Jeśli `WaitAsync` zostanie anulowany albo rzuci wyjątek, `finally` zwolni pozwolenie, którego nie zdobyto. Ta lekcja to poprawia. Limit w kodzie to 2, a w zadaniu modułu opisano 3 pozwolenia – uzgodnij wartość przed zmianą.

## 4. Diagram

![Limity dostawców](Diagrams/05-sync.svg)

[Diagrams/05-sync.svg](Diagrams/05-sync.svg)

Diagram pokazuje 6 zapytań i 3 pozwolenia. Pozostałe zapytania czekają na zwolnienie miejsca.

## 5. Kroki zmian w kodzie

1. Otwórz `AiClient.cs` i zapisz obecną kolejność: `WaitAsync()` → `try` → `Release()` w `finally`.
2. Przenieś `WaitAsync` przed `try`, z tokenem anulowania:
   ```csharp
   public async Task<string> SendAsync(string prompt, CancellationToken token = default)
   {
       await _semaphore.WaitAsync(token);

       try
       {
           $"HTTP Request {prompt}".WriteLine(MessageType.Started);

           using var content = new StringContent(prompt);
           using var response = await httpClient.PostAsync("/generate", content, token);

           response.EnsureSuccessStatusCode();

           return await response.Content.ReadAsStringAsync(token);
       }
       finally
       {
           _semaphore.Release();
       }
   }
   ```
3. Uruchom aplikację. Zaobserwuj komunikaty „Waiting”: nie więcej niż dwa zapytania są jednocześnie w trakcie.
4. Dodaj anulowanie w Program.cs (istniejący `CancellationTokenSource` z limitem 30 s) i zauważ, że zapytania czekające w kolejce kończą się `OperationCanceledException` bez zwalniania pozwolenia.
5. Opcjonalnie: zobacz, że `Semaphore` (nazwany, z klasy `System.Threading.Semaphore`) działa między procesami. Nie wprowadzaj go do AiClient – tylko porównaj API (`WaitOne`, `Release`).
6. Zmiana limitu do 3 (zgodnie z zadaniem) to osobna decyzja; wykonaj ją po uzgodnieniu.

## 6. Oczekiwany rezultat

- Liczba równoległych wywołań `PostAsync` nie przekracza limitu.
- Anulowanie w trakcie kolejki nie powoduje `SemaphoreFullException` ani utraty pozwolenia.
- Pozwolenia są zawsze zwalniane dokładnie raz, za każdym razem, gdy zostały zdobyte.

## 7. Pułapki

- **`Release` bez wcześniejszego `Wait`.** Zwiększa licznik ponad maksimum i kończy się `SemaphoreFullException`, albo po cichu zawyża limit.
- **`Wait` wewnątrz `try`.** Jeśli `Wait` rzuci wyjątek, `finally` zwolni pozwolenie, którego nie ma.
- **Semafor per instancja.** Jeśli każdy agent utworzy własny `AiClient`, limit nie będzie wspólny. Wspólny limit to jedna instancja używana przez wszystkich.
- **`lock` nie łączy się z `await`.** Semafor jest tu właściwym narzędziem, bo pozwala czekać asynchronicznie.

## 8. Zastanów się…

- Czym różni się `SemaphoreSlim` od `Semaphore` pod względem zasięgu i kosztu?

  **Odpowiedź:** `Semaphore` jest nazwany i działa między procesami, ale wiąże się z zasobem systemowym. `SemaphoreSlim` działa tylko w obrębie procesu, jest lekki i obsługuje `await`.
- Co się stanie, jeśli `PostAsync` rzuci wyjątek przed `Release`? Czy `finally` nadal zadziała?

  **Odpowiedź:** Jeśli `Release` jest w `finally`, zadziała, bo blok `finally` wykonuje się także przy wyjątku. Bez niego slot pozostanie zajęty na zawsze.
- Dlaczego `WaitAsync` z tokenem jest lepsze niż `WaitAsync()` bez tokenu?

  **Odpowiedź:** Token pozwala anulować oczekiwanie, np. przy timeoutcie albo zamykaniu aplikacji. Bez tokenu wątek może czekać bez końca.

## 9. Podsumowanie

- Semafor ogranicza liczbę równoległych operacji.
- Schemat: `WaitAsync` przed `try`, `Release` w `finally`.
- `SemaphoreSlim` działa w obrębie procesu, `Semaphore` może działać między procesami.

## 10. Przejście dalej

Lekcja 06 – [Kontrolowane oczekiwanie](06-Monitor.md): czekanie na uzupełnienie budżetu przez `Monitor`.
