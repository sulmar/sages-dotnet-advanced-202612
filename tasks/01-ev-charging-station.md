# Zadanie – Stacja ładowania pojazdów elektrycznych

## Opis zadania

Utwórz aplikację konsolową w języku C#, która symuluje działanie stacji ładowania pojazdów elektrycznych.

Stacja posiada ograniczoną liczbę stanowisk ładowania. Jeżeli wszystkie stanowiska są zajęte, kolejne pojazdy muszą oczekiwać na zwolnienie jednego z nich. Po zakończeniu ładowania stanowisko staje się dostępne dla następnego pojazdu.

![Stacja ładowania pojazdów elektrycznych – schemat poglądowy](01-ev-charging-station.svg)

*Rys. 1. Schemat poglądowy stacji ładowania: kolejka pojazdów oczekujących oraz trzy stanowiska ładowania.*

## Wymagania funkcjonalne

- Stacja posiada 3 stanowiska ładowania.
- Do stacji przyjeżdża jednocześnie 10 pojazdów.
- Każdy pojazd posiada unikalny identyfikator.
- Czas ładowania każdego pojazdu wynosi losowo od 5 do 10 sekund.
- Jednocześnie mogą ładować się maksymalnie 3 pojazdy.
- Pojazdy oczekujące na wolne stanowisko nie powinny blokować wątków.
- Aplikacja wyświetla w konsoli informacje o przyjeździe pojazdu, rozpoczęciu oraz zakończeniu ładowania.
- Stanowisko musi zostać zwolnione również w przypadku wystąpienia wyjątku podczas ładowania.
- Aplikacja kończy działanie po zakończeniu ładowania wszystkich pojazdów.

## Wymagania techniczne

Utwórz klasę `ChargingStation`, która przyjmuje w konstruktorze maksymalną liczbę stanowisk ładowania i udostępnia asynchroniczną metodę:

```csharp
public Task ChargeVehicleAsync(int vehicleId)
```

Do ograniczenia liczby jednocześnie ładowanych pojazdów wykorzystaj `SemaphoreSlim`, a do oczekiwania na zakończenie wszystkich operacji wykorzystaj `Task.WhenAll`.

## Zadania dodatkowe

1. Dodaj możliwość określenia liczby stanowisk oraz pojazdów przez użytkownika.
2. Wprowadź maksymalny czas oczekiwania na wolne stanowisko. Po jego przekroczeniu pojazd opuszcza stację.
3. Dodaj liczniki pojazdów oczekujących, ładowanych oraz naładowanych. Zapewnij bezpieczeństwo współbieżnej aktualizacji liczników.
4. Raportuj postęp ładowania każdego pojazdu co 20%.
5. Dodaj możliwość awaryjnego zatrzymania stacji za pomocą `CancellationToken`.
6. Po zakończeniu symulacji wyświetl raport zawierający statystyki pracy stacji oraz całkowity czas ładowania wszystkich pojazdów.

## Raport końcowy (opcjonalny)

Po zakończeniu symulacji wyświetl w konsoli raport podsumowujący pracę stacji ładowania.

Raport powinien zawierać liczbę obsłużonych pojazdów, liczbę dostępnych stanowisk, maksymalną liczbę jednocześnie ładowanych pojazdów oraz całkowity czas trwania symulacji.

Przykładowy wynik w konsoli:

```text
══════════════════════════════════════
       RAPORT STACJI ŁADOWANIA
══════════════════════════════════════
Liczba stanowisk:                  3
Liczba pojazdów:                  10
Pojazdy naładowane:               10
Pojazdy oczekujące:                0
Pojazdy w trakcie ładowania:       0
──────────────────────────────────────
Całkowity czas symulacji:     28,6 s
══════════════════════════════════════

Symulacja zakończona pomyślnie.
```

## Monitorowanie pracy stacji w czasie rzeczywistym (opcjonalne)

Rozbuduj aplikację o panel monitorowania pracy stacji ładowania, który będzie automatycznie odświeżany w konsoli co sekundę.

np. Oczekujące pojazdy: 7, 8, 9, 10

## Czas na wykonanie

**60 min**
