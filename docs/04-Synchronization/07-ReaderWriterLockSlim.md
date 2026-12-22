# Lekcja 07 – Wspólna baza wiedzy

**Projekt:** AgentHub
**Mechanizmy:** `ReaderWriterLockSlim`
**Checkpoint:** sync-07

## 1. Cel

Chronić wspólny słownik dokumentów tak, aby wielu czytelników działało równolegle, a aktualizacja była wyłączna. Porównać to z prostym `lock` i z podejściem snapshotowym.

## 2. Wymaganie biznesowe

Baza wiedzy dokumentów jest czytana przez wielu agentów naraz (wyszukiwanie, analiza), a aktualizowana rzadko (dodanie lub zmiana dokumentu). Odczyty nie powinny czekać na siebie nawzajem.

## 3. Stan początkowy

- Lekcja 06 zakończona.
- W repozytorium nie ma jeszcze klasy bazy wiedzy. Tworzymy `src/AgentHub/KnowledgeBase.cs` z prostym słownikiem `Dictionary<string, string>`.
- Dokumenty mogą być tymczasowo tworzone w `Program.cs` (podobnie jak tablica `documents` w `CustomerFeedbackAgent`).

## 4. Diagram

![Wspólna baza wiedzy](Diagrams/07-sync.svg)

[Diagrams/07-sync.svg](Diagrams/07-sync.svg)

Diagram pokazuje wielu czytelników i jednego administratora. Czytelnicy mogą działać równocześnie, administrator wymaga wyłączności.

## 5. Kroki zmian w kodzie

1. Utwórz `src/AgentHub/KnowledgeBase.cs`:
   ```csharp
   using System.Threading;

   namespace AgentHub;

   public class KnowledgeBase : IDisposable
   {
       private readonly Dictionary<string, string> _documents = new();
       private readonly ReaderWriterLockSlim _lock = new();

       public bool TryGet(string id, out string? content)
       {
           _lock.EnterReadLock();
           try
           {
               return _documents.TryGetValue(id, out content);
           }
           finally
           {
               _lock.ExitReadLock();
           }
       }

       public void Upsert(string id, string content)
       {
           _lock.EnterWriteLock();
           try
           {
               _documents[id] = content;
           }
           finally
           {
               _lock.ExitWriteLock();
           }
       }

       public Dictionary<string, string> Snapshot()
       {
           _lock.EnterReadLock();
           try
           {
               return new Dictionary<string, string>(_documents);
           }
           finally
           {
               _lock.ExitReadLock();
           }
       }

       public void Dispose() => _lock.Dispose();
   }
   ```
2. W `Program.cs` na czas lekcji utwórz bazę, uruchom kilku czytelników (`Task.Run` z pętlą `TryGet`) i jednego pisarza (`Upsert` co 100 ms). Na końcu wypisz liczbę dokumentów.
3. Zamień wewnętrzną blokadę na `lock (_documents)` w wersji porównawczej i zmierz (orientacyjnie, przez `Stopwatch`), czy odczyty czekają na siebie.
4. Zastanów się nad snapshotem: `Snapshot()` kopiuje słownik pod blokadą odczytu. Dalsze przetwarzanie kopii nie wymaga blokady.
5. Dodaj test, który wywoła `EnterReadLock` dwukrotnie w tym samym wątku (w `using`-owanym bloku) i zobacz wyjątek `LockRecursionException` (domyślna polityka `NoRecursion`).

## 6. Oczekiwany rezultat

- Odczyty mogą działać równolegle, a zapis wstrzymuje je tylko na czas aktualizacji.
- `Snapshot` daje spójną kopię, która nie zmienia się w trakcie dalszej pracy.
- Porównanie z prostym `lock` pokazuje, że przy przewadze odczytów RWLS daje więcej równoległości, ale ma wyższy narzut. Przy krótkich operacjach prosty `lock` bywa szybszy.

## 7. Pułapki

- **Brak `Dispose`.** `ReaderWriterLockSlim` implementuje `IDisposable`; zwolnij go, gdy baza nie jest już potrzebna.
- **Rekurencja domyślnie zabroniona.** Wejście w read lock w tym samym wątku po już posiadanym read locku rzuca `LockRecursionException`.
- **Upgrade read → write.** Przejście z odczytu na zapis wymaga `EnterUpgradeableReadLock`; zwykły read lock nie wystarcza i może zakleszczyć.
- **Zwracanie referencji do wewnętrznej struktury.** Gdy zwrócisz `_documents` na zewnątrz, czytelnik może ją zmodyfikować poza blokadą. Zwracaj kopię (snapshot).
- **Zbyt częste zapisy.** Przy częstych aktualizacjach RWLS nie daje korzyści.

## 8. Zastanów się…

- Kiedy `ReaderWriterLockSlim` przestaje być lepszy od zwykłego `lock`?

  **Odpowiedź:** Gdy odczyty są krótkie albo zapisy częste. Narzut `ReaderWriterLockSlim` jest większy niż prostego `lock`, więc przy krótkich sekcjach zwykły `lock` bywa szybszy.
- Czy `Snapshot` jest tańszy niż trzymanie blokady odczytu przez całe przetwarzanie? Od czego to zależy?

  **Odpowiedź:** `Snapshot` trzyma blokadę tylko na czas kopiowania, a przetwarzanie kopii jej nie wymaga. Koszt zależy od rozmiaru danych: przy dużym słowniku kopiowanie może kosztować więcej niż długa blokada odczytu.
- Dlaczego potrzebujemy wersji z `EnterUpgradeableReadLock`, jeśli dopiero po odczycie wiemy, że trzeba zapisać?

  **Odpowiedź:** `EnterUpgradeableReadLock` pozwala przejść od odczytu do zapisu bez zwalniania blokady. Bez niego trzeba zwolnić odczyt i zdobyć zapis, a w tym czasie stan może się zmienić.

## 9. Podsumowanie

- `ReaderWriterLockSlim` rozróżnia odczyt (wielu naraz) od zapisu (wyłącznie).
- Pamiętaj o `Dispose`, polityce rekurencji i nie zwracaj wewnętrznych struktur.
- Snapshot upraszcza dalszą pracę na danych.

## 10. Przejście dalej

Lekcja 08 – [Wiele procesów](08-Mutex.md): zapis raportu do wspólnego pliku z kilku procesów.
