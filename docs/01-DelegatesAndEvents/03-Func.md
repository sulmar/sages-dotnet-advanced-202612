# Lekcja 03 – Func

**Projekt:** `src/AgentHub`
**Cel:** wprowadzić `Func<string, string>` jako operację przekształcenia raportu i pokazać, że jej wynik staje się wejściem dostarczenia.

## 1. Cel lekcji

Zobaczysz różnicę między `Action` (nic nie zwraca) a `Func` (zwraca wynik). Złożysz dwie operacje w ciąg: najpierw formatowanie, potem dostarczenie.

## 2. Wymaganie biznesowe

Raport powinien być sformatowany przed dostarczeniem: jako zwykły tekst, HTML albo Markdown. Format wybiera wywołujący, a kanał dostarczenia nie powinien o tym wiedzieć.

## 3. Zastanów się

**Pytanie:** w którym miejscu procesu powinno nastąpić formatowanie: przed wysyłką czy wewnątrz kanału?

**Odpowiedź:** przed wysyłką. Formatowanie należy do przygotowania raportu, a kanał dostaje już gotowy tekst. Dzięki temu każdy kanał działa z tym samym formatem, a dodanie nowego formatu nie wymaga zmian w kanałach.

## 4. Stan początkowy

Po lekcji 02 raport trafia do kanału bez żadnej obróbki:

```csharp
public void Send(string report, Action<string> deliveryMethod, TimeSpan duration)
{
    "Sending report...".WriteLine(MessageType.Started);

    Thread.Sleep(duration);

    deliveryMethod(report);

    $"Report sent: {report}".WriteLine(MessageType.Success);
}
```

![Action z lekcji 02](Diagrams/02-action.svg)

**Stan:** każdy format musiałby być obsłużony wewnątrz kanału, czyli w każdej metodzie `DeliverySMS`, `DeliveryTeams` itd.

## 5. Diagram oczekiwanego zachowania

![Func](Diagrams/03-func.svg)

## 6. Zastanów się

**Pytanie:** `Action<string>` nie zwraca wartości. Jak przekazać wynik formatowania do dostarczenia, nie zmieniając typu `deliveryMethod`?

**Odpowiedź:** przez parametr `format` typu `Func<string, string>`. `Send` wywołuje `format(report)` i przekazuje wynik do `deliveryMethod`.

## 7. Zmiany w kodzie

### src/AgentHub/ReportSender.cs

Dodajemy parametr `format` i metody formatujące. Kolejność operacji: formatowanie, opóźnienie, dostarczenie.

```csharp
public void Send(string report, Action<string> deliveryMethod, Func<string, string> format, TimeSpan duration)
{
    "Sending report...".WriteLine(MessageType.Started);

    Thread.Sleep(duration);

    var formattedReport = format(report);

    deliveryMethod(formattedReport);

    $"Report sent: {formattedReport}".WriteLine(MessageType.Success);
}

public static string FormatAsText(string report) => report;

public static string FormatAsHtml(string report) => $"<html><body><h1>Report</h1><p>{report}</p></body></html>";

public static string FormatAsMarkdown(string report) => $"**Report:** {report}";
```

### src/AgentHub/Program.cs

```csharp
reportSender.Send(report, ReportSender.DeliverySMS, ReportSender.FormatAsText, TimeSpan.FromSeconds(4));
```

## 8. Oczekiwany rezultat

Wariant `FormatAsText` daje wynik identyczny jak po lekcji 02. Dla `FormatAsMarkdown` (czasy orientacyjne):

```
[00.004s] [#01] Sending report...
[04.009s] [#01] Delivering by SMS
[04.009s] [#01] Report sent: **Report:** Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.
```

Zwróć uwagę, że komunikat `Report sent` pokazuje już sformatowaną wersję raportu, bo to ją dostał kanał.

## 9. Pułapki

- **Kolejność parametrów.** `Send(report, format, deliveryMethod, duration)` nie skompiluje się, bo typy nie pasują do siebie. Kolejność parametrów jest częścią kontraktu.
- **Func bez wyniku.** Metoda `void FormatX(string report)` nie pasuje do `Func<string, string>`. Kompilator zgłosi błąd.
- **Formatowanie a czas.** Formatowanie jest krótką operacją, więc nie wpływa na czas wysyłki. Gdyby było kosztowne, warto je zmierzyć osobno.
- **Nie buduj tu rozbudowanego formatera.** Metody `FormatAs...` są celowo proste. Ich rola to pokazać przekazywanie funkcji, a nie projektować system szablonów.

## 10. Podsumowanie

- `Action<T>` przyjmuje argument i nic nie zwraca.
- `Func<T, TResult>` przyjmuje argument i zwraca `TResult`.
- Wynik jednej operacji może być wejściem następnej.

## 11. Dalej

Lekcja 04: zamiast nazwanych metod formatowania zapiszemy proste reguły jako wyrażenia lambda.

[Przejdź do lekcji 04 – Wyrażenia lambda](04-LambdaExpressions.md)
