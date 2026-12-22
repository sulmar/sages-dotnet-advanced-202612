# Lekcja 02 – Generowanie raportu

**Projekt:** AgentHub (`src/AgentHub`)
**Cel:** poznanie `Task<T>` i zależności między operacjami asynchronicznymi.

## 1. Wymaganie biznesowe

Raport nie jest już przygotowany wcześniej. Agent AI generuje go na podstawie promptu, a następnie raport trzeba wysłać.

- Generowanie: 3 s.
- Wysyłanie: 4 s.

## 2. Zastanów się

**Pytanie:** czy można rozpocząć wysyłanie, zanim raport zostanie wygenerowany?

**Odpowiedź:** nie. Wysyłka zależy od treści raportu, więc nie może wystartować wcześniej.

## 3. Generowanie synchroniczne

W repozytorium klasa `ReportAgent` (`src/AgentHub/Agents/ReportAgent.cs`) ma metodę `Generate`, która symuluje generowanie przez `Thread.Sleep`:

```csharp
namespace AgentHub.Agents;

public class ReportAgent
{
    public string Generate(string prompt)
    {
        $"Generating report for prompt: {prompt}".WriteLine(MessageType.Started);

        Thread.Sleep(TimeSpan.FromSeconds(3));

        "Report generated.".WriteLine(MessageType.Success);

        return "Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.";
    }
}
```

Scenariusz synchroniczny: generowanie blokuje wątek, a wysyłka jest już asynchroniczna.

```csharp
var report = reportAgent.Generate(prompt);

await reportSender.SendAsync(report, delivery, pipeline, TimeSpan.FromSeconds(4));
```

![Generate report – sync](Diagrams/02a-generate-report.svg)

**Rezultat:** około 7 s. Generowanie blokuje wątek przez 3 s, a wysyłka nie blokuje.

**Pytanie:** `Generate` zwraca gotowy `string`. Jak zmieni się kod, jeśli generowanie będzie trwało dłużej i będzie wykonywane przez zewnętrzną usługę?

**Odpowiedź:** metoda powinna zwracać `Task<string>` i być wywoływana z `await`. Synchroniczne `Thread.Sleep` zablokowałoby wątek na cały czas oczekiwania na usługę.

## 4. Generowanie asynchroniczne

Dodaj metodę `GenerateAsync`, a wersję `Generate` zostaw do porównania:

```csharp
public async Task<string> GenerateAsync(string prompt)
{
    $"Generating report for prompt: {prompt}".WriteLine(MessageType.Started);

    await Task.Delay(TimeSpan.FromSeconds(3));

    "Report generated.".WriteLine(MessageType.Success);

    return "Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.";
}
```

Zmienia się wyłącznie sposób uzyskania raportu:

```csharp
var report = await reportAgent.GenerateAsync(prompt);

await reportSender.SendAsync(report, delivery, pipeline, TimeSpan.FromSeconds(4));
```

![Generate report – async](Diagrams/02b-generate-report.svg)

**Rezultat:** nadal około 7 s, ale oba opóźnienia są nieblokujące.

Zanim uruchomisz, przewidź czas wykonania i uzasadnij swoją odpowiedź.

> **Uwaga o repozytorium:** wersja `ReportAgent.GenerateAsync` w repo ma inną sygnaturę: `GenerateAsync(string prompt, IAgent agent, CancellationToken token = default, IProgress<int>? progress = null)`. Najpierw czeka na analizę agenta, a dopiero potem generuje raport. Ten wariant poznasz w lekcjach 03 i 04.

## 5. Pułapka – `Task` to nie wynik

Co się stanie, jeśli przekażemy do wysyłki samo zadanie zamiast wyniku?

```csharp
var reportTask = reportAgent.GenerateAsync(prompt);

// await reportSender.SendAsync(reportTask, delivery, pipeline, TimeSpan.FromSeconds(4)); // błąd kompilacji

var report = await reportTask;

await reportSender.SendAsync(report, delivery, pipeline, TimeSpan.FromSeconds(4));
```

**Pytanie:**

- Jaki typ ma `reportTask`?
- Jaki typ ma `report`?
- Czy odłożenie `await` pozwoli tutaj skrócić czas całego procesu?

**Odpowiedź:** `reportTask` to `Task<string>`, a `report` to `string`. Odłożenie `await` nic nie zmienia, bo wysyłka potrzebuje wygenerowanego tekstu.

`Task<string>` reprezentuje operację, która zwróci `string`. `await` pozwala uzyskać ten wynik. Wysyłka zależy od wygenerowanego tekstu, więc nie może wystartować wcześniej. Zależność danych wymusza kolejność operacji, niezależnie od tego, czy są asynchroniczne.

## 6. Podsumowanie

| Cecha | `Generate` | `GenerateAsync` |
|---|---|---|
| Typ zwracany | `string` | `Task<string>` |
| Symulacja oczekiwania | `Thread.Sleep` | `Task.Delay` |
| Blokowanie podczas generowania | Tak | Nie |
| Czas całego procesu | ok. 7 s | ok. 7 s |

- `Task` reprezentuje operację bez wyniku, a `Task<T>` operację, która zwróci wynik typu `T`.
- `await` na `Task<T>` zwraca wynik typu `T` po pomyślnym zakończeniu operacji.
- Zależność danych wymusza kolejność operacji niezależnie od asynchroniczności.

## Następna lekcja – raportowanie postępu

**Nowe wymaganie:** użytkownik chce otrzymywać informacje o postępie generowania raportu.

Przejdź do [Lekcji 03 – Raportowanie postępu](03-ReportingProgress.md), w której poznasz `IProgress<T>` i `Progress<T>`.
