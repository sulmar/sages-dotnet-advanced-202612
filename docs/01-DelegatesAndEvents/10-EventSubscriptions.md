# Lekcja 10 – Cykl życia subskrypcji

**Projekt:** `src/AgentHub`
**Cel:** pozwolić użytkownikowi włączać i wyłączać dodatkowe powiadomienia oraz poznać pułapki subskrypcji: wielokrotne dodanie, odsubskrybowanie lambdy, referencje, długowiecznego wydawcę i wyjątek subskrybenta.

## 1. Cel lekcji

Zobaczysz, że subskrypcja żyje tak długo, jak wydawca trzyma jej referencję. Dowiesz się też, że `-=` działa tylko na tej samej referencji delegatu.

## 2. Wymaganie biznesowe

Użytkownik może włączać i wyłączać dodatkowe powiadomienia o wysłanych raportach. Log i statystyki działają nadal.

## 3. Zastanów się

**Pytanie:** co się stanie z powiadomieniem, które użytkownik wyłączył, przy następnym raporcie?

**Odpowiedź:** nic. Odsubskrybowany delegat nie jest już na liście wywołań, więc nie zostanie wywołany, dopóki użytkownik go ponownie nie doda.

## 4. Stan początkowy

Po lekcji 09 subskrypcje są dodane na stałe, bez możliwości ich wyłączenia:

```csharp
reportSender.ReportSent += LogReport;
reportSender.ReportSent += CountStatistics;
reportSender.ReportSent += NotifyUser;
```

Raport jest wysyłany raz.

![EventHandler z lekcji 09](Diagrams/09-eventhandler.svg)

**Stan:** nie ma sposobu, żeby wyłączyć powiadomienie bez zmiany kodu.

## 5. Diagram oczekiwanego zachowania

![Subskrypcje](Diagrams/10-subscriptions.svg)

## 6. Zastanów się

**Pytanie:** dodajesz tę samą metodę `NotifyUser` dwa razy. Ile razy zostanie wywołana? Ile `-=` trzeba wykonać, żeby ją całkowicie usunąć?

Zapisz przewidywanie przed uruchomieniem ćwiczeń z sekcji 7.

**Odpowiedź:** dwa razy. Na liście są dwa wpisy, a każde `-=` usuwa jeden. Potrzebne są więc dwa `-=`.

## 7. Zmiany w kodzie

### src/AgentHub/Program.cs

Referencję do delegatu zapisujemy w zmiennej, żeby można ją później odsubskrybować. Lokalna funkcja `SendReport` wykonuje walidację i wysyłkę:

```csharp
EventHandler<ReportSentEventArgs> notifyUser = NotifyUser;

reportSender.ReportSent += LogReport;
reportSender.ReportSent += CountStatistics;
reportSender.ReportSent += notifyUser;

void SendReport()
{
    if (isValid(report))
    {
        reportSender.Send(report, delivery, text => text, TimeSpan.FromSeconds(4));
    }
}

SendReport();

// Użytkownik wyłącza powiadomienia. Log i statystyki zostają.
reportSender.ReportSent -= notifyUser;
"Notifications disabled by user.".WriteLine(MessageType.Info);

SendReport();
```

### Ćwiczenia (osobny projekt, nie zapisuj w repozytorium)

**Ćwiczenie 1 – ta sama metoda dwa razy**

```csharp
void H(object? s, ReportSentEventArgs e) => Console.WriteLine("H called");
rs.ReportSent += H;
rs.ReportSent += H;
// wysyłka: H called dwa razy
rs.ReportSent -= H;
// wysyłka: H called raz
```

**Ćwiczenie 2 – `-=` z nową lambdą**

```csharp
rs.ReportSent += (s, e) => Console.WriteLine("lambda called");
rs.ReportSent -= (s, e) => Console.WriteLine("lambda called"); // to inny obiekt, nic nie usuwa
// wysyłka: lambda called
```

**Ćwiczenie 3 – wydawca trzyma subskrybenta**

Subskrybenta utwórz w osobnej metodzie, żeby nie trzymała go lokalna zmienna w tej samej metodzie co `GC.Collect()`:

```csharp
class Sub
{
    public void Handle(object? s, ReportSentEventArgs e) => Console.WriteLine("sub handled");
}

static WeakReference Subscribe(ReportSender rs)
{
    var sub = new Sub();
    rs.ReportSent += sub.Handle;
    return new WeakReference(sub);
}

// Po Subscribe wywołaj GC.Collect() i GC.WaitForPendingFinalizers(),
// a potem sprawdź weak.IsAlive – subskrybent nadal żyje, bo wydawca go trzyma.
// Po odsubskrybowaniu (rs.ReportSent -= sub.Handle) i kolejnym GC.Collect() obiekt może zostać zebrany.
```

