# Lekcja 03 – Raportowanie postępu

**Projekt:** AgentHub (`src/AgentHub`)
**Cel:** `IProgress<T>`, `Progress<T>` i raportowanie postępu bez blokowania operacji.

## 1. Wymaganie biznesowe

Użytkownik chce otrzymywać informacje o postępie generowania raportu.

- Generowanie trwa 5 s (wersja dydaktyczna).
- Postęp co sekundę: 20%, 40%, 60%, 80%, 100%.
- Procentowy postęp jest symulacją, a nie rzeczywistą informacją z modelu AI.

## 2. Zastanów się

**Pytanie:** kto powinien wypisywać postęp w konsoli: agent generujący raport czy kod wywołujący tę operację?

**Odpowiedź:** kod wywołujący. Agent tylko zgłasza postęp przez `IProgress<int>`, a decyzja o wyświetleniu należy do tego, kto go używa.

## 3. Stan początkowy

Punkt wyjścia to `GenerateAsync` z lekcji 02. Generowanie trwa 3 s i nie raportuje postępu.

![Without progress](Diagrams/03a-without-progress.svg)

Uruchom aplikację. Informacja o postępie pojawia się dopiero po zakończeniu operacji.

## 4. Rozszerzenie `GenerateAsync` o `IProgress<int>`

Metoda dostaje opcjonalny parametr `IProgress<int>?`. Agent tylko wywołuje `Report`, nie wypisuje niczego w konsoli:

```csharp
public async Task<string> GenerateAsync(string prompt, IProgress<int>? progress = null)
{
    $"Generating report for prompt: {prompt}".WriteLine(MessageType.Started);

    for (var percent = 20; percent <= 100; percent += 20)
    {
        await Task.Delay(TimeSpan.FromSeconds(1));

        progress?.Report(percent);
    }

    "Report generated.".WriteLine(MessageType.Success);

    return "Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.";
}
```

Operator `?.` sprawia, że wywołanie `Report` jest pominięte, gdy `progress` nie zostało podane.

> **Uwaga o repozytorium:** `ReportAgent.GenerateAsync` w `src/AgentHub/Agents/ReportAgent.cs` ma taki sam mechanizm: parametr `IProgress<int>? progress`, pętlę z `progress?.Report(percent)` i sprawdzanie `token.ThrowIfCancellationRequested()`. Różni się liczbą kroków i czasem: pętla idzie po `0..100` co 20, a każdy krok trwa 3 s, więc całość trwa około 18 s.

> **Pytanie:** w `src/AgentHub/Program.cs` tworzony jest obiekt `Progress<int>`, ale nie jest on przekazywany dalej. `ReportHandler` wywołuje `IAgent.GenerateAsync` bez postępu. Gdzie w łańcuchu handlerów należałoby przekazać `progress`, żeby komunikaty pojawiły się w konsoli?
>
> **Odpowiedź:** najpierw trzeba rozszerzyć `IAgent.GenerateAsync` o parametr `IProgress<int>?`, a potem przekazać `progress` z `Program.cs` przez `ReportHandler` do wywołania agenta.

## 5. Delegat w `Program.cs`

Obiekt `Progress<int>` otrzymuje delegat, który wypisuje postęp:

```csharp
var progress = new Progress<int>(percent =>
{
    $"Progress: {percent}%".WriteLine(MessageType.Progress);
});

var report = await reportAgent.GenerateAsync(prompt, progress);

await reportSender.SendAsync(report, delivery, pipeline, TimeSpan.FromSeconds(4));
```

![With progress](Diagrams/03b-with-progress.svg)

**Rezultat:** około 9 s (5 s generowania + 4 s wysyłki). Postęp pojawia się co sekundę, a operacja nie jest zablokowana.

Zanim uruchomisz, zastanów się, dlaczego komunikat `Progress: 100%` może pojawić się po `Report generated.`.

## 6. Omówienie

- `IProgress<T>` to kontrakt: operacja zgłasza wartość postępu, nie wiedząc, kto ją odbiera.
- `Progress<T>` to implementacja, która wywołuje podany callback (`Action<T>`, czyli delegat z pierwszego modułu).
- `Progress<T>` wywołuje callback w kontekście, w którym został utworzony. W konsoli nie ma kontekstu synchronizacji, więc callback wykonuje się na puli wątków.
- Nie ma gwarancji kolejności callbacków względem zakończenia zadania. Stąd `Progress: 100%` może pojawić się po `Report generated.`.
- Raportowanie postępu nie blokuje operacji, w przeciwieństwie do wypisywania komunikatów z wnętrza agenta, które mieszałoby odpowiedzialności.

## Następna lekcja – niezależne analizy

**Nowe wymaganie:** raport musi uwzględniać wyniki kilku niezależnych analiz.

Przejdź do [Lekcji 04 – Niezależne analizy agentów](04-IndependentAnalyses.md), w której poznasz `Task.WhenAll`.
