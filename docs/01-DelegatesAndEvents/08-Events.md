# Lekcja 08 – Zdarzenia

**Projekt:** `src/AgentHub`
**Cel:** po pomyślnym wysłaniu raportu powiadomić niezależne komponenty. Najpierw zobaczysz ograniczenia publicznego delegatu, potem zastąpisz go zdarzeniem `ReportSent`.

## 1. Cel lekcji

Poznasz różnicę między publicznym polem delegatu a zdarzeniem (`event`) i dowiesz się, dlaczego `event` chroni publikującego przed błędami subskrybentów i przed niewłaściwym użyciem z zewnątrz.

## 2. Wymaganie biznesowe

Po zakończeniu wysyłania raportu niezależne komponenty powinny dostać powiadomienie:

- mechanizm logowania,
- mechanizm statystyk,
- mechanizm powiadamiania użytkownika.

## 3. Zastanów się

**Pytanie:** czy `ReportSender` powinien znać logger, licznik statystyk i mechanizm powiadomień?

**Odpowiedź:** nie. Wysyłka to jedna odpowiedzialność. Logowanie, statystyki i powiadomienia należą do innych klas, a `ReportSender` tylko zgłasza zdarzenie.

## 4. Stan początkowy

Po lekcji 07 raport wysyłany jest przez kilka kanałów, a żaden inny komponent nie wie o wysyłce:

```csharp
reportSender.Send(report, delivery, text => text, TimeSpan.FromSeconds(4));
```

![Multicast z lekcji 07](Diagrams/07-multicast.svg)

## 5. Diagram oczekiwanego zachowania

![Events](Diagrams/08-events.svg)

## 6. Zastanów się

**Pytanie:** jeśli `ReportSender` udostępni publiczny delegat, kto może go wywołać z zewnątrz? Kto może go nadpisać?

Zapisz przewidywanie przed uruchomieniem ćwiczeń z sekcji 7.

**Odpowiedź:** każdy, kto ma dostęp do publicznego delegatu, może go wywołać i nadpisać. Dlatego zdarzenie jest bezpieczniejsze: zewnętrzny kod może tylko dopisywać i usuwać subskrypcje.

## 7. Zmiany w kodzie

### Krok A – publiczny delegat (tylko do pokazu ograniczeń, nie zapisuj w repozytorium)

```csharp
public class ReportSender
{
    public Action<string>? ReportSent; // publiczne pole delegatu

    public void Send(string report, Action<string> deliver)
    {
        // ... wysyłka ...
        ReportSent?.Invoke(report);
    }
}
```

Ćwiczenia w osobnym projekcie:

```csharp
// E1 – nadpisanie subskrybentów z zewnątrz
reportSender.ReportSent = null;
reportSender.Send(report, ReportSender.DeliveryTeams);

// E2 – wywołanie zdarzenia z zewnątrz klasy
reportSender.ReportSent += text => Console.WriteLine("subscriber got: " + text);
reportSender.ReportSent?.Invoke("fake");
```

### Krok B – zdarzenie (wersja do zapisania w repozytorium)

### src/AgentHub/ReportSender.cs

```csharp
public class ReportSender
{
    public event Action<string>? ReportSent;

    public void Send(string report, Action<string> deliveryMethod, Func<string, string> format, TimeSpan duration)
    {
        "Sending report...".WriteLine(MessageType.Started);

        Thread.Sleep(duration);

        var formattedReport = format(report);

        deliveryMethod(formattedReport);

        $"Report sent: {formattedReport}".WriteLine(MessageType.Success);

        ReportSent?.Invoke(formattedReport);
    }

    // DeliverySMS, DeliveryTeams i FormatAs... bez zmian
}
```

W `src/AgentHub/ReportSender.cs` zdarzenie jest zapisane z jawnymi akcesorami `add` i `remove`, które przekazują subskrypcje do prywatnego pola. Zachowanie z zewnątrz jest takie samo jak przy automatycznym `event`.

### src/AgentHub/Program.cs

```csharp
void LogReport(string report) =>
    "Log: report saved to audit log.".WriteLine(MessageType.Info);

var sentCount = 0;

void CountStatistics(string report)
{
    sentCount++;
    $"Statistics: reports sent = {sentCount}".WriteLine(MessageType.Diagnostic);
}

void NotifyUser(string report) =>
    "Notification: user informed that the report was sent.".WriteLine(MessageType.Success);

reportSender.ReportSent += LogReport;
reportSender.ReportSent += CountStatistics;
reportSender.ReportSent += NotifyUser;
```

## 8. Oczekiwany rezultat

**Repozytorium (czasy orientacyjne):**

```
[04.010s] [#01] Report sent: Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.
[04.010s] [#01] Log: report saved to audit log.
[04.012s] [#01] Statistics: reports sent = 1
[04.013s] [#01] Notification: user informed that the report was sent.
```

**E1 (publiczny delegat):** ustawienie `ReportSent = null` przed wysyłką usuwa wszystkich subskrybentów. Nie pojawia się wtedy żadna linia z `Log`, `Statistics` ani `Notification`.

**E2 (publiczny delegat):** wywołanie `Invoke("fake")` z zewnątrz uruchamia subskrybenta, mimo że raport nie został wysłany:

```
subscriber got: fake
```

**Ten sam ruch z `event` zablokowany:** kompilator zgłasza `CS0070`: zdarzenie może występować po lewej stronie `+=` lub `-=` tylko wewnątrz typu, który je deklaruje.

**Wyjątek w dostarczeniu:** jeśli `deliveryMethod` rzuci wyjątek, komunikat `Report sent` i zgłoszenie zdarzenia się nie pojawiają. Wyjątek przerywa `Send` przed `ReportSent?.Invoke`. Zdarzenie oznacza więc pomyślne wysłanie.

**Brak subskrybentów:** wysyłka przebiega normalnie. `?.Invoke` nie rzuca wyjątku, gdy nikt się nie zasubskrybował.

## 9. Pułapki

- **Publiczne pole delegatu.** `ReportSent = null` kasuje wszystkich subskrybentów, a każdy z zewnątrz może wywołać zdarzenie. Dlatego w .NET publikujemy zdarzenia, a nie publiczne delegaty.
- **Wyjątek w subskrybencie.** Jeśli subskrybent rzuci wyjątek, pozostali się nie wykonają (jak w lekcji 07). Ten problem wróci w lekcji 10.
- **Zgłoszenie po błędzie.** Gdy dostarczenie się nie powiedzie, zdarzenie nie jest zgłaszane. To celowe.
- **Nazwa zdarzenia.** Zdarzenia nazywamy czasownikiem w czasie przeszłym (`ReportSent`). Częsta konwencja to metoda `OnReportSent`, która zgłasza zdarzenie. Tutaj zgłaszamy je bezpośrednio, co wystarcza na tę lekcję.

## 10. Podsumowanie

- `event` ogranicza dostęp do `+=` i `-=` z zewnątrz klasy.
- `ReportSent?.Invoke` zgłasza zdarzenie tylko wtedy, gdy są subskrybenci.
- Zdarzenie oznacza pomyślne zakończenie wysyłki.
- Publikujący nie zna subskrybentów, a subskrybenci reagują niezależnie.

## 11. Dalej

Lekcja 09: subskrybenci potrzebują szczegółów wysłanego raportu. Wprowadzimy `EventHandler<ReportSentEventArgs>` i standardowy parametr `sender`.

[Przejdź do lekcji 09 – EventHandler](09-EventHandler.md)
