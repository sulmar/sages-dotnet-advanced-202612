# Lekcja 04 – Niezależne analizy agentów

**Projekt:** AgentHub (`src/AgentHub`)
**Cel:** `Task.WhenAll`, uruchamianie wielu operacji i agregacja wyników.

## 1. Wymaganie biznesowe

Raport musi uwzględniać wyniki kilku niezależnych analiz:

- FinancialAgent – analiza kosztów: 4 s.
- TechnicalAgent – analiza techniczna: 3 s.
- RiskAgent – analiza ryzyka: 2 s.
- Generowanie raportu z analiz: 5 s.
- Wysyłka: 4 s.

## 2. Zastanów się

**Pytanie:** które analizy zależą od siebie? Które mogą wystartować jednocześnie?

**Odpowiedź:** żadna analiza nie zależy od pozostałych, więc Financial, Technical i Risk mogą wystartować jednocześnie. Raport zależy od wszystkich trzech, więc jego generowanie musi poczekać na ich wyniki.

## 3. Stan początkowy

Raport jest generowany bez analiz, tak jak w lekcji 03. Analizy nie wpływają jeszcze na wynik.

## 4. Analizy po kolei

Każdy agent zwraca wynik po opóźnieniu. Jeśli czekamy na każdego z osobna, operacje wykonują się jedna po drugiej:

```csharp
var financial = await financialAgent.AnalyzeAsync(prompt);
var technical = await technicalAgent.AnalyzeAsync(prompt);
var risk = await riskAgent.AnalyzeAsync(prompt);

var analyses = new[] { financial, technical, risk };

var report = await reportAgent.GenerateAsync(prompt, analyses, progress);

await reportSender.SendAsync(report, delivery, pipeline, TimeSpan.FromSeconds(4));
```

![Sequential agents](Diagrams/04a-sequential-agents.svg)

**Rezultat:** około 18 s (4 s + 3 s + 2 s + 5 s + 4 s).

**Pytanie:** jak skrócić ten czas bez zmiany samych agentów?

**Odpowiedź:** uruchomić analizy jednocześnie, zamiast czekać na każdą po kolei. Zrobimy to w sekcji 5 przez Task.WhenAll.

## 5. Analizy współbieżnie – `Task.WhenAll`

Uruchom wszystkie analizy, zanim zaczniesz na którąkolwiek czekać. Zadania startują przy wywołaniu, a `await` jest dopiero przy `Task.WhenAll`:

```csharp
var financialTask = financialAgent.AnalyzeAsync(prompt);
var technicalTask = technicalAgent.AnalyzeAsync(prompt);
var riskTask = riskAgent.AnalyzeAsync(prompt);

var analyses = await Task.WhenAll(financialTask, technicalTask, riskTask);
```

![Concurrent agents](Diagrams/04b-concurrent-agents.svg)

**Rezultat:** około 13 s (najwolniejsza analiza 4 s + raport 5 s + wysyłka 4 s).

## 6. Ten wzorzec w repozytorium – `CompositeAgent`

W repozytorium wzorzec z `Task.WhenAll` jest już zaimplementowany w `src/AgentHub/Agents/CompositeAgent.cs`:

```csharp
public class CompositeAgent(params IAgent[] agents) : IAgent
{
    public async Task<string> GenerateAsync(string prompt, CancellationToken token)
    {
        string[] results = await Task.WhenAll(agents.Select(a => a.GenerateAsync(prompt, token)));

        var analysis = string.Join('\n', results);

        return analysis;
    }
}
```

`agents.Select(...)` wywołuje `GenerateAsync` dla każdego agenta, a każde wywołanie działa do pierwszego `await`. Dopiero potem `Task.WhenAll` czeka na wszystkie zadania naraz.

Agenty w `Program.cs` są składane w zagnieżdżone zespoły:

```csharp
IAgent businessTeam = new CompositeAgent(new FinalcialAgent(client), new RiskAgent(client));
IAgent expertTeam = new CompositeAgent(new TechnicalAgent(client));

IAgent agent = new CompositeAgent(businessTeam, expertTeam);
```

> Nazwa klasy `FinalcialAgent` zawiera literówkę, ale w materiałach używamy nazwy z kodu.

Każdy agent wywołuje `AiClient.SendAsync`, a ta klasa używa `SemaphoreSlim(2, 2)`. Oznacza to, że w tym samym czasie działają co najwyżej dwa zapytania.

