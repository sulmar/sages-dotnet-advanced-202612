# Lekcja 02 – Bezpieczna rezerwacja

**Projekt:** AgentHub
**Mechanizmy:** `lock`, `System.Threading.Lock`
**Checkpoint:** sync-02

## 1. Cel

Chronić sekcję krytyczną (sprawdzenie salda i jego zmianę) jedną blokadą, a także odczyty salda, tak aby żaden wątek nie widział stanu w połowie operacji.

## 2. Wymaganie biznesowe

Rezerwacja budżetu musi być bezpieczna dla wszystkich agentów. Stan salda nie może być odczytany ani zmieniony w sposób, który łamie regułę „nie rezerwuj więcej niż jest”.

## 3. Stan początkowy

- Lekcja 01 zakończona. Wiemy, że `UnsafeBudget` powoduje wyścig.
- W `Budget.cs` istnieje klasa `Budget` z polem `private readonly Lock _gate = new();` oraz metodą `TryReserve` opakowaną w `lock (_gate)`.
- W `Program.cs` jest `new Budget(100m)`.

> Uwaga o repozytorium: obecny kod zawiera już wersję z blokadą. Ta lekcja opisuje, dlaczego jest potrzebna, i domyka jeden brak: właściwość `Balance` czyta pole bez blokady.

## 4. Diagram

![Bezpieczna rezerwacja](Diagrams/02-sync.svg)

[Diagrams/02-sync.svg](Diagrams/02-sync.svg)

Diagram pokazuje dwóch agentów, którzy czekają na wejście do sekcji krytycznej. Tylko jeden wątek może w danym momencie sprawdzić i zmienić saldo.

## 5. Kroki zmian w kodzie

1. Otwórz `src/AgentHub/Budget.cs`. Porównaj `UnsafeBudget.TryReserve` z `Budget.TryReserve`. Zauważ, że w `Budget` cała logika (sprawdzenie, sleep, odjęcie) jest w `lock (_gate)`.
2. Zwróć uwagę na komentarze w pliku: `object` jako blokada (`_gate = new()` typu `object`) oraz nowa blokada `Lock`. Obie działają jako `lock`; `Lock` jest dedykowanym typem od .NET 9. W .NET 10 używamy `Lock`.
3. W `Program.cs` upewnij się, że jest `new Budget(100m)`. Uruchom aplikację kilka razy i porównaj wynik z lekcją 01.
4. Dodaj blokowany odczyt salda w `Budget.cs`:
   ```csharp
   public decimal Balance
   {
       get
       {
           lock (_gate)
           {
               return _balance;
           }
       }
   }
   ```
5. Opcjonalnie zapoznaj się z zapisem bez słowa kluczowego `lock`, który jest w komentarzu w `Budget.cs`:
   ```csharp
   using Lock.Scope scope = _gate.EnterScope();
   ```
   Zwróć uwagę na `Dispose` (przez `using`) zamiast `finally`.
6. Uruchom aplikację ponownie.

## 6. Oczekiwany rezultat

- Dokładnie dwie z trzech rezerwacji zostają zaakceptowane, trzecia jest odrzucona.
- Końcowe saldo to 20 zł i zgadza się z sumą zaakceptowanych rezerwacji.
- Kolejność, w której wątki zdobywają blokadę, może być różna przy każdym uruchomieniu. Stała jest reguła biznesowa, nie kolejność.
- Odczyt `Balance` może poczekać na zakończenie trwającej rezerwacji. To zachowanie jest zamierzone.

## 7. Pułapki

- **Długa praca pod blokadą.** `Thread.Sleep` symulujący przetwarzanie leży w sekcji krytycznej, więc wszystkie rezerwacje idą po kolei. To bezpieczne, ale wolne. W prawdziwym kodzie trzymaj blokadę tylko tak długo, jak to konieczne.
- **Brak blokady przy odczycie.** Samo `lock` przy zapisie nie wystarcza, jeśli odczyt idzie bez blokady.
- **`await` pod blokadą.** W bloku `lock` nie wolno użyć `await` (kompilator nie pozwoli). Nie próbuj obejść tego przez `Monitor` albo `Lock.Scope` w metodzie asynchronicznej.
- **Blokada na publicznym obiekcie.** Nie blokuj na `this`, na `string` ani na obiekcie przekazanym z zewnątrz – inny kod może wejść na tę samą blokadę.

## 8. Zastanów się…

- Dlaczego odczyt `_balance` bez blokady może zwrócić wartość sprzed rezerwacji, która już trwa?

  **Odpowiedź:** Odczyt bez blokady nie gwarantuje widoczności zapisu innego wątku ani tego, że zapis już się zakończył. Blokada chroni też widoczność, więc odczyt pod `lock` zwraca aktualny stan.
- Co się stanie, jeśli wewnątrz `lock` wywołamy metodę, która też bierze tę samą blokadę? (Sprawdź dokumentację `Lock` i zachowanie przy wejściu rekurencyjnym.)

  **Odpowiedź:** Wejście jest dozwolone, bo `Lock` (podobnie jak `Monitor`) jest rekurencyjny. Nie dojdzie do zakleszczenia, ale każde wejście musi mieć swoje wyjście.
- Czy blokada powinna chronić także `Thread.Sleep`? Jakie są koszty i korzyści?

  **Odpowiedź:** Nie powinna. Trzymanie blokady podczas czekania blokuje wszystkich pozostałych, a korzyść jest niewielka. Czekanie wykonuj poza blokadą.

## 9. Podsumowanie

- `lock` i `System.Threading.Lock` chronią sekcję krytyczną przed równoczesnym dostępem.
- Blokada musi obejmować zarówno sprawdzenie, jak i zmianę, oraz odczyty stanu.
- Wysoka cena blokady to czas oczekiwania. Trzymaj ją krótko.

## 10. Przejście dalej

Lekcja 03 – [Statystyki](03-Interlocked.md): zobaczymy, kiedy wystarczy operacja atomowa zamiast blokady.
