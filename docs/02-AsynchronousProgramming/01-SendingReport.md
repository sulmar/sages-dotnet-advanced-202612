# Lekcja 01 – Asynchroniczne wysyłanie raportu

**Projekt:** AgentHub (`src/AgentHub`)
**Cel:** rozróżnienie synchroniczności, asynchroniczności i współbieżności na przykładzie wysyłania raportu.

## 1. Wymaganie biznesowe

Podczas wysyłania raportu aplikacja powinna móc wykonywać inne operacje.

- Wysyłanie raportu: 4 s.
- Dodatkowa operacja: 3 s.

## 2. Zastanów się

**Pytanie:** czy obie operacje muszą na siebie czekać? Jeśli nie, ile sekund powinna trwać cała praca?

**Odpowiedź:** nie muszą. Operacje są niezależne, więc cała praca może trwać około 4 s, czyli tyle, ile dłuższa z nich.

## 3. Stan początkowy – wysyłanie synchroniczne

Metoda `ReportSender.Send` blokuje wątek na czas wysyłki (`Thread.Sleep`):

```csharp
public void Send(string report, Action<string> deliveryMethod, Func<string, string> format, TimeSpan duration)
{
    "Sending report...".WriteLine(MessageType.Started);

    Thread.Sleep(duration);

    // ... formatowanie, dostarczenie i zdarzenie ReportSent
}
```

Scenariusz synchroniczny: najpierw wysyłka, dopiero potem dodatkowa praca.

```csharp
reportSender.Send(report, delivery, pipeline, TimeSpan.FromSeconds(4));

"Doing other work...".WriteLine(MessageType.Progress);

Thread.Sleep(TimeSpan.FromSeconds(3));
```

![Synchronous](Diagrams/01a-synchronous.svg)

**Rezultat:** około 7 s. Dodatkowa praca czeka, aż wysyłka się zakończy.

Uruchom aplikację i zwróć uwagę na czas oraz identyfikator wątku `[#NN]` w prefiksie każdego komunikatu.

## 4. Oczekiwane zachowanie

![Concurrent](Diagrams/01c-concurrent.svg)

**Oczekiwany rezultat:** około 4 s. Dodatkowe 3 s mieszczą się w czasie wysyłki, która trwa 4 s.

**Pytanie:** jak napisać kod, w którym wysyłka rozpocznie się, a dodatkowa praca wykona się równolegle do niej?

**Odpowiedź:** rozpocząć wysyłkę bez `await`, zapisać zadanie w zmiennej i dopiero później na nie czekać. Dokładnie tak zrobimy w sekcji 6.

## 5. Asynchroniczna wysyłka – `async` i `await`

W repozytorium `ReportSender` ma już metodę `SendAsync`. Różni się od `Send` tym, że opóźnienie jest oczekiwane bez blokowania wątku:

```csharp
public async Task SendAsync(string report, Action<string> deliveryMethod, Func<string, string> format, TimeSpan duration)
{
    "Sending report...".WriteLine(MessageType.Started);

    await Task.Delay(duration);

    // ... formatowanie, dostarczenie i zdarzenie ReportSent
}
```

Program nadal wykonuje operacje po kolei, ale wysyłka jest już asynchroniczna:

```csharp
await reportSender.SendAsync(report, delivery, pipeline, TimeSpan.FromSeconds(4));

"Doing other work...".WriteLine(MessageType.Progress);

await Task.Delay(TimeSpan.FromSeconds(3));
```

![Asynchronous](Diagrams/01b-asynchronous.svg)

**Rezultat:** nadal około 7 s. Kod jest asynchroniczny, ale operacje wciąż wykonują się jedna po drugiej.

Zanim uruchomisz, zastanów się, jaki czas przewidujesz i dlaczego.

Najważniejsze pojęcia:

- `Task` – reprezentacja operacji, która zakończy się w przyszłości.
- `async` – oznacza metodę, w której można użyć `await`.
- `await` – asynchroniczne oczekiwanie. Wątek nie jest blokowany, a metoda zostaje wstrzymana i wznowiona po zakończeniu operacji.
- `Thread.Sleep` blokuje wątek. `Task.Delay` zwraca `Task`, który kończy się po upływie czasu.
- Po `await` kontynuacja może wykonać się na innym wątku. Nie jest to gwarantowane, więc sprawdzaj to w prefiksie `[#NN]`.

