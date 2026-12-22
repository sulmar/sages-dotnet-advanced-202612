# Lekcja 09 – Przetwarzanie w kolejności zakończenia

**Projekt:** `src/AgentHub`
**Cel:** przetwarzać wyniki w kolejności ich zakończenia przez `Task.WhenAny` w pętli i powiązać wynik z jego źródłem.

## 1. Cel lekcji

Zobaczysz, jak reagować na każdy wynik od razu po jego zakończeniu. Dowiesz się, dlaczego `WhenAll` nie nadaje się do pokazywania wyników w miarę ich napływania.

## 2. Wymaganie biznesowe

Panel analiz ma pokazywać każdą analizę od razu po jej zakończeniu, a nie dopiero po zakończeniu wszystkich.

- FinancialAgent: 5 s.
- TechnicalAgent: 2 s.
- RiskAgent: 4 s.

Czasy są modelowe, zgodne z diagramem 09a. Różnią się od lekcji 04, bo tu pokazujemy kolejność zakończeń.

## 3. Zastanów się

**Pytanie:** czy można pokazać pierwszy wynik, zanim zakończą się pozostałe analizy?

**Odpowiedź:** tak. Trzeba obsługiwać wyniki w miarę ich napływania, a nie czekać na wszystkie naraz.

**Pytanie:** czy `Task.WhenAll` z lekcji 04 wystarczy?

**Odpowiedź:** nie. `WhenAll` zwraca wyniki w kolejności argumentów i dopiero po zakończeniu wszystkich.

## 4. Stan początkowy

`CompositeAgent` z lekcji 04 uruchamia analizy naraz i zwraca wszystkie wyniki po 5 s:

```csharp
string[] results = await Task.WhenAll(agents.Select(a => a.GenerateAsync(prompt, token)));
```

**Ograniczenie:** Technical (2 s) i Risk (4 s) są gotowe wcześniej, ale wyświetlenie czeka na Financial (5 s). Tablica nie mówi też, który wynik pochodzi od którego agenta.

## 5. Diagram oczekiwanego zachowania

![Completion order](Diagrams/09a-completion-order.svg)

Diagram 09a pokazuje wyniki w kolejności zakończeń: Technical (2 s), Risk (4 s), Financial (5 s).

## 6. Zmiany w kodzie

### Szkic: pętla `WhenAny`

Każdy wynik niesie nazwę agenta, a pętla odbiera zakończone zadania jedno po drugim:

```csharp
public record AnalysisResult(string Agent, string Text);

static async Task<AnalysisResult> RunAsync(string name, IAgent agent, string prompt, CancellationToken token)
{
    string text = await agent.GenerateAsync(prompt, token);

    return new AnalysisResult(name, text);
}

var pending = new List<Task<AnalysisResult>>
{
    RunAsync("Financial", financialAgent, prompt, token),
    RunAsync("Technical", technicalAgent, prompt, token),
    RunAsync("Risk", riskAgent, prompt, token),
};

while (pending.Count > 0)
{
    Task<AnalysisResult> finished = await Task.WhenAny(pending);
    pending.Remove(finished);

    AnalysisResult result = await finished;

    $"{result.Agent}: {result.Text}".WriteLine(MessageType.Progress);
}
```

**Pytanie:** dlaczego wynik niesie nazwę agenta?

**Odpowiedź:** `WhenAny` zwraca tylko zakończone zadanie. Bez nazwy nie wiemy, który agent go wyprodukował.

### Odmiana od .NET 9: `Task.WhenEach`

Od .NET 9 pętlę można zapisać z `Task.WhenEach`, który zwraca `IAsyncEnumerable<Task<T>>`:

```csharp
await foreach (Task<AnalysisResult> finished in Task.WhenEach(pending))
{
    AnalysisResult result = await finished;

    $"{result.Agent}: {result.Text}".WriteLine(MessageType.Progress);
}
```

Działanie jest takie samo. Ręczne `WhenAny` pokazuje mechanizm, a `WhenEach` jest wygodniejszą formą.

## 7. Oczekiwany rezultat

Z czasami orientacyjnymi:

```
[02.010s] [#04] Technical: ...
[04.012s] [#05] Risk: ...
[05.014s] [#06] Financial: ...
```

Kolejność na panelu to kolejność zakończeń, a nie kolejność startu.

## 8. Pułapki

- **Brak `Remove`.** Bez usunięcia zakończonego zadania `WhenAny` zwraca je w kółko i pętla się nie kończy.
- **`WhenAny` nie zwraca wyniku.** Zwraca zadanie. Wynik albo wyjątek uzyskujesz przez `await finished`.
- **Wyjątek przerywa pętlę.** Jeśli jedna analiza się nie powiedzie, `await finished` rzuci wyjątek i pętla się zakończy. Pozostałe wyniki obsłuż jak w lekcji 07.
- **Koszt przy dużej liczbie zadań.** Ręczne `WhenAny` przeszukuje listę przy każdym obrocie. Dla wielu zadań lepszy jest `WhenEach`.

## 9. Podsumowanie

| Cecha | `Task.WhenAll` (lekcja 04) | Pętla `WhenAny` (lekcja 09) |
|---|---|---|
| Kiedy wyniki są dostępne | Wszystkie naraz, po najwolniejszym | Każdy po swoim zakończeniu |
| Kolejność wyników | Kolejność argumentów | Kolejność zakończeń |
| Pierwszy wynik na ekranie (model) | 5 s | 2 s |
| Skąd wynik pochodzi | Trzeba mapować po indeksie | Wynik niesie nazwę agenta |

- `WhenAny` w pętli przetwarza zadania w kolejności zakończeń.
- Zawsze usuwaj zakończone zadanie z listy.
- Wynik zwrócony przez `WhenAny` to zadanie, więc odbierz go przez `await`.

## 10. Dalej

Lekcja 10: użytkownik chce widzieć odpowiedź agenta na bieżąco, zamiast czekać na cały tekst.

[Przejdź do lekcji 10 – Iteratory i yield return](10-Iterators.md)
