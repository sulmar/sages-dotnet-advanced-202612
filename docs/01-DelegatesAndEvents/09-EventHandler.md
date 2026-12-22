# Lekcja 09 – EventHandler i argumenty zdarzeń

**Projekt:** `src/AgentHub`
**Cel:** przekazać subskrybentom szczegóły wysłanego raportu. Wprowadzić `ReportSentEventArgs` i standardowy kontrakt `EventHandler<ReportSentEventArgs>`.

## 1. Cel lekcji

Poznasz standardowy wzorzec zdarzeń w .NET: nadawca jako pierwszy parametr i dane zdarzenia w obiekcie dziedziczącym po `EventArgs`.

## 2. Wymaganie biznesowe

Subskrybenci potrzebują więcej informacji o wysłanym raporcie:

- treść raportu,
- czas zakończenia operacji,
- czas trwania wysyłki.

## 3. Zastanów się

**Pytanie:** skąd subskrybent ma wiedzieć, jaka treść została wysłana i ile to trwało?

**Odpowiedź:** z argumentów zdarzenia. `ReportSentEventArgs` niesie treść raportu i czas trwania, więc subskrybent nie musi odpytywać `ReportSender`.

## 4. Stan początkowy

Po lekcji 08 zdarzenie niesie tylko `string`:

```csharp
public event Action<string>? ReportSent;

// w Send, po dostarczeniu:
ReportSent?.Invoke(formattedReport);
```

![Events z lekcji 08](Diagrams/08-events.svg)

**Stan:** subskrybent dostaje treść, ale nie zna czasu ani długości operacji. Typ `Action<string>` nie pozwala dodać nowych danych bez zmiany kontraktu.

## 5. Diagram oczekiwanego zachowania

![EventHandler](Diagrams/09-eventhandler.svg)

## 6. Zastanów się

**Pytanie:** jeśli za miesiąc subskrybent będzie potrzebował nazwy kanału, czy trzeba będzie zmieniać typ zdarzenia? Czy trzeba będzie zmieniać każdego subskrybenta?

**Odpowiedź:** wystarczy dodać właściwość do `ReportSentEventArgs`. Subskrybenci, którzy jej nie używają, nie wymagają zmian.

## 7. Zmiany w kodzie

### src/AgentHub/ReportSender.cs

Dane zdarzenia trafiają do klasy `ReportSentEventArgs`, a zdarzenie ma typ `EventHandler<ReportSentEventArgs>`:

```csharp
using System.Diagnostics;

namespace AgentHub;

public class ReportSentEventArgs : EventArgs
{
    public string Report { get; }
    public DateTime CompletedAt { get; } = DateTime.Now;
    public TimeSpan Duration { get; }

    public ReportSentEventArgs(string report, DateTime completedAt, TimeSpan duration)
    {
        Report = report;
        CompletedAt = completedAt;
        Duration = duration;
    }
}

public class ReportSender
{
    public event EventHandler<ReportSentEventArgs>? ReportSent;

    public void Send(string report, Action<string> deliveryMethod, Func<string, string> format, TimeSpan duration)
    {
        var stopwatch = Stopwatch.StartNew();

        "Sending report...".WriteLine(MessageType.Started);

        Thread.Sleep(duration);

        var formattedReport = format(report);

        deliveryMethod(formattedReport);

        $"Report sent: {formattedReport}".WriteLine(MessageType.Success);

        stopwatch.Stop();

        ReportSent?.Invoke(this, new ReportSentEventArgs(formattedReport, DateTime.Now, stopwatch.Elapsed));
    }
}
```

### src/AgentHub/Program.cs

Subskrybenci mają teraz sygnaturę `EventHandler<ReportSentEventArgs>`, czyli `void (object? sender, ReportSentEventArgs e)`:

```csharp
void LogReport(object? sender, ReportSentEventArgs e) =>
    $"Log: report saved at {e.CompletedAt:HH:mm:ss}, duration {e.Duration.TotalSeconds:0.00}s.".WriteLine(MessageType.Info);

void CountStatistics(object? sender, ReportSentEventArgs e)
{
    sentCount++;
    $"Statistics: reports sent = {sentCount}, last length = {e.Report.Length} characters.".WriteLine(MessageType.Diagnostic);
}

void NotifyUser(object? sender, ReportSentEventArgs e) =>
    "Notification: user informed that the report was sent.".WriteLine(MessageType.Success);
```

Subskrypcje (`+=`) pozostają takie jak w lekcji 08.

## 8. Oczekiwany rezultat

Czasy i godziny są orientacyjne i zależą od zegara:

```
[04.010s] [#01] Report sent: Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.
[04.051s] [#01] Log: report saved at 19:30:23, duration 4,01s.
[04.051s] [#01] Statistics: reports sent = 1, last length = 73 characters.
[04.051s] [#01] Notification: user informed that the report was sent.
```

Format `0.00` używa ustawień regionalnych, dlatego na polskim systemie zobaczysz przecinek w `4,01s`.

**Ćwiczenia (osobny projekt, nie zapisuj w repozytorium):**

```csharp
// E1 – błędna sygnatura handlera
void BadHandler(string report) => Console.WriteLine("bad");
reportSender.ReportSent += BadHandler;
```

Kompilator zgłasza `CS0123`: żadne przeciążenie `BadHandler` nie pasuje do `EventHandler<ReportSentEventArgs>`.

```csharp
// E2 – w handlerze wypisz typ nadawcy
void ShowSender(object? sender, ReportSentEventArgs e) =>
    Console.WriteLine("sender = " + sender?.GetType().Name);
```

Po zasubskrybowaniu `ShowSender` wynik to `sender = ReportSender`.

## 9. Pułapki

- **`sender` to `object?`.** Subskrybent nie zna typu bez rzutowania. Rzutowanie `sender as ReportSender` wymaga sprawdzenia `null`. Dlatego zwykle używamy `sender` tylko do identyfikacji, a dane czytamy z `e`.
- **Zmiana kontraktu.** Dodanie właściwości do `ReportSentEventArgs` nie łamie subskrybentów. Zmiana sygnatury zdarzenia (np. z `Action<string>` na `EventHandler<...>`) łamie każdego z nich, dlatego kontrakt ustalamy na początku.
- **Zakres czasu.** `Stopwatch` startuje na początku `Send`, więc `Duration` obejmuje formatowanie, opóźnienie i dostarczenie. Jeśli chcesz mierzyć tylko dostarczenie, uruchom stoper tuż przed `deliveryMethod`.
- **`DateTime.Now` a `DateTime.UtcNow`.** Dla logów na jednej maszynie `Now` jest czytelne. W systemach rozproszonych używa się `UtcNow`. Tu wystarczy `Now`.

## 10. Podsumowanie

- Standardowy kontrakt zdarzenia w .NET: `void (object? sender, TEventArgs e)`.
- Dane zdarzenia dziedziczą po `EventArgs`.
- Nowe dane dodajemy do `EventArgs`, a nie do sygnatury zdarzenia.
- `sender` identyfikuje publikującego, a `e` niesie dane.

## 11. Dalej

Lekcja 10: użytkownik może włączać i wyłączać dodatkowe powiadomienia. Pokażemy pułapki subskrypcji: wielokrotne dodanie tej samej metody, odsubskrybowanie lambdy, trzymanie referencji i wyjątek subskrybenta.

[Przejdź do lekcji 10 – Cykl życia subskrypcji](10-EventSubscriptions.md)
