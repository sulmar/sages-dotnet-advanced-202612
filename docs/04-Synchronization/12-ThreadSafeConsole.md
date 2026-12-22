# Lekcja 12 – Bezpieczna konsola

**Projekt:** AgentHub
**Mechanizmy:** thread safety, pojedynczy zapis
**Checkpoint:** sync-12

## 1. Cel

Pokazać, dlaczego zmiana koloru konsoli w kilku krokach nie jest bezpieczna przy wielu wątkach, i dlaczego pojedynczy zapis z sekwencją ANSI wystarcza bez dodatkowej blokady.

## 2. Wymaganie biznesowe

Wielu agentów wypisuje komunikaty w różnych kolorach (informacja, błąd, sukces). Komunikaty nie mogą się mieszać, a kolor jednego komunikatu nie może „przeciekać” do innego.

## 3. Stan początkowy

- Lekcja 11 zakończona.
- `src/AgentHub/ConsoleExtensions.cs` zawiera metodę rozszerzającą `WriteLine(this string message, MessageType type)`. Buduje jeden ciąg z kodem ANSI, komunikatem i resetem, po czym wywołuje `Console.WriteLine` raz.
- Nie ma jeszcze wspólnej blokady na konsolę.

## 4. Diagram

![Bezpieczna konsola](Diagrams/12-sync.svg)

[Diagrams/12-sync.svg](Diagrams/12-sync.svg)

Diagram pokazuje wielu agentów piszących do jednej konsoli. Liczy się, czy zapis jest pojedynczy.

## 5. Kroki zmian w kodzie

1. Przeczytaj `ConsoleExtensions.WriteLine`. Zauważ, że kolor jest częścią ciągu, a nie stanem konsoli.
2. Dla porównania dodaj wersję zawodną (tylko na czas lekcji):
   ```csharp
   public static void WriteLineUnsafe(this string message, ConsoleColor color)
   {
       Console.ForegroundColor = color;
       Console.WriteLine(message);
       Console.ResetColor();
   }
   ```
3. Uruchom 10 wątków, każdy wypisuje kilka komunikatów w innym kolorze, przez wersję zawodną. Zaobserwuj, że kolory się mieszają lub zostają przestawione.
4. Przełącz się na `WriteLine` z `ConsoleExtensions` (pojedynczy zapis). Uruchom ten sam scenariusz.
5. Sprawdź, czy dodanie `lock` wokół `Console.WriteLine` jest potrzebne. Zwróć uwagę, że `Console.Out` jest zsynchronizowany, a pojedyncze wywołanie nie wymaga dodatkowej blokady.
6. Usuń wersję zawodną po lekcji.

## 6. Oczekiwany rezultat

- Wersja z `ForegroundColor` pokazuje przeplatanie kolorów: jeden komunikat przejmuje kolor innego albo zostaje bez koloru.
- Wersja z pojedynczym zapisem ANSI daje czytelne komunikaty w swoim kolorze.
- Dodatkowa blokada nie jest potrzebna i tylko spowalnia wypisywanie.

## 7. Pułapki

- **`Console.ForegroundColor` jest stanem globalnym.** Dotyczy całej konsoli, nie jednego wątku.
- **Wiele wywołań zapisu to wiele okazji do przeplotu.** Ustawienie koloru, zapis i reset to trzy osobne kroki.
- **Dodawanie `lock` bez potrzeby.** Blokada wokół pojedynczego `Console.WriteLine` nie zwiększa bezpieczeństwa, a spowalnia.
- **Brak resetu koloru.** Jeśli nie wrócisz do `Reset`, następne komunikaty też będą kolorowe.
- **Terminal bez obsługi ANSI.** Kody ANSI mogą nie działać w każdym terminalu. Sprawdź środowisko.

## 8. Zastanów się…

- Dlaczego pojedynczy zapis z kodem ANSI jest bezpieczniejszy od ustawiania `ForegroundColor`?

  **Odpowiedź:** Jeden zapis z kodem ANSI to jedno wywołanie, więc nie przeplata się z innymi. Ustawienie `ForegroundColor` to osobna operacja, a kolor może zmienić inny wątek między nimi.
- Czy `Console.Out` jest bezpieczne do użycia z wielu wątków? Co gwarantuje, a czego nie?

  **Odpowiedź:** `Console.Out` synchronizuje pojedyncze wywołania, więc nie uszkodzi danych. Nie gwarantuje jednak kolejności ani niepodzielności linii złożonej z kilku wywołań.
- Kiedy nadal potrzebna jest blokada przy wypisywaniu?

  **Odpowiedź:** Gdy wypisujemy kilka elementów jako jedną logiczną całość albo zmieniamy stan konsoli (kolor, kursor) razem z zapisem.

## 9. Podsumowanie

- Stan globalny (np. kolor konsoli) wymaga synchronizacji albo unikania.
- Pojedynczy zapis z gotowym ciągiem znaków jest prostym sposobem na bezpieczne wypisywanie.
- Nie dodawaj blokady bez powodu.

## 10. Przejście dalej

To koniec modułu 04. Następny moduł: 05 – Concurrent Collections & Channels.
