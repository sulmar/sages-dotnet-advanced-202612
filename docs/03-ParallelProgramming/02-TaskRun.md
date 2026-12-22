# Lekcja 02 – Przeniesienie obliczeń

**Projekt:** `src/AgentHub`
**Cel:** poznać `Task.Run` i ThreadPool oraz zrozumieć różnicę między przeniesieniem pracy na inny wątek a jej przyspieszeniem.

## 1. Wymaganie biznesowe

Wyszukiwanie w bazie wiedzy nie może blokować wątku, który obsługuje resztę aplikacji. Ma działać w tle.

**Pytanie:** czy uruchomienie w tle sprawia, że wyszukiwanie trwa krócej?

**Odpowiedź:** nie. `Task.Run` odciąża wątek główny, który może wykonywać inną pracę, ale samo wyszukiwanie na jednym rdzeniu trwa tyle samo.

## 2. Stan początkowy

Punkt wyjścia to lekcja 01. `KnowledgeBase.Search` działa sekwencyjnie na wątku głównym.

> **Powiązanie z repozytorium:** w `src/AgentHub/Program.cs` agenci są już uruchamiani przez `Task.Run`, np. `Task.Run(() => budget.TryReserve(40m))`. To ten sam mechanizm, który w tej lekcji zastosujesz do wyszukiwania.

## 3. Diagram

![Diagram: Task.Run i wyszukiwanie](Diagrams/02-parallel.svg)

Diagram pokazuje przepływ: wątek główny wywołuje `Task.Run`, wyszukiwanie wykonuje się w puli, a wynik wraca do wątku głównego.

## 4. Kroki zmian z kodem

### Krok 1. Uruchomienie wyszukiwania przez Task.Run

```csharp
var backgroundSearch = Task.Run(() => knowledgeBase.Search(prompt));

// wątek główny jest wolny tutaj
"Doing other work...".WriteLine(MessageType.Progress);

var backgroundTopDocuments = await backgroundSearch;
```

### Krok 2. Porównanie identyfikatorów wątków

`ConsoleExtensions` dopisuje do każdego komunikatu identyfikator wątku. Zwróć uwagę, że wątek główny i wątek wyszukiwania mają różne numery:

```csharp
$"Main thread: {Environment.CurrentManagedThreadId}".WriteLine(MessageType.Diagnostic);
```

Wątek główny ma zwykle `#01`, a wyszukiwanie wykonuje się na wątku z puli, np. `#04`.

## 5. Oczekiwany rezultat

- Lista top 10 jest identyczna jak w lekcji 01.
- Czas wyszukiwania jest porównywalny z lekcją 01, orientacyjnie około 19–25 ms.
- Wątek główny jest wolny w czasie wyszukiwania, może wykonywać inną pracę.

**Pytanie:** co zyskaliśmy, skoro czas się nie zmienił?

**Odpowiedź:** wątek główny jest wolny, a obliczenia nie są szybsze.

## 6. Omówienie

- `Task.Run` przekazuje pracę do puli wątków i zwraca `Task`. Nie tworzy nowego wątku za każdym wywołaniem.
- Jedno wyszukiwanie to nadal jeden rdzeń. Przeniesienie na inny wątek nie zmienia liczby operacji.
- Przyspieszenie zaczyna się dopiero wtedy, gdy pracę podzielimy na części, które mogą działać jednocześnie. Zajmiemy się tym w lekcjach 03–05.
- ThreadPool jest współdzielony z resztą aplikacji. Długie blokowanie wątku w `Task.Run` może spowolnić inne zadania.

## 7. Pułapki

- `Task.Run` nie jest magicznym przyspieszeniem. Ten przykład pokazuje to celowo.
- `await` stawiaj tam, gdzie wynik jest potrzebny, a nie zaraz po starcie zadania. Inaczej tracisz zysk z pracy w tle.
- Nie blokuj wyniku przez `.Result` ani `.Wait()` w wątku, który obsługuje interfejs lub żądania.

## 8. Podsumowanie

- `Task.Run` oddziela wykonanie pracy od wątku, który ją zleca.
- Sam `Task.Run` nie skraca czasu obliczeń na jednym rdzeniu.
- Zysk z równoległości pojawia się dopiero przy podziale pracy na niezależne części.

## 9. Dalej

Następna lekcja: [03 – Równoległe wyszukiwanie](03-ParallelFor.md). Podzielisz pętlę po dokumentach na partycje wykonywane przez kilka rdzeni.