Asynchroniczność nie oznacza współbieżności ani nowego wątku. `Task.Delay` nie tworzy wątku, który czeka.

## 6. Współbieżność – rozpoczęcie przed oczekiwaniem

Rozdziel rozpoczęcie operacji od oczekiwania na jej zakończenie:

```csharp
Task sendingTask = reportSender.SendAsync(report, delivery, pipeline, TimeSpan.FromSeconds(4));

"Doing other work...".WriteLine(MessageType.Progress);

await Task.Delay(TimeSpan.FromSeconds(3));

await sendingTask;
```

![Concurrent](Diagrams/01c-concurrent.svg)

**Rezultat:** około 4 s.

**Pytanie:** `SendAsync` zwraca `Task` od razu po wywołaniu, a komunikat `Sending report...` pojawia się przed `Doing other work...`. Dlaczego tak się dzieje?

**Odpowiedź:** metoda `async` wykonuje swój kod synchronicznie aż do pierwszego `await`, którego zadanie jeszcze się nie zakończyło.

## 7. Pułapka – pominięty `await`

Co się stanie, jeśli zapomnimy o oczekiwaniu na zadanie wysyłki?

```csharp
Task sendingTask = reportSender.SendAsync(report, delivery, pipeline, TimeSpan.FromSeconds(4));

"Doing other work...".WriteLine(MessageType.Progress);

await Task.Delay(TimeSpan.FromSeconds(3));

// await sendingTask;
```

**Pytanie:**

- Czy raport zostanie wysłany?
- Czy aplikacja poczeka na zakończenie zadania?
- Czy samo przechowywanie referencji do `Task` wystarczy?

**Odpowiedź:** nie zawsze. Jeśli `Main` skończy się przed wysyłką, proces przestaje działać i raport może nie dotrzeć. Aplikacja nie czeka na zadanie, bo nie ma `await`. Sama referencja do `Task` nie wystarcza, bo nie oczekuje na wynik.

Uruchom aplikację. Program może zakończyć się po 3 s, zanim wysyłka (4 s) dobiegnie końca. Wtedy komunikat `Report sent` się nie pojawi. Zadanie nie zostało przerwane, ale metoda `Main` już się skończyła, więc proces zakończył pracę.

## 8. Uwaga o bieżącym kodzie w repozytorium

W `src/AgentHub/Program.cs` wysyłka wykonuje się tylko wtedy, gdy `isValid(report)` zwróci `true`. Tekst z analiz w obecnej wersji repo nie zawiera frazy „Rekomendujemy”, więc zobaczysz komunikat `Report is invalid. Sending cancelled.` i wysyłka nie zostanie uruchomiona. Problem ten omawiamy w lekcji 04.

Ćwiczenia z tej lekcji opieraj na uproszczonym scenariuszu z powyższych fragmentów.

## 9. Podsumowanie

| Cecha | Synchronous | Asynchronous (`await`) | Concurrent |
|---|---|---|---|
| Czas wykonania | ok. 7 s | ok. 7 s | ok. 4 s |
| Blokowanie wątku podczas opóźnień | Tak | Nie | Nie |
| Operacje wykonywane po kolei | Tak | Tak | Nie |
| Nakładanie się operacji | Nie | Nie | Tak |

- Asynchroniczność nie oznacza współbieżności.
- Asynchroniczność nie wymaga tworzenia nowego wątku.
- `await` nie blokuje wątku podczas oczekiwania na nieukończoną operację.
- Zadanie można rozpocząć wcześniej, a oczekiwać na jego zakończenie później.
- Zapomniany `await` może skończyć się przedwczesnym zakończeniem programu.

## Następna lekcja – generowanie raportu

**Nowe wymaganie:** raport musi zostać wygenerowany przez agenta AI na podstawie promptu.

Przejdź do [Lekcji 02 – Generowanie raportu](02-GeneratingReport.md), w której poznasz `Task<string>`.
