# Lekcja 03 – Dynamiczne tworzenie obiektów

> **Cel:** utworzyć instancje wykrytych typów przez `Activator.CreateInstance` i `ConstructorInfo.Invoke`, zrozumieć różnicę między konstruktorem bezparametrowym a konstruktorem z argumentami.

## 1. Wymaganie biznesowe

Wykryte w lekcji 02 typy trzeba zamienić na obiekty, które da się wywołać (`IAgent`). Aplikacja nie powinna sama znać konkretnych klas agentów przy tworzeniu.

## 2. Stan początkowy

W repozytorium konstruktory agentów wyglądają tak:

| Typ | Konstruktor |
|---|---|
| `FinalcialAgent`, `RiskAgent`, `TechnicalAgent` | `(AiClient client)` |
| `CompositeAgent` | `(params IAgent[] agents)` |
| `CustomerFeedbackAgent` | `(string[] documents)` |
| `StatisticsAgent` | konstruktor bezparametrowy (domyślny) |

Oznacza to, że w repozytorium nie da się po prostu wywołać `Activator.CreateInstance(type)` dla każdego agenta. Większość agentów potrzebuje `AiClient`. W tej lekcji pokażemy oba podejścia i zostawimy `RiskAgent` bez zmian.

## 3. Diagram

![Dynamiczne tworzenie obiektów](Diagrams/03-activation.svg)

Typ agenta → wybór konstruktora → instancja agenta.

## 4. Zmiany w kodzie

Wszystkie zmiany wykonujemy w pliku `src/AgentHub/Program.cs`. Nie zmieniamy klas agentów ani pipeline'u analiz (`businessTeam`, `expertTeam`, `CompositeAgent`).

**Krok 1.** Po bloku z lekcji 02 (po `$"Discovered agents: ..."`) dodaj demonstrację `Activator.CreateInstance` bez argumentów:

```csharp
// ===== Lekcja 03 – dynamiczne tworzenie obiektów =====
foreach (var agentType in agentTypes)
{
    try
    {
        Activator.CreateInstance(agentType);
        $"Activator.CreateInstance(type): created {agentType.Name}".WriteLine(MessageType.Diagnostic);
    }
    catch (MissingMethodException)
    {
        $"Activator.CreateInstance(type): {agentType.Name} has no parameterless constructor".WriteLine(MessageType.Diagnostic);
    }
}
```

**Krok 2.** Utwórz listę analityków, przekazując `AiClient` do konstruktorów, które go wymagają:

```csharp
var analysts = agentTypes
    .Where(HasAiClientConstructor)
    .Select(type => CreateAgent(type, client))
    .ToList();

foreach (var analyst in analysts)
{
    $"Created agent: {analyst.GetType().Name}".WriteLine(MessageType.Diagnostic);
}
```

**Krok 3.** W sekcji funkcji lokalnych dodaj dwie metody:

```csharp
static bool HasAiClientConstructor(Type type) =>
    type.GetConstructor([typeof(AiClient)]) is not null;

static IAgent CreateAgent(Type type, AiClient client)
{
    var constructor = type.GetConstructor([typeof(AiClient)])
        ?? throw new InvalidOperationException($"{type.Name} has no constructor with AiClient.");

    return (IAgent)constructor.Invoke([client]);
}
```

Dla konstruktora z argumentami możesz też użyć przeciążenia `Activator.CreateInstance(type, client)`. Efekt jest ten sam, a wybór konstruktora nadal odbywa się przez refleksję.

## 5. Zastanów się

**Pytanie:** Co się stanie, jeśli wykryty typ nie ma konstruktora bezparametrowego, a kod wywoła `Activator.CreateInstance(type)`?

Podpowiedź: sprawdź, jaki wyjątek rzuca `Activator.CreateInstance` i z jakim komunikatem. Zastanów się, dlaczego aplikacja nie powinna zakładać, że konstruktor istnieje.

**Odpowiedź:** Metoda rzuca `MissingMethodException` z komunikatem „No parameterless constructor defined for this object.”. Dlatego aplikacja powinna najpierw sprawdzić, czy konstruktor istnieje, albo obsłużyć wyjątek, jak w kroku 1.

**Pytanie:** Dlaczego nie możemy po prostu użyć `Activator.CreateInstance(type)` dla `RiskAgent`? Co trzeba mu przekazać?

**Odpowiedź:** `RiskAgent` ma konstruktor wymagający `AiClient`. Trzeba wskazać konstruktor świadomie i przekazać argument.

## 6. Pułapki

- `Activator.CreateInstance(type)` wybiera wyłącznie publiczny konstruktor bezparametrowy. Konstruktor `params` także wymaga argumentów. Wywołanie bez nich rzuca `MissingMethodException`.
- Argumenty przekazywane do `ConstructorInfo.Invoke` to `object[]`. Jeśli typ się nie zgadza, dostaniesz wyjątek trudny do odczytania. Dlatego `GetConstructor` szuka konstruktora dokładnie z sygnaturą `(AiClient)`.
- `GetConstructor` zwraca `null`, gdy konstruktora nie ma. Sprawdzaj wynik przed użyciem albo użyj `?? throw`.
- Kolejność listy `analysts` zależy od `GetTypes()`, czyli nie jest gwarantowana. Wyniki analiz nie powinny zależeć od tej kolejności.
- Tworzenie instancji przez refleksję nie zastępuje wstrzykiwania zależności. Nie budujemy tu kontenera DI; zależności przekazujemy ręcznie.

## 7. Oczekiwany rezultat

Kolejność linii może się różnić, ale po uruchomieniu aplikacji zobaczysz podobne komunikaty:

```
Activator.CreateInstance(type): CompositeAgent has no parameterless constructor
Activator.CreateInstance(type): CustomerFeedbackAgent has no parameterless constructor
Activator.CreateInstance(type): FinalcialAgent has no parameterless constructor
Activator.CreateInstance(type): RiskAgent has no parameterless constructor
Activator.CreateInstance(type): created StatisticsAgent
Activator.CreateInstance(type): TechnicalAgent has no parameterless constructor
Created agent: FinalcialAgent
Created agent: RiskAgent
Created agent: TechnicalAgent
```

## 8. Podsumowanie

- `Activator.CreateInstance(type)` działa tylko dla publicznego konstruktora bez parametrów. Dla pozostałych typów rzuca `MissingMethodException`.
- `ConstructorInfo.Invoke(object[])` pozwala wskazać konkretny konstruktor i przekazać argumenty.
- Przed utworzeniem instancji warto sprawdzić, czy konstruktor istnieje, i dopiero wtedy go wywołać.

## 9. Przejście dalej

Lekcja 04 – [Metadane agentów](04-Attributes.md). Dodamy atrybut `AgentAttribute` z nazwą, specjalizacją i flagą dostępności. Odróżnimy metadane typu od stanu konkretnej instancji.
