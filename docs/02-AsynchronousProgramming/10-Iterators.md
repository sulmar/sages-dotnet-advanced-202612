# Lekcja 10 – Iteratory i yield return

**Projekt:** `src/YieldDemo`
**Cel:** napisać metodę zwracającą sekwencję przez `yield return`, zrozumieć leniwe wyliczanie i odróżnić je od zwracania całej kolekcji.

## 1. Cel lekcji

Zobaczysz, że `yield return` nie buduje kolekcji w pamięci. Metoda zwraca kolejne elementy w miarę, jak ktoś je wylicza. Ta sama technika w wersji asynchronicznej (`IAsyncEnumerable<T>`) jest podstawą strumieniowania w lekcji 11.

## 2. Wymaganie biznesowe

Raport składa się z wielu dni analiz lub fragmentów danych. Nie chcemy budować całej listy od razu, jeśli odbiorca potrzebuje tylko pierwszych elementów, na przykład czterech pierwszych dni.

## 3. Stan początkowy

Zwracamy gotową tablicę:

```csharp
IEnumerable<string> GetDaysOfWeek()
{
    return ["Pn", "Wt", "Sr", "Cz", "Pt", "Sb", "Nd"];
}
```

Cała tablica powstaje przy pierwszym wywołaniu, nawet jeśli potrzebujemy tylko kilku elementów.

## 4. Iterator z yield return

```csharp
IEnumerable<string> GetLazyDaysOfWeek()
{
    yield return "Pn";
    yield return "Wt";
    yield return "Sr";
    yield return "Cz";
    yield return "Pt";
    yield return "Sb";
    yield return "Nd";
}

foreach (var day in GetLazyDaysOfWeek().Take(4))
{
    Console.WriteLine(day);
}
```

Kompilator zamienia metodę na maszynę stanu. Kod metody wykonuje się dopiero wtedy, gdy `foreach` pyta o kolejny element. `Take(4)` przestaje pytać po czwartym elemencie.

## 5. Leniwość w praktyce

Przykład dydaktyczny (nie ma go w repozytorium), który pokazuje moment wykonania:

```csharp
IEnumerable<string> GenerateDays()
{
    Console.WriteLine("start");
    yield return "Pn";
    Console.WriteLine("po Pn");
    yield return "Wt";
}

var days = GenerateDays();        // nic nie zostało wypisane
Console.WriteLine("przed foreach");

foreach (var day in days)         // dopiero tutaj wykonuje się kod metody
{
    Console.WriteLine(day);
}
```

Wynik: `przed foreach`, `start`, `Pn`, `po Pn`, `Wt`.

## 6. Diagram

![Tablica kontra yield return](Diagrams/10-iterators.svg)

Górny wiersz: tablica powstaje w całości, zanim `Take(4)` weźmie cztery elementy. Dolny wiersz: każdy element powstaje dopiero po kolejnym `MoveNext`, a po czwartym wyliczanie się kończy.

## 7. Pułapki

- **Wielokrotne wyliczanie.** Każde `foreach` uruchamia metodę od nowa. Jeśli wyliczenie jest kosztowne, zapisz wynik przez `ToList()`.
- **`yield` w `try` z `catch`.** Kompilator tego nie dopuszcza. Obsługę błędów zrób wokół `foreach` albo w osobnej metodzie.
- **Parametry `ref` i `out`.** Nie są dozwolone w iteratorach.
- **Odroczone błędy.** Wyjątek z ciała iteratora pojawi się dopiero przy wyliczaniu, a nie przy wywołaniu metody.

## 8. Podsumowanie

`yield return` zwraca elementy jeden po drugim i wykonuje kod tylko tyle, ile potrzeba. Lekcja 11 pokazuje tę samą ideę dla operacji asynchronicznych: `IAsyncEnumerable<T>` i `await foreach`.

[Przejdź do lekcji 11 – Buforowanie kontra strumieniowanie](11-Streaming.md)
