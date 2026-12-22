# Lekcja 06 – Closures

**Projekt:** `src/AgentHub`
**Cel:** zrozumieć, że lambda przechwytuje zmienną, a nie jej wartość z chwili utworzenia, i zobaczyć, jak to wpływa na wynik w zwykłym kodzie oraz w pętli `for`.

## 1. Cel lekcji

Zobaczysz, kiedy lambda widzi bieżącą wartość zmiennej, a kiedy jej kopię, i jak tego uniknąć w pętli.

## 2. Wymaganie biznesowe

Reguły walidacji zależą od konfiguracji: maksymalna długość raportu to 500 albo 1000 znaków, zależnie od ustawienia użytkownika.

## 3. Zastanów się

**Pytanie:** jak lambda w `Predicate` ma odczytać wartość ustawioną przez użytkownika, skoro została utworzona wcześniej?

**Odpowiedź:** nie trzeba niczego kopiować. Lambda przechwytuje zmienną `maxReportLength`, więc przy każdym wywołaniu odczyta jej aktualną wartość. Wystarczy zmienić wartość zmiennej.

## 4. Stan początkowy

Po lekcji 05 limit jest wpisany na stałe w lambdzie:

```csharp
Predicate<string> isValid = text =>
    !string.IsNullOrWhiteSpace(text)
    && text.Length <= 500
    && text.Contains("Rekomendujemy", StringComparison.OrdinalIgnoreCase);
```

**Stan:** zmiana limitu wymaga edycji kodu lambdy.

![Predicate z lekcji 05](Diagrams/05-predicate.svg)

## 5. Diagram oczekiwanego zachowania

![Closure](Diagrams/06-closures.svg)

## 6. Zastanów się

**Pytanie:** zmienna `max` ma wartość 500. Tworzysz lambdę `t => t.Length <= max`, a potem zmieniasz `max` na 100. Jaki będzie wynik dla raportu o długości 150?

Zanim sprawdzisz odpowiedź, zapisz własną przewidywaną odpowiedź.

**Odpowiedź:** `False`. Lambda odczytuje `max` w chwili wywołania, więc po zmianie na 100 raport o długości 150 nie przechodzi.

## 7. Zmiany w kodzie

### src/AgentHub/Program.cs

Limit przenosimy do zmiennej lokalnej, którą lambda przechwytuje:

```csharp
// Konfiguracja: 500 albo 1000 znaków.
var maxReportLength = 500;

Predicate<string> isValid = text =>
    !string.IsNullOrWhiteSpace(text)
    && text.Length <= maxReportLength
    && text.Contains("Rekomendujemy", StringComparison.OrdinalIgnoreCase);
```

`ReportSender.cs` pozostaje bez zmian.

### Ćwiczenia (osobny projekt konsolowy, nie zapisuj ich w repozytorium)

Utwórz tymczasowy projekt konsolowy (`dotnet new console -n ClosuresDemo`) i uruchom poniższe fragmenty w `Program.cs`.

**Ćwiczenie 1 – zmiana zmiennej po utworzeniu delegatu**

```csharp
var max = 500;
Predicate<string> valid = t => t.Length <= max;
Console.WriteLine($"Before change: {valid(new string('a', 150))}");
max = 100;
Console.WriteLine($"After change:  {valid(new string('a', 150))}");
```

**Ćwiczenie 2 – zmienna pętli `for`**

```csharp
var actions = new List<Action>();
for (int i = 0; i < 3; i++) actions.Add(() => Console.Write(i + " "));
foreach (var a in actions) a();
```

**Poprawka – lokalna kopia w ciele pętli**

```csharp
var actions = new List<Action>();
for (int i = 0; i < 3; i++)
{
    var copy = i;
    actions.Add(() => Console.Write(copy + " "));
}
foreach (var a in actions) a();
```

**Ćwiczenie 3 – `foreach`**

```csharp
var actions = new List<Action>();
foreach (var n in new[] { 0, 1, 2 }) actions.Add(() => Console.Write(n + " "));
foreach (var a in actions) a();
```

**Ćwiczenie 4 – `static` lambda**

```csharp
var max = 500;
Predicate<string> valid = static t => t.Length <= max; // błąd kompilacji
```

## 8. Oczekiwany rezultat

**Repozytorium:** raport o długości 600 znaków, zawierający „Rekomendujemy”, przechodzi walidację, gdy limit to 1000, i zostaje odrzucony, gdy limit to 500. Zmiana `maxReportLength` w jednym miejscu wystarcza.

**Ćwiczenie 1:**

```
Before change: True
After change:  False
```

Raport długości 150 przechodzi przy limicie 500, ale nie przechodzi przy limicie 100. Lambda widzi bieżącą wartość zmiennej.

**Ćwiczenie 2:**

```
3 3 3
```

Wszystkie trzy lambdy wskazują tę samą zmienną `i`, która po zakończeniu pętli ma wartość 3.

**Poprawka:**

```
0 1 2
```

**Ćwiczenie 3:**

```
0 1 2
```

Od C# 5 `foreach` tworzy nową zmienną dla każdej iteracji, więc ten przypadek działa bez kopiowania.

**Ćwiczenie 4:** kompilator zgłasza `CS8820`: statyczna funkcja anonimowa nie może odwoływać się do zmiennej lokalnej `max`. Usunięcie `static` naprawia błąd. Słowo `static` ma sens, gdy lambda nie przechwytuje żadnych zmiennych lokalnych ani `this`. Kompilator wtedy nie tworzy obiektu przechwycenia.

## 9. Pułapki

- **Zmiana po utworzeniu.** Zmiana zmiennej po utworzeniu delegatu jest widoczna przy następnym wywołaniu. To zamierzone, ale łatwo to przeoczyć, gdy zmienna jest współdzielona.
- **Pętla `for` z lambdą.** Wszystkie lambdy dzielą jedną zmienną `i`. Rozwiązaniem jest lokalna kopia wewnątrz ciała pętli.
- **`foreach` nie ma tego problemu** od C# 5, ale warto to zaznaczyć, bo programiści często mylą oba przypadki.
- **Dłuższy czas życia.** Obiekt przechwycenia trzyma zmienną tak długo, jak żyje delegat. Przy długo żyjących delegatach może to przedłużać życie dużych obiektów.
- **`static` a przechwycenie.** Static lambda nie może odwoływać się do zmiennych lokalnych ani do `this`.

## 10. Podsumowanie

- Lambda przechwytuje zmienną (odwołanie do niej), a nie kopiuje wartość.
- Zmiana zmiennej po utworzeniu delegatu jest widoczna przy kolejnym wywołaniu.
- W pętli `for` wszystkie lambdy dzielą jedną zmienną. Lokalna kopia w ciele pętli to rozwiązanie.
- `static` lambda nie przechwytuje niczego.

## 11. Dalej

Lekcja 07: raport ma być dostarczany przez kilka kanałów naraz. Połączymy metody dostarczania w jeden delegat wielokrotny.

[Przejdź do lekcji 07 – Multicast delegates](07-MulticastDelegates.md)
