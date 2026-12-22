# Lekcja 05 – Predicate

**Projekt:** `src/AgentHub`
**Cel:** zapisać regułę biznesową jako `Predicate<string>` i użyć jej jako bramki przed operacją, która ma skutki uboczne.

## 1. Cel lekcji

Zobaczysz, jak regułę zapisać jako delegat zwracający `bool`, i jak użyć jej do zablokowania wysyłki niepoprawnego raportu.

## 2. Wymaganie biznesowe

Nie wolno wysyłać raportów, które nie spełniają reguł:

- raport nie może być pusty,
- raport nie może przekraczać 500 znaków,
- raport musi zawierać rekomendację (słowo „Rekomendujemy”, bez względu na wielkość liter).

## 3. Zastanów się

**Pytanie:** co powinno się stać z raportem, który nie przeszedł walidacji: wysłać go częściowo czy wcale?

**Odpowiedź:** wcale. Raport jest jedną całością, a częściowo poprawny tekst nadal narusza reguły. Wysyłka się nie rozpoczyna, a użytkownik dostaje komunikat o błędzie.

## 4. Stan początkowy

Po lekcji 04 raport trafia do `Send` bez żadnego sprawdzenia:

```csharp
var report = "Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.";

reportSender.Send(report, ReportSender.DeliverySMS, text => text, TimeSpan.FromSeconds(4));
```

**Stan:** pusty albo zbyt długi raport zostałby wysłany. Nie ma żadnej bramki.

![Lambda z lekcji 04](Diagrams/04-lambda.svg)

## 5. Diagram oczekiwanego zachowania

![Predicate](Diagrams/05-predicate.svg)

Walidacja działa przed `Send`. Gdy zwraca `false`, `Send` nie zostaje wywołany, więc w konsoli nie pojawia się `Sending report...`.

## 6. Zastanów się

**Pytanie:** jeśli walidacja zwróci `false`, czy `Send` powinien zgłosić wyjątek, czy po prostu się nie uruchomić? Co jest właściwe dla błędu w danych wejściowych, a co dla błędu w programie?

**Odpowiedź:** niepoprawny raport to błąd danych, a nie błąd programisty. Program zgłasza go komunikatem i nie uruchamia `Send`. Wyjątek byłby na miejscu tylko wtedy, gdyby kod wywołujący nie miał prawa wysłać takiego raportu.

## 7. Zmiany w kodzie

### src/AgentHub/Program.cs

Walidacja to `Predicate<string>` zapisany w `Program.cs`. Nie tworzymy osobnej klasy walidatora:

```csharp
Predicate<string> isValid = text =>
    !string.IsNullOrWhiteSpace(text)
    && text.Length <= 500
    && text.Contains("Rekomendujemy", StringComparison.OrdinalIgnoreCase);

if (isValid(report))
{
    reportSender.Send(report, ReportSender.DeliverySMS, text => text, TimeSpan.FromSeconds(4));
}
else
{
    "Report is invalid. Sending cancelled.".WriteLine(MessageType.Error);
}

"Doing other work...".WriteLine(MessageType.Progress);
```

`ReportSender.cs` pozostaje bez zmian.

## 8. Oczekiwany rezultat

Raport poprawny (czasy orientacyjne):

```
[00.004s] [#01] Sending report...
[04.009s] [#01] Delivering by SMS
[04.009s] [#01] Report sent: Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.
[04.009s] [#01] Doing other work...
```

Raport pusty, zbyt długi albo bez rekomendacji:

```
[00.003s] [#01] Report is invalid. Sending cancelled.
[00.003s] [#01] Doing other work...
```

Nie ma linii `Sending report...`, więc operacja wysyłki nie została rozpoczęta.

## 9. Pułapki

- **`Predicate<T>` a `Func<T, bool>`.** Oba przyjmują `string` i zwracają `bool`, ale to różne typy i nie da się ich przypisać wprost:

  ```csharp
  Func<string, bool> f = text => text.Length > 0;
  Predicate<string> p = f;                  // błąd kompilacji
  Predicate<string> p2 = text => f(text);   // działa
  ```

  `Predicate<T>` istnieje od .NET 2.0 i jest używany m.in. przez `List<T>.Find`. `Func<T, bool>` to ogólniejszy typ o tym samym kształcie. W nowym kodzie wybieraj typ zgodny z API, z którym pracujesz.
- **Kolejność warunków.** Najpierw sprawdzamy, czy tekst nie jest pusty, a dopiero potem jego długość. Odwrotna kolejność mogłaby zakończyć się wyjątkiem dla `null`.
- **Wielkość liter.** Bez `StringComparison.OrdinalIgnoreCase` metoda `Contains` odrzuci „rekomendujemy” pisane małą literą.
- **Gdzie walidować.** Walidację trzymamy w `Program.cs`, bo tam składamy przepływ. `ReportSender` pozostaje odpowiedzialny tylko za wysyłkę.

## 10. Podsumowanie

- `Predicate<T>` to delegat zwracający `bool`.
- Używamy go jako bramki: niepoprawne dane nie uruchamiają operacji z efektami ubocznymi.
- `Predicate<T>` i `Func<T, bool>` mają ten sam kształt, ale to różne typy.

## 11. Dalej

Lekcja 06: limit długości raportu ma zależeć od konfiguracji. Wykorzystamy lambdę, która przechwytuje zmienną lokalną.

[Przejdź do lekcji 06 – Closures](06-Closures.md)
