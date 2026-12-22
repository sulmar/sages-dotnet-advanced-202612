# Lekcja 03 – Statystyki

**Projekt:** AgentHub
**Mechanizmy:** `Interlocked.Increment`, `Interlocked.Add`, `Interlocked.CompareExchange`
**Checkpoint:** sync-03

## 1. Cel

Porównać licznik bez synchronizacji z licznikiem atomowym i zobaczyć, kiedy operacja atomowa wystarcza zamiast blokady.

## 2. Wymaganie biznesowe

Platforma zlicza, ile zgłoszeń zostało przeanalizowanych przez agentów działających równolegle. Liczba musi być dokładna, a agenty nie mogą czekać na siebie tylko po to, żeby zwiększyć licznik.

## 3. Stan początkowy

- Lekcja 02 zakończona. `Budget` jest chroniony blokadą.
- W `src/AgentHub/Agents/CustomerFeedbackAgent.cs` jest już użyty `Interlocked.Add(ref counter, 1)` wewnątrz `Parallel.ForEachAsync`, ale wynik nie jest czekany (`await`) i licznik może być odczytany przed zakończeniem pracy. Nie poprawiamy tego w tej lekcji – to osobny błąd do przemyślenia.
- Nowy plik dla tej lekcji: `src/AgentHub/Statistics.cs` (klasa `ReservationStatistics`). Nie tworzymy osobnego projektu.

## 4. Diagram

![Statystyki](Diagrams/03-sync.svg)

[Diagrams/03-sync.svg](Diagrams/03-sync.svg)

Diagram pokazuje wielu agentów zwiększających jeden licznik. Każda zmiana musi być niepodzielna.

## 5. Kroki zmian w kodzie

1. Utwórz `src/AgentHub/Statistics.cs` z klasą, która ma dwie wersje licznika:
   ```csharp
   namespace AgentHub;

   public class ReservationStatistics
   {
       private int _plainCount;
       private int _atomicCount;
       private long _totalGrosze; // decimal nie obsługuje Interlocked – trzymamy grosze w long

       public void IncrementPlain() => _plainCount++;

       public void IncrementAtomic() => System.Threading.Interlocked.Increment(ref _atomicCount);

       public void AddAmount(decimal amount) =>
           System.Threading.Interlocked.Add(ref _totalGrosze, (long)(amount * 100));

       public int PlainCount => _plainCount;
       public int AtomicCount => _atomicCount;
       public long TotalGrosze => System.Threading.Interlocked.Read(ref _totalGrosze);
   }
   ```
2. W `Program.cs` (na czas lekcji, po rezerwacjach budżetu) uruchom `Parallel.For` z milionem iteracji, który wywołuje `IncrementPlain` i `IncrementAtomic`. Na końcu wypisz obie wartości przez `WriteLine(MessageType.Diagnostic)`.
3. Uruchom aplikację kilka razy i porównaj wartości.
4. Dodaj metodę `TryRaiseMax` z użyciem `Interlocked.CompareExchange`, która ustawia najwyższą obserwowaną wartość (np. długość kolejki):
   ```csharp
   public void ObserveMax(int value)
   {
       int current;
       do
       {
           current = Volatile.Read(ref _maxObserved);
           if (value <= current) return;
       }
       while (Interlocked.CompareExchange(ref _maxObserved, value, current) != current);
   }
   ```
   Pamiętaj o `using System.Threading;` i polu `private int _maxObserved;`.
5. Sprawdź, że `Interlocked.CompareExchange` wykonuje zapis tylko wtedy, gdy wartość w polu nadal jest `current`. W przeciwnym razie pętla próbuje ponownie.
6. Po lekcji usuń tymczasowy kod z `Program.cs`, zostawiając klasę `ReservationStatistics` do kolejnych lekcji.

## 6. Oczekiwany rezultat

- Wersja bez synchronizacji zwykle pokazuje mniejszą wartość niż milion. Brakujące inkrementacje to utracone aktualizacje.
- Wersja `Interlocked.Increment` zawsze pokazuje milion.
- `CompareExchange` ustawia maksimum poprawnie nawet przy równoległym wywołaniu.
- Wartość kwot (`AddAmount`) zlicza się bez blokady, bo `Interlocked.Add` działa na `long`.

## 7. Pułapki

- **`decimal` nie jest obsługiwany przez `Interlocked`.** Przechowuj kwoty jako `long` (grosze) albo używaj blokady.
- **Atomowość pojedynczej operacji nie chroni złożonej logiki.** `if (_x < limit) _x += 1;` to dwie operacje – do tego potrzebna jest blokada albo pętla `CompareExchange`.
- **`counter++` wygląda jak jedna operacja, ale nią nie jest.** Odczyt, dodanie i zapis mogą się przeplatać.
- **Odczyt `long` na 32-bitowym procesie** wymaga `Interlocked.Read` lub `Volatile.Read`, bo nie jest atomowy bez nich.

## 8. Zastanów się…

- Dlaczego pętla `CompareExchange` może się wykonać więcej niż raz? Co oznacza wartość zwracana przez `CompareExchange`?

  **Odpowiedź:** Pętla ponawia operację, gdy w międzyczasie inny wątek zmienił wartość. `CompareExchange` zwraca wartość, która była w polu przed operacją. Jeśli jest równa oczekiwanej, zapis się udał, a w przeciwnym razie próbujemy ponownie.
- Kiedy `Interlocked` jest lepszy od `lock`, a kiedy nie wystarcza?

  **Odpowiedź:** `Interlocked` nadaje się do pojedynczych operacji na liczbie (inkrement, dodanie, zamiana). Gdy trzeba chronić kilka pól naraz albo złożoną logikę, potrzebny jest `lock`.
- Dlaczego wyniki z `PlainCount` różnią się między uruchomieniami?

  **Odpowiedź:** Zwykłe `++` składa się z trzech kroków: odczytu, dodania i zapisu. Wątki nadpisują sobie wyniki, więc końcowa wartość zależy od przeplotu wątków.

## 9. Podsumowanie

- `Interlocked` daje atomowe operacje na prostych wartościach bez blokady.
- Do liczników i maksimów wystarcza; do reguł biznesowych złożonych z kilku pól – zwykle nie.
- `decimal` wymaga innego podejścia (grosze w `long` albo blokada).

## 10. Przejście dalej

Lekcja 04 – [Widoczność zmian](04-Volatile.md): flaga zatrzymania przyjmowania pracy i granica tego, co zapewnia `volatile`.
