# Lekcja 04 – Wyrażenia lambda

**Projekt:** `src/AgentHub`
**Cel:** zapisać prostą regułę formatowania w miejscu wywołania, bez osobnej nazwanej metody, i odróżnić wyrażenie lambda od instrukcji lambda oraz od method group.

## 1. Cel lekcji

Zobaczysz, że prostą regułę można zapisać bezpośrednio jako argument. Poznasz dwie postaci lambdy: wyrażeniową i z blokiem instrukcji.

## 2. Wymaganie biznesowe

Proste reguły formatowania i dostarczania mają być zapisywane w miejscu użycia. Nie każda jednolinijkowa reguła potrzebuje nazwy w klasie `ReportSender`.

## 3. Zastanów się

**Pytanie:** czy każda reguła formatowania musi mieć nazwaną metodę w `ReportSender`?

**Odpowiedź:** nie. Regułę używaną w jednym miejscu można zapisać jako lambdę bezpośrednio w wywołaniu. Nazwana metoda ma sens, gdy ta sama reguła jest potrzebna w wielu miejscach albo gdy jej nazwa dokumentuje zachowanie.

## 4. Stan początkowy

Po lekcji 03 formatowanie jest wybierane przez nazwaną metodę:

```csharp
public static string FormatAsText(string report) => report;

public static string FormatAsHtml(string report) => $"<html><body><h1>Report</h1><p>{report}</p></body></html>";

public static string FormatAsMarkdown(string report) => $"**Report:** {report}";
```

```csharp
reportSender.Send(report, ReportSender.DeliverySMS, ReportSender.FormatAsText, TimeSpan.FromSeconds(4));
```

**Stan:** nawet jednolinijkowa reguła wymaga osobnej metody, która jest widoczna w całej klasie.

![Func z lekcji 03](Diagrams/03-func.svg)

## 5. Diagram oczekiwanego zachowania

![Lambda](Diagrams/04-lambda.svg)

## 6. Zmiany w kodzie

### src/AgentHub/Program.cs

Zamiast nazwanej metody przekazujemy lambdę bezpośrednio w wywołaniu:

```csharp
reportSender.Send(report, ReportSender.DeliverySMS, text => $"<html><body><h1>Report</h1><p>{text}</p></body></html>", TimeSpan.FromSeconds(4));
```

**Wyrażenie lambda:** `text => ...`. Po `=>` stoi jedno wyrażenie, a jego wartość jest wynikiem.

Gdy reguła ma więcej instrukcji, używamy bloku z jawnym `return`. Przykład: skrócenie raportu do 30 znaków.

```csharp
reportSender.Send(report, ReportSender.DeliverySMS, text =>
{
    if (text.Length <= 30) return text;
    return text[..30] + "...";
}, TimeSpan.FromSeconds(4));
```

## 7. Oczekiwany rezultat

Wariant z `text => text` daje wynik identyczny jak po lekcji 03. Wariant HTML (czasy orientacyjne):

```
[04.009s] [#01] Delivering by SMS
[04.009s] [#01] Report sent: <html><body><h1>Report</h1><p>Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.</p></body></html>
```

Wariant skrócony z blokiem instrukcji:

```
[04.009s] [#01] Report sent: Rekomendujemy pilotażowe wdroż...
```

## 8. Pułapki

- **Blok bez `return`.** `text => { text; }` nie skompiluje się dla `Func<string, string>`. Blok musi zwrócić wartość.
- **`var` i lambda.** `var f = text => text;` nie kompiluje się, bo lambda potrzebuje typu docelowego, a `var` go nie dostarcza. Zapisz typ jawnie: `Func<string, string> f = text => text;`.
- **Przechwycenie zmiennej.** Lambda może odwołać się do zmiennej z zewnętrznego zasięgu. Tym zajmiemy się w lekcji 06. Tutaj nie używamy zmiennych zewnętrznych.
- **Ta sama reguła w wielu miejscach.** Wtedy nazwana metoda jest czytelniejsza. Lambda sprawdza się przy jednorazowym użyciu.

## 9. Podsumowanie

- Wyrażenie lambda: `parametr => wyrażenie`.
- Instrukcja lambda: `parametr => { instrukcje; return wynik; }`.
- Typy parametrów wynikają z typu docelowego delegatu.
- Lambda definiuje zachowanie w miejscu użycia, method group wskazuje istniejącą metodę.

## 10. Dalej

Lekcja 05: nie wolno wysyłać raportów, które nie spełniają reguł biznesowych. Wprowadzimy `Predicate<string>` jako regułę walidacji.

[Przejdź do lekcji 05 – Predicate](05-Predicate.md)