**Ćwiczenie 4 – wyjątek subskrybenta**

```csharp
rs.ReportSent += (s, e) => Console.WriteLine("first ok");
rs.ReportSent += (s, e) => throw new InvalidOperationException("subscriber failed");
rs.ReportSent += (s, e) => Console.WriteLine("third");

try { rs.Send(report, ReportSender.DeliveryTeams, text => text, TimeSpan.FromSeconds(1)); }
catch (Exception ex) { Console.WriteLine("Send caught: " + ex.Message); }
```

## 8. Oczekiwany rezultat

**Repozytorium (dwie wysyłki, czasy orientacyjne):**

```
[04.009s] [#01] Report sent: Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.
[04.055s] [#01] Log: report saved at 19:33:36, duration 4,01s.
[04.055s] [#01] Statistics: reports sent = 1, last length = 73 characters.
[04.055s] [#01] Notification: user informed that the report was sent.
[04.056s] [#01] Notifications disabled by user.
[08.061s] [#01] Report sent: Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.
[08.061s] [#01] Log: report saved at 19:33:40, duration 4,01s.
[08.061s] [#01] Statistics: reports sent = 2, last length = 73 characters.
```

Po wyłączeniu drugi raport nie pokazuje linii `Notification`, a log i statystyki działają dalej.

**Ćwiczenie 1:**

```
H called   <- wysyłka 1
H called   <- wysyłka 1
H called   <- wysyłka 2, po jednym -=
```

Po pierwszej wysyłce `H` jest wywołana dwa razy, bo ma dwie subskrypcje. Po jednym `-=` druga wysyłka wywołuje ją raz.

**Ćwiczenie 2:** `lambda called` pojawia się przy każdej wysyłce. Nowa lambda nie jest równa dodanej, więc `-=` nic nie usuwa.

**Ćwiczenie 3:** `weak.IsAlive` jest `true`, dopóki subskrypcja istnieje. Po `-=` i kolejnym `GC.Collect()` subskrybent zostaje zebrany, a `sub handled` przestaje się pojawiać. Dokładny wynik zależy od środowiska uruchomieniowego i trybu kompilacji, więc traktuj to jako obserwację, nie gwarancję czasową.

**Ćwiczenie 4:**

```
first ok
Send caught: subscriber failed
```

Trzeci subskrybent się nie wykonuje. Wyjątek wychodzi z `Send` do wywołującego. Zdarzenie nie chroni przed błędem subskrybenta.

## 9. Pułapki

- **Wielokrotne `+=`.** Ta sama metoda dodana dwa razy jest wywoływana dwa razy. Usuwasz ją tyle razy, ile dodano.
- **Lambda, której nie da się odsubskrybować.** Każda lambda to nowy obiekt. `-= (s, e) => ...` nie znajdzie tej dodanej. Zapisz referencję w zmiennej albo użyj nazwanej metody.
- **Wyciek przez długowiecznego wydawcę.** Subskrybent żyje, dopóki wydawca trzyma subskrypcję, nawet gdy nikt już z niego nie korzysta. Subskrybent powinien się odpiąć, gdy kończy pracę.
- **Wyjątek subskrybenta przerywa resztę.** Jak w lekcji 07 pozostali subskrybenci się nie wykonają, a wyjątek trafia do wywołującego `Send`. Zdarzenie nie zbiera wyjątków. Możliwe rozwiązania to `try/catch` w samym subskrybencie albo w miejscu zgłaszania zdarzenia.

## 10. Podsumowanie

- Subskrypcja to referencja: dodana przez `+=` żyje, dopóki nie zostanie usunięta przez `-=`.
- `-=` działa tylko na równej referencji. Lambdę trzymaną w zmiennej da się odsubskrybować.
- Wydawca utrzymuje subskrybenta przy życiu.
- Wyjątek subskrybenta przerywa zgłaszanie zdarzenia.

## 11. Dalej

To koniec modułu o delegatach i zdarzeniach. Stan z lekcji 10 jest punktem wyjścia do modułu 02 (programowanie asynchroniczne): wysyłka trwa cztery sekundy, a aplikacja ma w tym czasie wykonywać inne operacje. Async/await i `Task` poznasz w następnym module.

[Wróć do opisu modułu](README.md)
