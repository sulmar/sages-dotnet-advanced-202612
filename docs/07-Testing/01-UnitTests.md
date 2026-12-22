# 01. Testy jednostkowe i konwencja nazw

## Wymaganie biznesowe

`ReportAgent` ma zwrócić raport zawierający pytanie, analizę agenta i rekomendację. Zanim raport trafi do klienta, chcemy mieć pewność, że ta treść zawsze się zgadza, niezależnie od zmian w kodzie.

## Stan początkowy

Bez testu jedyny sposób sprawdzenia to ręczne uruchomienie aplikacji i obejrzenie konsoli. Trwa to kilkanaście sekund na każdy scenariusz, a błąd w warunku brzegowym łatwo przeoczyć.

## Pierwszy test

```csharp
[Fact]
public async Task GenerateAsync_WhenCalled_ShouldReturnReportWithAnalysis()
{
    // Arrange
    var prompt = "Wdrożenie AI";

    // Act
    var task = sut.GenerateAsync(prompt, agent);
    // ... przesuwanie czasu, patrz lekcja 05

    var result = await task.WaitAsync(TimeSpan.FromSeconds(3), timeProvider);

    // Assert
    Assert.Contains(prompt, result);
    Assert.Contains("Przykładowa analiza AI", result);
    Assert.Contains("Rekomendacja:", result);
}
```

- `[Fact]` oznacza test bez parametrów. Atrybut `Xunit` jest dodany globalnie w pliku projektu.
- **Arrange** przygotowuje obiekty, **Act** wywołuje testowaną metodę, **Assert** sprawdza wynik.
- Każda asercja mówi, co dokładnie ma być w wyniku. Jedna asercja na jedną cechę ułatwia diagnozę.

## Konwencja nazw

Plik `ReportAgentTests.cs` stosuje nazwy `{Metoda}_{Scenariusz}_{OczekiwaneZachowanie}`:

- `GenerateAsync_WhenCalled_ShouldReturnReportWithAnalysis`,
- `GenerateAsync_WhenAgentFails_ShouldThrowException`,
- `GenerateAsync_WhenCancelled_ShouldThrowOperationCancelledException`.

Z nazwy od razu widać, co się testuje, w jakich warunkach i czego oczekujemy.

## Ścieżka błędu

Test sprawdza też, że błąd zależności nie jest połykany:

```csharp
var sut = new ReportAgent();
var task = sut.GenerateAsync("a", new FailingFakeAgent());

await Assert.ThrowsAnyAsync<HttpRequestException>(() => task);
```

## Diagram

![Arrange, Act, Assert](Diagrams/01-arrange-act-assert.svg)

Każdy test składa się z trzech faz. Nazwa testu opisuje warunek i oczekiwany wynik.

## Podsumowanie

Test jednostkowy sprawdza jedną metodę w izolacji. Nazwa opisuje warunek, a asercje pokazują oczekiwany wynik. Kolejna lekcja pokazuje, jak odizolować metodę od zależności.
