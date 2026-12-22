# Lekcja 12 – Callbacki: sekwencyjne kontra współbieżne

**Projekt:** `src/AgentHub`
**Cel:** uruchamiać callbacki po zakończeniu zadania przez `Task.ContinueWith` i `Unwrap`, porównać je z `await` i uruchomić niezależne callbacki współbieżnie.

## 1. Cel lekcji

Zobaczysz dwa sposoby dołączania callbacków do zadania agenta. Dowiesz się, dlaczego `ContinueWith` wymaga `Unwrap` przy asynchronicznych lambdach i kiedy `await` jest wygodniejszy.

## 2. Wymaganie biznesowe

Po wygenerowaniu raportu trzeba go zapisać i powiadomić zespół. Oba kroki potrzebują tylko raportu i nie zależą od siebie.

- Generowanie raportu przez agenta: 3 s.
- Zapis raportu (Save): 2 s.
- Powiadomienie (Notify): 3 s.

Czasy są modelowe, zgodne z diagramami 12a i 12b. W repozytorium `ReportStorage.Save` jest synchroniczny i trwa 5 s, więc to inny model czasu niż w diagramie.

## 3. Zastanów się

**Pytanie:** czy zapis musi zakończyć się przed powiadomieniem?

**Odpowiedź:** nie. Oba callbacki potrzebują tylko raportu. Po zakończeniu agenta można je uruchomić naraz. Całość trwa wtedy 3 s + max(2 s, 3 s) = 6 s.

## 4. Stan początkowy

Stan po lekcji 11 to pojedynczy wynik agenta. Callbacki uruchamiamy po jego zakończeniu. Symulacje:

```csharp
static Task SaveAsync(string report) => Task.Delay(TimeSpan.FromSeconds(2));

static Task NotifyAsync(string report) => Task.Delay(TimeSpan.FromSeconds(3));
```

Sekwencyjny kod z `await`:

```csharp
var report = await agent.GenerateAsync(prompt, token);

await SaveAsync(report);
await NotifyAsync(report);
```

**Rezultat:** około 8 s (3 s agent, 2 s zapis, 3 s powiadomienie). Powiadomienie czeka na zapis, choć nie musi.

## 5. Diagramy oczekiwanego zachowania

![Sequential callbacks](Diagrams/12a-sequential-callbacks.svg)

![Concurrent callbacks](Diagrams/12b-concurrent-callbacks.svg)

Diagram 12a: Save po Agent, Notify po Save, około 8 s. Diagram 12b: Save i Notify startują po Agent, około 6 s.

## 6. Zmiany w kodzie

### Callbacki przez `ContinueWith` – sekwencyjnie

`ContinueWith` dołącza kontynuację do zadania. Lambda zwraca `Task`, więc wynik to `Task<Task>`. `Unwrap` spłaszcza go do `Task`:

```csharp
Task<string> agentTask = agent.GenerateAsync(prompt, token);

Task sequential = agentTask
    .ContinueWith(t => SaveAsync(t.Result)).Unwrap()
    .ContinueWith(_ => NotifyAsync("")).Unwrap();
```

Ten zapis pokazuje mechanizm, ale `NotifyAsync` nie dostaje raportu. Przy prawdziwym callbacku trzeba przekazać wynik do kolejnego kroku, co w `ContinueWith` jest mniej czytelne niż w `await`.

### Callbacki przez `ContinueWith` – współbieżnie

Oba callbacki dołączamy do tego samego zadania agenta. Uruchamiają się po jego zakończeniu i działają równolegle:

```csharp
Task<string> agentTask = agent.GenerateAsync(prompt, token);

Task saveTask = agentTask.ContinueWith(t => SaveAsync(t.Result)).Unwrap();
Task notifyTask = agentTask.ContinueWith(t => NotifyAsync(t.Result)).Unwrap();

await Task.WhenAll(saveTask, notifyTask);
```

### To samo z `await`

Wersja z `await` jest czytelniejsza. Współbieżność wynika z tego, że zadania są uruchomione przed `await`:

```csharp
var report = await agent.GenerateAsync(prompt, token);

Task saveTask = SaveAsync(report);
Task notifyTask = NotifyAsync(report);

await Task.WhenAll(saveTask, notifyTask);
```

**Pytanie:** dlaczego w nowym kodzie zwykle wybieramy `await` zamiast `ContinueWith`?

**Odpowiedź:** `await` daje ten sam efekt z mniejszą liczbą szczegółów do zapamiętania. `ContinueWith` przydaje się przy starszym kodzie albo gdy trzeba świadomie wybrać harmonogram kontynuacji.

## 7. Oczekiwany rezultat

Wersja współbieżna, z czasami orientacyjnymi:

```
[03.004s] [#04] Saving report ...
[03.005s] [#05] Notifying ...
[05.008s] [#04] Report saved.
[06.009s] [#05] Notification sent.
```

Zapis i powiadomienie startują po 3 s, a całość kończy się po 6 s.

## 8. Pułapki

- **`ContinueWith` z `async` lambdą bez `Unwrap`.** Lambda `async` zwraca `Task<Task>`. Bez `Unwrap` nie czekasz na wewnętrzne zadanie, a jego wyjątek ginie.
- **`t.Result` na zadaniu z błędem.** Dostęp do `Result` rzuca `AggregateException`. `await` rzuca oryginalny wyjątek, więc jest czytelniejszy.
- **Kontekst synchronizacji.** `await` wraca do kontekstu synchronizacji (np. wątku UI). `ContinueWith` tego nie robi domyślnie, więc harmonogram trzeba wybrać jawnie.
- **`async void` jako callback zdarzenia.** Zdarzenie `ReportSent` z modułu 01 wywołuje handler synchronicznie. Handler `async void` nie zwraca `Task`, więc jego wyjątków nie da się obsłużyć z zewnątrz. Używaj `async Task` tam, gdzie to możliwe.

## 9. Podsumowanie

| Cecha | Sekwencyjnie | Współbieżnie |
|---|---|---|
| Kod | `await` po kolei | Dwa callbacki dołączone do tego samego zadania, potem `WhenAll` |
| Czas (model) | ok. 8 s | ok. 6 s |
| Kolejność | Zapis, potem powiadomienie | Równolegle po zakończeniu agenta |
| Zalecany zapis | `await` | `await Task.WhenAll(...)` |

- Callbacki po zakończeniu zadania można dołączyć przez `ContinueWith`, ale w nowym kodzie zwykle wystarczy `await`.
- Równoległe callbacki wymagają, by oba startowały po zakończeniu tego samego zadania.
- `ContinueWith` z `async` lambdą wymaga `Unwrap`.

To jest ostatnia lekcja modułu 02. Następny moduł to Parallel Programming.
