# Lekcja 11 – Pomiary i integracja

**Projekt:** `src/AgentHub`
**Cel:** wykonać uczciwe pomiary (Release, rozgrzewka, mediana), sprawdzić poprawność wszystkich wariantów, rozróżnić zadania CPU-bound i I/O-bound oraz nie logować w mierzonej pętli.

## 1. Wymaganie biznesowe

Przed wdrożeniem zespół chce wiedzieć, która wersja wyszukiwania jest najszybsza i czy wszystkie zwracają ten sam ranking. Analiza AI ma być mierzona osobno, bo jest ograniczona czekaniem, a nie procesorem.

**Pytanie:** dlaczego pomiar w Debug nie nadaje się do decyzji o wdrożeniu?

**Odpowiedź:** w Debug kod jest mniej zoptymalizowany, więc czasy nie odpowiadają temu, co będzie działać po wdrożeniu. Decyzję opieramy na Release, z rozgrzewką i medianą z kilku przebiegów.

## 2. Stan początkowy

Punkt wyjścia to lekcja 10. Wszystkie warianty działają, ale pomiary są orientacyjne (Debug, pierwsze uruchomienie z rozgrzewką puli).

> **Powiązanie z repozytorium:** w `src/AgentHub/Budget.cs` blokada `lock` chroni wspólny stan. Pamiętaj, że pomiar nie może zmieniać zachowania mierzonego kodu, a logowanie w pętli je zmienia.

## 3. Zasady pomiaru

- Uruchamiaj w konfiguracji Release: `dotnet run -c Release --project src/AgentHub`. Program wypisuje, która konfiguracja działa.
- Wykonaj dwa wywołania rozgrzewki przed pomiarem (JIT, start puli wątków).
- Zmierz pięć przebiegów. Wynik to mediana i minimum.
- Nie loguj w mierzonej pętli. Wyniki wypisuj dopiero po zebraniu czasów.

## 4. Kroki zmian z kodem

### Krok 1. Pętla pomiarowa

```csharp
for (var repeat = 0; repeat < measuredRuns; repeat++)
{
    var stopwatch = Stopwatch.StartNew();
    var result = run();
    stopwatch.Stop();

    times.Add(stopwatch.Elapsed.TotalMilliseconds);
    correct &= SameRanking(expected, result);
}
```

Zwróć uwagę, że poprawność (`SameRanking`) sprawdzasz w tej samej pętli, ale bez wypisywania.

### Krok 2. Integracja przepływu

Końcowy przebieg programu:

1. Wyszukiwanie top 10 dokumentów.
2. Analiza tych dokumentów przez AI z limitem 3.
3. Analizy agentów i analizy dokumentów trafiają do raportu (`Analyses received: 13`).
4. Wysyłka raportu.

## 5. Oczekiwany rezultat

Przykładowe wyniki (Release, 12 procesorów, orientacyjnie). Mediana:

| Wariant | Mediana | Poprawność |
|---|---|---|
| Sequential | ~5,4 ms | zgodny |
| Parallel.For | ~2,5 ms | zgodny |
| Parallel.ForEach | ~4,1 ms | zgodny |
| PLINQ | ~10,4 ms | zgodny |
| Local state | ~4,3 ms | zgodny |

Analiza AI (10 dokumentów, każde wywołanie 200 ms):

| Limit | Mediana |
|---|---|
| 1 | ~2016 ms |
| 3 | ~807 ms |
| 10 | ~202 ms |

Twoje liczby będą inne. Nie wpisuj ich do wymagań jako stałych wartości.

**Pytanie:** dlaczego PLINQ, który jest „najbardziej równoległy”, wypada najgorzej?

**Odpowiedź:** przy 20 000 krótkich zadaniach dominuje narzut planowania, a PLINQ dodatkowo sortuje cały zbiór, żeby ustalić ranking. Koszt tych operacji jest większy niż zysk z równoległości.

## 6. Omówienie

- Pomiar bez rozgrzewki i bez Release nie mówi nic o realnym czasie.
- Poprawność (`same result`) jest tak samo ważna jak czas. Szybki wynik, który jest zły, jest bezużyteczny.
- Zadania CPU-bound (`Parallel.For`, PLINQ) i I/O-bound (`Parallel.ForEachAsync`) wymagają innych narzędzi i innych oczekiwań.
- **Pytanie:** czy zwiększanie limitu zawsze pomaga?

  **Odpowiedź:** Nie, jeśli zewnętrzny dostawca ogranicza liczbę zapytań albo zaczyna zwracać błędy 429.
- Analiza AI nie zużywa procesora, tylko czeka. Dlatego limit 10 daje jedną rundę czekania. Przy obliczeniach CPU byłoby inaczej.

## 7. Pułapki

- Logowanie w pętli zmienia wynik pomiaru bardziej niż sama praca.
- Porównywanie wyników z Debug i Release prowadzi do błędnych wniosków.
- Pojedynczy pomiar bywa zaszumiony. Mediana z kilku przebiegów jest bezpieczniejsza.
- Diagramy w `Diagrams/` są schematami koncepcyjnymi. Konkretne liczby pochodzą tylko z pomiarów.

## 8. Podsumowanie modułu

W tym module przeszedłeś drogę od sekwencyjnego wyszukiwania do równoległego przetwarzania:

- **Sekwencja i ranking** (lekcja 01): deterministyczny wynik jako punkt odniesienia.
- **Przeniesienie na wątek** (lekcja 02): `Task.Run` odciąża wątek, ale nie przyspiesza obliczeń.
- **Równoległe pętle** (lekcje 03–05): `Parallel.For`, `Parallel.ForEach`, `ParallelOptions`. Zapis do osobnych indeksów.
- **Bezpieczne gromadzenie** (lekcje 04 i 09): `ConcurrentBag`, tablica indeksowana, stan lokalny.
- **PLINQ** (lekcja 06): zapytanie z jawnym rankingiem.
- **Niezależne operacje i anulowanie** (lekcje 07–08): `Parallel.Invoke`, `CancellationToken`, `Stop` i `Break`.
- **Operacje I/O** (lekcja 10): `Parallel.ForEachAsync` z limitem współbieżności.
- **Pomiary** (lekcja 11): Release, rozgrzewka, mediana i poprawność.

Najważniejsza zasada: szybki wynik jest dobry tylko wtedy, gdy jest poprawny i powtarzalny.

## 9. Dalej

Następny moduł: **04 – Synchronization**. Zajmie się współdzielonym budżetem, blokadami, semaforami i operacjami atomowymi. Wróć do [README modułu](README.md), aby zobaczyć spis lekcji.
