# Lekcja 07 – Niezależne obliczenia

**Projekt:** `src/AgentHub`
**Cel:** uruchomić kilka niezależnych operacji naraz przez `Parallel.Invoke` i bezpiecznie zebrać ich wyniki.

## 1. Wymaganie biznesowe

Administrator chce raportu o bazie wiedzy: statystyki dokumentów oraz indeks słów. Obie operacje czytają te same dane i nie zależą od siebie.

**Pytanie:** które z tych dwóch operacji muszą poczekać na drugą?

**Odpowiedź:** żadna. `BuildStatistics` i `BuildWordIndex` czytają te same dane, ale piszą do osobnych zmiennych, więc nie zależą od siebie. Wynik zbieramy dopiero po zakończeniu `Parallel.Invoke`.

## 2. Stan początkowy

Punkt wyjścia to lekcja 06. Masz wyszukiwanie w kilku wariantach, ale brakuje raportu o korpusie dokumentów.

> **Powiązanie z repozytorium:** `src/AgentHub/Agents/StatisticsAgent.cs` już uruchamia trzy niezależne metody przez `Parallel.Invoke` z opcjami (`MaxDegreeOfParallelism = 2`). Porównaj tę strukturę z przykładem poniżej.

## 3. Diagram

![Diagram: niezależne obliczenia](Diagrams/07-parallel.svg)

Diagram pokazuje dwie operacje, które czytają dane i zapisują własne wyniki, a potem trafiają do wspólnego raportu.

## 4. Kroki zmian z kodem

### Krok 1. Dwie niezależne operacje

```csharp
CorpusStatistics? statistics = null;
IReadOnlyDictionary<string, int>? wordIndex = null;

Parallel.Invoke(
    () => statistics = BuildStatistics(),
    () => wordIndex = BuildWordIndex());

return new CorpusReport(statistics!, wordIndex!);
```

- `BuildStatistics` liczy liczbę dokumentów, średnią, minimum i maksimum liczby słów.
- `BuildWordIndex` liczy, w ilu dokumentach występuje każde słowo.

Każda operacja zapisuje do własnej zmiennej. Nie współdzielą struktury, więc nie potrzebują blokady.

### Krok 2. Wypisanie raportu

Wypisz statystyki i trzy najczęstsze słowa z indeksu. Komunikaty pokażą, na których wątkach działały operacje.

## 5. Oczekiwany rezultat

- Raport zawiera statystyki i trzy najczęstsze słowa.
- Czas całości to kilkanaście milisekund.
- Wynik jest taki sam przy każdym uruchomieniu.

**Pytanie:** czy warto uruchamiać równolegle operacje, które trwają kilka milisekund?

**Odpowiedź:** zwykle nie. Narzut planowania i startu wątków może przewyższyć zysk, więc równoległość opłaca się przy dłuższych operacjach.

## 6. Omówienie

- `Parallel.Invoke` czeka na wszystkie akcje i propaguje wyjątki jako `AggregateException`.
- Operacje są niezależne tylko wtedy, gdy nie piszą do wspólnej struktury. Wspólny słownik wymagałby synchronizacji (lekcja 04).
- Kolejność wykonania akcji nie jest gwarantowana.

## 7. Pułapki

- Przypisanie do wspólnej zmiennej z wielu akcji to już współdzielony stan. W tym przykładzie każda akcja ma własną zmienną.
- `Parallel.Invoke` nie jest celem samym w sobie. Używaj go, gdy operacje rzeczywiście są niezależne.
- Nie zakładaj kolejności wypisywania komunikatów z różnych akcji.

## 8. Podsumowanie

- `Parallel.Invoke` uruchamia kilka niezależnych operacji i czeka na ich zakończenie.
- Niezależność oznacza brak wspólnego zapisu. Jeśli go potrzebujesz, wróć do wzorców z lekcji 04.
- Wynik zbierasz po zakończeniu wszystkich akcji.

## 9. Dalej

Następna lekcja: [08 – Przerywanie wyszukiwania](08-Cancellation.md). Dodasz możliwość anulowania pracy wykonywanej równolegle.
