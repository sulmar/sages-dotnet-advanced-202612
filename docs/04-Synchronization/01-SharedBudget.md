# Lekcja 01 – Wspólny budżet

**Projekt:** AgentHub
**Mechanizmy:** race condition
**Checkpoint:** sync-01

## 1. Cel

Zobaczyć, co się dzieje, gdy kilka wątków wykonuje sekwencję „sprawdź saldo → zarezerwuj → zapisz saldo” bez żadnej synchronizacji.

## 2. Wymaganie biznesowe

Budżet zespołu wynosi 100 zł. Trzech agentów (finansowy, ryzyka, techniczny) równocześnie chce zarezerwować po 40 zł.

Oczekiwany wynik biznesowy:

- dokładnie dwie rezerwacje są zaakceptowane (40 + 40 = 80 zł),
- trzecia zostaje odrzucona, bo zostało tylko 20 zł,
- saldo na koniec to 20 zł.

## 3. Stan początkowy

- Projekt po poprzednich modułach, `src/AgentHub` uruchamia się poleceniem `dotnet run --project src/AgentHub`.
- `Program.cs` tworzy budżet i uruchamia trzy `Task.Run(() => budget.TryReserve(40m))`.
- W `Budget.cs` znajduje się klasa `UnsafeBudget` – metoda `TryReserve` czyta saldo, czeka 1 sekundę (symulacja przetwarzania) i dopiero potem zapisuje nowe saldo.

> Uwaga o repozytorium: w obecnym kodzie `Program.cs` używa już klasy `Budget` z blokadą (lekcja 02). W tej lekcji wracamy do wersji bez blokady, żeby pokazać błąd. Po lekcji wracamy do `Budget` w lekcji 02.

## 4. Diagram

![Wspólny budżet](Diagrams/01-sync.svg)

[Diagrams/01-sync.svg](Diagrams/01-sync.svg)

Diagram pokazuje, że dwa wątki mogą odczytać to samo saldo, zanim którykolwiek je zapisze.

## 5. Kroki zmian w kodzie

1. Otwórz `src/AgentHub/Budget.cs` i przeczytaj `UnsafeBudget.TryReserve`. Zwróć uwagę, że odczyt `_balance` jest przed `Thread.Sleep`, a zapis po nim.
2. Otwórz `src/AgentHub/Program.cs`. Zamień `new Budget(100m)` na `new UnsafeBudget(100m)`.
3. Uruchom aplikację:
   ```bash
   dotnet run --project src/AgentHub
   ```
4. Zapisz w notatkach, ile rezerwacji zostało zaakceptowanych i jakie jest końcowe saldo. Uruchom aplikację jeszcze dwa razy.
5. Przywróć `new Budget(100m)` w `Program.cs` na koniec lekcji, żeby kolejna lekcja zaczynała od bezpiecznej wersji. Możesz też zostawić `UnsafeBudget` w osobnym, wyłączonym scenariuszu – nie twórz menu.

## 6. Oczekiwany rezultat

- Wypisywany wynik jest niespójny z regułami biznesowymi: w przypadku wyścigu trzy rezerwacje mogą zostać zaakceptowane, mimo że budżet na to nie pozwala.
- Saldo po wyścigu nie odpowiada sumie zaakceptowanych rezerwacji. Każdy wątek zapisuje wynik obliczony od salda 100 zł, więc część zmian się „gubi”.
- Wynik zależy od czasu. Opóźnienie 1 sekundy sprawia, że wątki bardzo często nakładają się na siebie, ale przy każdym uruchomieniu nie ma gwarancji, że wyścig się pojawi. Dlatego mówimy o kontrolowanym wyścigu.

## 7. Pułapki

- **„U mnie działa”** – brak błędu w jednym uruchomieniu nie oznacza, że kod jest poprawny. Race condition jest zależny od czasu.
- **Sleep nie jest synchronizacją.** Dodanie `Thread.Sleep` w innym miejscu nie usuwa wyścigu, tylko go przesuwa.
- **Odczyt salda w `if` i zapis w osobnej linii to dwie operacje.** Nie zakładaj, że ich wynik jest spójny.

## 8. Zastanów się…

- Dlaczego trzy wątki mogą jednocześnie uznać, że 100 zł wystarcza na 40 zł?

  **Odpowiedź:** Odczyt salda i jego zmniejszenie to dwie osobne operacje. Wątki mogą odczytać to samo saldo (100 zł) przed zapisem, więc każdy uzna, że rezerwacja się zmieści.
- Które fragmenty `TryReserve` powinny być niepodzielne (atomowe) jako całość?

  **Odpowiedź:** Sprawdzenie salda i odjęcie kwoty muszą tworzyć jedną niepodzielną całość. Tylko wtedy nikt nie wstawi się między nie.
- Czy `Task.WhenAll` sam w sobie zapewnia bezpieczny dostęp do `budget`?

  **Odpowiedź:** Nie. `Task.WhenAll` tylko czeka na zakończenie zadań. Nie synchronizuje dostępu do współdzielonego obiektu.

## 9. Podsumowanie

- Race condition to błąd zależny od kolejności wykonania wątków.
- Sekwencja „odczyt – sprawdzenie – zapis” musi być chroniona jako całość.
- W kolejnej lekcji dodamy blokadę i zobaczymy, jak zmienia się wynik.

## 10. Przejście dalej

Lekcja 02 – [Bezpieczna rezerwacja](02-Lock.md): zastosujemy `lock` i `System.Threading.Lock` w `Budget`.