Zmierzony przebieg uruchomienia repozytorium (z symulowanym opóźnieniem 3 s na każde zapytanie):

- trzy analizy startują niemal równocześnie (około 0 s),
- dwie pierwsze odpowiedzi pojawiają się po około 3 s,
- trzecia po około 6 s.

**Pytanie:** dlaczego trzy analizy trwają około 6 s, a nie około 3 s? Co w kodzie ogranicza liczbę równoległych zapytań?

**Odpowiedź:** AiClient używa SemaphoreSlim(2, 2), więc naraz działają dwa zapytania. Trzecie czeka na zwolnienie miejsca, stąd 3 s + 3 s.

## 7. Omówienie

- Uruchomienie a oczekiwanie: operacje startują przy tworzeniu zadań, a `await` oznacza tylko czekanie na wynik.
- `Task.WhenAll` zwraca wyniki w kolejności argumentów, a nie w kolejności ukończenia. Jeśli chcesz reagować na wyniki w kolejności ich napływania, potrzebujesz innego narzędzia niż `WhenAll`.
- Współbieżność (nakładanie się operacji) to nie to samo co równoległość na wielu rdzeniach.
- Współbieżność można ograniczać, np. semaforem (`SemaphoreSlim`), co może wydłużać czas całego procesu.

## 8. Pułapki

1. **`await` w pętli.** Jeśli zamiast `Task.WhenAll` użyjesz `foreach (var agent in agents) results.Add(await agent.GenerateAsync(prompt, token));`, każdy agent będzie czekał na poprzedniego i operacje wrócą do wykonania sekwencyjnego.

2. **Walidacja raportu.** W `Program.cs` wysyłka jest wykonywana tylko, gdy `isValid(report)` zwróci `true`. Predykat wymaga frazy „Rekomendujemy”, a tekst złożony z analiz jej nie zawiera. Zobaczysz więc komunikat `Report is invalid. Sending cancelled.`, a wysyłka się nie uruchomi.

   **Pytanie:** który element pipeline'u powinien dokładać rekomendację i gdzie powinien to robić?

   **Odpowiedź:** element, który składa końcowy tekst z analiz, czyli ReportAgent.GenerateAsync. Walidacja tylko sprawdza wynik i niczego nie dopisuje.

3. **Niepoczekane zadanie w `CustomerFeedbackAgent`.** Metoda `GenerateAsync` wywołuje `Parallel.ForEachAsync`, ale nie czeka na jego zakończenie (brak `await`). Obiekt `results` nie jest zapełniany, więc wynik pozostaje pusty, a licznik `counter` jest odczytywany przed zakończeniem pracy. Ten agent nie jest obecnie podłączony do łańcucha w `Program.cs`.

   **Pytanie:** jak naprawić tę metodę i co zmieni się w jej wyniku?

   **Odpowiedź:** dodać await przy Parallel.ForEachAsync i zapełniać results wewnątrz pętli. Wtedy wynik będzie kompletny, a licznik odczytany po zakończeniu pracy.

## 9. Podsumowanie

| Cecha | Sekwencyjnie | `Task.WhenAll` |
|---|---|---|
| Czas analiz (model dydaktyczny) | 9 s (4 + 3 + 2) | 4 s (najdłuższa) |
| Czas całego procesu (model dydaktyczny) | ok. 18 s | ok. 13 s |
| Kolejność wyników | Zgodna z kolejnością wywołań | Zgodna z kolejnością argumentów |

- `Task.WhenAll` pozwala uruchomić niezależne operacje naraz i poczekać na wszystkie.
- Wynik `Task.WhenAll` odpowiada kolejności argumentów.
- Sam `async` nie gwarantuje szybkości. Liczy się, czy operacje się nakładają i czy nie są ograniczone przez zasoby (w repo: semafor w `AiClient`).
- Pojedynczy `await` w złym miejscu potrafi zamienić równoległy przepływ w sekwencyjny.

## Następna lekcja – najszybsza odpowiedź

**Nowe wymaganie:** użytkownik chce zobaczyć odpowiedź jak najszybciej, nie czekając na najwolniejszego agenta.

Przejdź do [Lekcji 05 – Najszybsza odpowiedź](05-FastestResponse.md), w której poznasz `Task.WhenAny`.
