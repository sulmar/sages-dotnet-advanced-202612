# Lekcja 02 – Action

**Projekt:** `src/AgentHub`
**Cel:** zastąpić własny typ delegatu standardowym `Action<string>` i zrozumieć, co daje i czego nie daje.

## 1. Cel lekcji

Poznasz typ `Action<T>` z biblioteki standardowej .NET. Zobaczysz, że dla prostych kontraktów nie trzeba deklarować własnych typów delegatów.

## 2. Wymaganie biznesowe

Kontrakt dostarczania raportu ma być prosty i zrozumiały dla każdego programisty .NET, bez dodatkowych deklaracji.

## 3. Zastanów się

**Pytanie:** czy musimy deklarować nowy typ, żeby przekazać metodę o sygnaturze `void (string)`?

**Odpowiedź:** nie. `Action<string>` to gotowy typ z biblioteki standardowej .NET o sygnaturze `void (string)`. Własny typ delegatu ma sens dopiero wtedy, gdy jego nazwa niesie znaczenie domenowe.

Przykład:

```csharp
// Action<string>: z sygnatury wiadomo tylko, że przyjmuje tekst
Action<string> send = ReportSender.DeliverySMS;

// Deklaracja na poziomie namespace:
public delegate void DeliveryHandler(string report);

// Użycie: nazwa mówi, że delegat dostarcza raport
DeliveryHandler deliverReport = ReportSender.DeliverySMS;
```

Oba zapisy wskazują tę samą metodę. Różni je tylko czytelność kontraktu.

## 4. Stan początkowy

Po lekcji 01 `Send` przyjmuje własny delegat:

```csharp
public delegate void DeliveryHandler(string report);

public void Send(string report, DeliveryHandler deliveryMethod, TimeSpan duration)
{
    // ...
    deliveryMethod(report);
    // ...
}
```

![Delegat własny z lekcji 01](Diagrams/01-delivery.svg)

**Stan:** działa, ale każdy nowy kontrakt wymaga osobnej deklaracji typu.

**Pytanie:** czym różni się `DeliveryHandler` od `Action<string>` dla kompilatora?

**Odpowiedź:** to dwa różne typy, więc nie da się przypisać jednego do drugiego bez konwersji. Mają jednak tę samą sygnaturę, więc method group pasuje do obu.

## 5. Diagram oczekiwanego zachowania

![Action](Diagrams/02-action.svg)

Zachowanie aplikacji się nie zmienia. Zmienia się tylko typ parametru.

## 6. Zastanów się

**Pytanie:** jeśli usuniemy `DeliveryHandler`, czy coś w `Program.cs` trzeba będzie zmienić? Dlaczego?

**Odpowiedź:** nie. Method group `ReportSender.DeliverySMS` pasuje do obu typów, bo ma tę samą sygnaturę.

## 7. Zmiany w kodzie

### src/AgentHub/ReportSender.cs

Usuwamy deklarację `public delegate void DeliveryHandler(string report);` i zmieniamy typ parametru:

```csharp
public void Send(string report, Action<string> deliveryMethod, TimeSpan duration)
{
    "Sending report...".WriteLine(MessageType.Started);

    Thread.Sleep(duration);

    deliveryMethod(report);

    $"Report sent: {report}".WriteLine(MessageType.Success);
}
```

### src/AgentHub/Program.cs

Wywołanie pozostaje bez zmian:

```csharp
reportSender.Send(report, ReportSender.DeliverySMS, TimeSpan.FromSeconds(4));
```

## 8. Oczekiwany rezultat

Wynik jest identyczny jak po lekcji 01 (czasy orientacyjne):

```
[00.004s] [#01] Sending report...
[04.009s] [#01] Delivering by SMS
[04.009s] [#01] Report sent: Rekomendujemy pilotażowe wdrożenie asystenta AI w dziale obsługi klienta.
```

## 9. Pułapki

- **`Action` nie zwraca wartości.** Metoda `string SendX(string report)` nie pasuje do `Action<string>`. Gdy potrzebujesz wyniku, sięgnij po `Func` (lekcja 03).
- **Brak parametrów.** Dla metody bez argumentów jest `Action`, a nie `Action<>`.
- **Zbyt ogólna nazwa.** `Action<string>` nie mówi, co parametr znaczy. Jeśli kontrakt ma znaczenie domenowe, rozważ własny typ albo alias `using`. W tym module zostajemy przy `Action<string>`.

## 10. Podsumowanie

- `Action<T>` to standardowy delegat dla metody `void` z jednym parametrem typu `T`.
- Zamiast deklarować `DeliveryHandler`, używamy `Action<string>`.
- Zachowanie aplikacji pozostaje takie samo.

## 11. Dalej

Lekcja 03: raport powinien być sformatowany przed dostarczeniem. Wprowadzimy `Func<string, string>`, który przekształca raport.

[Przejdź do lekcji 03 – Func](03-Func.md)
