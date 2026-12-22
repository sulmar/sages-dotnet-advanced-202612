# Lekcja 01 – Własne typy delegatów

**Projekt:** `src/AgentHub`
**Cel:** zadeklarować własny typ delegatu, przekazać sposób dostarczenia raportu jako parametr i wywołać go w `Send`.

## 1. Cel lekcji

Zobaczysz, jak przekazać zachowanie jako argument metody, zamiast wpisywać je na stałe w jej ciele. Dowiesz się, czym jest delegat i czym różni się method group od wywołania metody.

## 2. Wymaganie biznesowe

Raport może być dostarczany różnymi kanałami: e-mailem, SMS-em albo przez Microsoft Teams. Wybór kanału nie powinien być zaszyty w klasie `ReportSender`.

## 3. Zastanów się

**Pytanie:** czy `ReportSender` powinien wiedzieć, jak wysłać SMS, skoro to tylko jeden z kanałów?

**Odpowiedź:** nie powinien, ponieważ narusza to zasady SOLID:

- **Single Responsibility Principle** (zasada pojedynczej odpowiedzialności): `ReportSender` ma odpowiadać za wysyłanie raportu, a nie za szczegóły każdego kanału.
- **Open/Closed Principle** (zasada otwarte–zamknięte): dodanie kanału wymagałoby zmiany istniejącej klasy zamiast jej rozszerzenia.
- **Dependency Inversion Principle** (zasada odwrócenia zależności): dzięki delegatowi `ReportSender` zależy od abstrakcji (sygnatury `DeliveryHandler`), a nie od konkretnych kanałów. Wybór kanału należy do kodu wywołującego, a nie do klasy wysyłającej.

## 4. Stan początkowy

Przed lekcją `ReportSender.Send` wysyła raport bez przekazywania sposobu dostarczenia. Kanał jest wpisany w ciało metody:

```csharp
public void Send(string report, TimeSpan duration)
{
    "Sending report...".WriteLine(MessageType.Started);

    Thread.Sleep(duration);

    "Delivering by Email".WriteLine(MessageType.Info);

    $"Report sent: {report}".WriteLine(MessageType.Success);
}
```

![Bezpośrednie wywołanie](Diagrams/00-starter.svg)

**Ograniczenie:** dodanie kanału SMS lub Teams wymaga edycji `ReportSender`. Klasa, która ma tylko wysyłać raport, zaczyna znać szczegóły każdego kanału.

**Pytanie:** które linie w `Send` odpowiadają za wybór kanału, a które za samą wysyłkę? Co trzeba zmienić, żeby dodać Teams?

**Odpowiedź:** w stanie początkowym wybór kanału i wysyłka są w tej samej metodzie. Dodanie Teams wymaga więc edycji `ReportSender`.

## 5. Diagram oczekiwanego zachowania

![Delegat jako parametr](Diagrams/01-delivery.svg)

## 6. Zmiany w kodzie

### src/AgentHub/ReportSender.cs

Dodajemy własny typ delegatu i zmieniamy `Send` tak, by przyjmował metodę dostarczającą:

```csharp
namespace AgentHub;

public delegate void DeliveryHandler(string report);

public class ReportSender
{
    public void Send(string report, DeliveryHandler deliveryMethod, TimeSpan duration)
    {
        "Sending report...".WriteLine(MessageType.Started);

        Thread.Sleep(duration);

        deliveryMethod(report);

        $"Report sent: {report}".WriteLine(MessageType.Success);
    }

    public static void DeliverySMS(string report) => "Delivering by SMS".WriteLine(MessageType.Info);

    public static void DeliveryTeams(string report) => "Delivering by Teams".WriteLine(MessageType.Info);
}
```

### src/AgentHub/Program.cs

Wywołanie przekazuje metodę jako argument:

```csharp
reportSender.Send(report, ReportSender.DeliverySMS, TimeSpan.FromSeconds(4));
```

Kanał e-mail zostaje na razie tam, gdzie jest: jako lambda w `Program.cs`. Możesz przekazać ją do `Send` tak samo jak metodę, pamiętając o zgodności sygnatury.

## 7. Oczekiwany rezultat

Po uruchomieniu `dotnet run --project src/AgentHub` z kanałem SMS w `Program.cs` konsola pokazuje (czasy są orientacyjne):

```
[00.003s] [#01] Sending report...
[04.009s] [#01] Delivering by SMS
[04.009s] [#01] Report sent: Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.
```

Zmiana na `DeliveryTeams` daje ten sam przebieg z komunikatem `Delivering by Teams`. Wszystko nadal wykonuje się sekwencyjnie, w jednym wątku.

## 8. Pułapki

- **Niezgodna sygnatura.** Metoda `void SendX(string report, int retries)` nie pasuje do `DeliveryHandler`. Kompilator zgłosi błąd. Delegat jest kontraktem typu: liczy się zarówno typ wyniku, jak i lista parametrów.
- **Nawiasy przy method group.** `reportSender.Send(report, ReportSender.DeliverySMS(), ...)` to błąd kompilacji. Przekazujesz wynik wywołania (`void`), a nie metodę. Potrzebna jest sama nazwa metody, bez nawiasów.
- **Symulacja.** Metody `Delivery...` tylko wypisują komunikat. Nie wysyłają niczego naprawdę, co pozwala skupić się na delegatach.

## 9. Podsumowanie

- Delegat to typ opisujący sygnaturę metody.
- Method group przekazujemy bez nawiasów.
- Delegat wywołujemy jak metodę: `deliveryMethod(report)` albo `deliveryMethod.Invoke(report)`.
- `ReportSender` nie zna konkretnego kanału. Decyzję podejmuje wywołujący.

## 10. Dalej

Lekcja 02: zastąpimy własny typ `DeliveryHandler` standardowym `Action<string>`. Zachowanie aplikacji ma pozostać bez zmian.

[Przejdź do lekcji 02 – Action](02-Action.md)
