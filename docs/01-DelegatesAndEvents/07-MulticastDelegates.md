# Lekcja 07 – Multicast delegates

**Projekt:** `src/AgentHub`
**Cel:** połączyć metody dostarczania w jeden delegat wielokrotny i poznać kolejność wykonania, usuwanie subskrybentów, zachowanie przy wyjątku oraz wartość zwracaną.

## 1. Cel lekcji

Zobaczysz, że jeden delegat może wywołać wiele metod po kolei. Zrozumiesz też, że nie daje to współbieżności ani odporności na wyjątki.

## 2. Wymaganie biznesowe

Raport powinien być dostarczany przez kilka kanałów jednocześnie: e-mail, SMS i Microsoft Teams.

## 3. Zastanów się

**Pytanie:** jeśli wysyłka SMS się nie uda, czy Teams nadal powinien dostać raport?

**Odpowiedź:** tak, o ile wywołania są od siebie niezależne. Wyjątek w jednym delegacie przerywa jednak całe wywołanie multicast, więc każdy kanał trzeba obsłużyć osobno.

## 4. Stan początkowy

Po lekcji 06 raport trafia tylko do jednego kanału:

```csharp
reportSender.Send(report, ReportSender.DeliverySMS, text => text, TimeSpan.FromSeconds(4));
```

![Predicate z lekcji 05](Diagrams/05-predicate.svg)

## 5. Diagram oczekiwanego zachowania

![Multicast](Diagrams/07-multicast.svg)

## 6. Zastanów się

**Pytanie:** trzy metody są dodane przez `+=`. Czy wykonają się równolegle, czy po kolei? W jakiej kolejności?

Zapisz przewidywanie przed uruchomieniem ćwiczeń z sekcji 7.

**Odpowiedź:** po kolei, w kolejności dodania. Delegat wielokrotny wywołuje metody sekwencyjnie, a nie równolegle.

## 7. Zmiany w kodzie

### src/AgentHub/Program.cs

Kanały składamy w jeden delegat `Action<string>`. Lambda dla e-maila zostaje, dodajemy SMS i Teams:

```csharp
Action<string> delivery = text => "Delivering by Email".WriteLine(MessageType.Info);
delivery += ReportSender.DeliverySMS;
delivery += ReportSender.DeliveryTeams;

if (isValid(report))
{
    reportSender.Send(report, delivery, text => text, TimeSpan.FromSeconds(4));
}
```

`ReportSender.cs` pozostaje bez zmian. Metody `DeliverySMS` i `DeliveryTeams` są takie same jak w lekcji 01.

### Ćwiczenia (osobny projekt konsolowy, nie zapisuj ich w repozytorium)

**Ćwiczenie 1 – kolejność i `GetInvocationList`**

```csharp
void Ok(string s) => Console.WriteLine($"  OK {s}");

Action<string> d = s => Ok("A " + s);
d += s => Ok("B " + s);
d += s => Ok("C " + s);
Console.WriteLine($"count={d.GetInvocationList().Length}");
d("x");
```

**Ćwiczenie 2 – usuwanie przez `-=`**

```csharp
Action<string> e = ReportSender.DeliverySMS;
e += ReportSender.DeliveryTeams;
e += ReportSender.DeliverySMS;
e -= ReportSender.DeliverySMS;
Console.WriteLine($"count={e.GetInvocationList().Length}");
e("x");
```

**Ćwiczenie 3 – wyjątek w jednej metodzie**

```csharp
void Boom(string s) => throw new InvalidOperationException("SMS gateway down");

Action<string> f = s => Console.WriteLine("  OK first");
f += Boom;
f += s => Console.WriteLine("  OK third");
try { f("x"); }
catch (Exception ex) { Console.WriteLine("  caught: " + ex.Message); }
```

**Ćwiczenie 4 – `Func` jako delegat wielokrotny**

```csharp
Func<string, string> g = s => "one";
g += s => "two";
g += s => "three";
Console.WriteLine("result=" + g("x"));
```

**Ćwiczenie 5 – czas wykonania**

```csharp
Action<string> slow = s =>
{
    Thread.Sleep(1000);
    Console.WriteLine($"  slow done thread={Environment.CurrentManagedThreadId}");
};
var sw = System.Diagnostics.Stopwatch.StartNew();
Action<string> h = slow;
h += slow;
h += slow;
h("x");
Console.WriteLine($"total={sw.Elapsed.TotalSeconds:0.0}s");
```

## 8. Oczekiwany rezultat

**Repozytorium (trzy kanały, czasy orientacyjne):**

```
[00.004s] [#01] Sending report...
[04.009s] [#01] Delivering by Email
[04.010s] [#01] Delivering by SMS
[04.010s] [#01] Delivering by Teams
[04.010s] [#01] Report sent: Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.
```

**Ćwiczenie 1:**

```
count=3
  OK A x
  OK B x
  OK C x
```

**Ćwiczenie 2:** `-=` usuwa ostatnie wystąpienie metody z listy. Z trzech wpisów `[SMS, Teams, SMS]` zostają dwa: `[SMS, Teams]`.

```
count=2
Delivering by SMS
Delivering by Teams
```

**Ćwiczenie 3:** pierwsza metoda się wykonuje, wyjątek przerywa łańcuch, a trzecia metoda nie zostaje wywołana.

```
  OK first
  caught: SMS gateway down
```

**Ćwiczenie 4:** wynik `Func` z delegatu wielokrotnego to wynik ostatniej metody.

```
result=three
```

**Ćwiczenie 5:** trzy wywołania po 1 s zajmują około 3 s, w tym samym wątku.

```
  slow done thread=1
  slow done thread=1
  slow done thread=1
total=3,0s
```

## 9. Pułapki

- **Wyjątek przerywa resztę.** Jeśli `DeliverySMS` rzuci wyjątek, `DeliveryTeams` się nie wykona. Delegat wielokrotny nie zbiera wyjątków i nie jest odpornym mechanizmem dostarczania.
- **Wartość zwracana `Func`.** Wynikiem jest wartość ostatniej metody, a wyniki pozostałych są tracone. Jeśli potrzebujesz wszystkich, użyj `GetInvocationList()`.
- **`-=` usuwa jedno wystąpienie.** Gdy ta sama metoda została dodana dwa razy, `-=` usuwa tylko ostatnie wystąpienie.
- **Brak współbieżności.** Trzy wolne kanały zajmują sumę swoich czasów, a nie czas najwolniejszego z nich. Ten problem rozwiążemy w module o programowaniu asynchronicznym.
- **Pusty delegat.** Wywołanie delegatu równego `null` rzuca `NullReferenceException`. Używaj `deliveryMethod?.Invoke(...)` albo upewnij się, że delegat został zainicjowany.

## 10. Podsumowanie

- `+=` i `-=` składają i rozkładają delegat wielokrotny.
- Wywołanie wykonuje metody po kolei, w kolejności dodania.
- Wyjątek w jednej metodzie przerywa resztę.
- Wartość `Func` to wynik ostatniej metody. Wszystkie wyniki uzyskasz przez `GetInvocationList()`.

## 11. Dalej

Lekcja 08: po zakończeniu wysyłki chcemy powiadomić niezależne komponenty. Najpierw pokażemy rozwiązanie z publicznym delegatem i jego ograniczenia.

[Przejdź do lekcji 08 – Zdarzenia](08-Events.md)
