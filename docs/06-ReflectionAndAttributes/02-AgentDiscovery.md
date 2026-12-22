# Lekcja 02 – Automatyczne wykrywanie agentów

> **Cel:** przeskanować assembly przez `Assembly.GetTypes()` i odfiltrować agentów za pomocą `IsAssignableFrom`, `IsClass`, `IsAbstract` oraz `ContainsGenericParameters`.

## 1. Wymaganie biznesowe

Nowy agent ma być wykrywany automatycznie, bez dopisywania go ręcznie do listy w `Program.cs`. Wystarczy, że klasa implementuje kontrakt `IAgent`.

## 2. Stan początkowy

- Interfejs `IAgent` już istnieje w `src/AgentHub/Agents/IAgent.cs`, więc nie tworzymy go w tej lekcji.
- Agenci implementujący `IAgent` w repozytorium to: `CompositeAgent`, `CustomerFeedbackAgent`, `FinalcialAgent`, `RiskAgent`, `StatisticsAgent` i `TechnicalAgent`.
- `ReportAgent` nie implementuje `IAgent`. Jest agregatorem raportu, a nie analitykiem, więc pozostaje poza wykrywaniem.

## 3. Diagram

![Automatyczne wykrywanie agentów](Diagrams/02-agent-discovery.svg)

Assembly `AgentHub` → filtr typów `IAgent` → lista dostępnych typów agentów.

## 4. Zmiany w kodzie

Wszystkie zmiany wykonujemy w pliku `src/AgentHub/Program.cs`.

**Krok 1.** Po linii `PrintTypeInformation(financialAgent.GetType());` (z lekcji 01) dodaj blok wykrywania:

```csharp
// ===== Lekcja 02 – automatyczne wykrywanie agentów =====
var agentTypes = DiscoverAgentTypes();

foreach (var agentType in agentTypes)
{
    $"Discovered agent: {agentType.FullName}".WriteLine(MessageType.Diagnostic);
}

$"Discovered agents: {agentTypes.Count}".WriteLine(MessageType.Diagnostic);
```

**Krok 2.** W sekcji funkcji lokalnych dodaj metodę `DiscoverAgentTypes`:

```csharp
static List<Type> DiscoverAgentTypes() =>
    typeof(IAgent).Assembly.GetTypes()
        .Where(type => typeof(IAgent).IsAssignableFrom(type)
                       && type.IsClass
                       && !type.IsAbstract
                       && !type.ContainsGenericParameters)
        .ToList();
```

Pipeline analiz (`Task.WhenAll`, `CompositeAgent`) nie zmienia się. W tej lekcji nie tworzymy jeszcze instancji wykrytych typów.

## 5. Zastanów się

**Pytanie:** Dlaczego filtr zawiera `type.IsClass` i `!type.IsAbstract`, skoro `IAgent` jest interfejsem?

Podpowiedź: sprawdź, co zwraca `IsAssignableFrom` dla samego `IAgent`. Pomyśl też, czy da się utworzyć obiekt interfejsu lub klasy abstrakcyjnej. Odpowiedź przyda się w lekcji 03.

**Odpowiedź:** `IsAssignableFrom` zwraca `true` także dla samego `IAgent`, a abstrakcyjne klasy też mogą implementować ten kontrakt. `IsClass` i `!IsAbstract` odrzucają takie typy, bo nie da się z nich utworzyć obiektu.

**Pytanie:** Wynik pokazuje sześciu agentów, a nie trzech. Który z nich nie jest analitykiem, i jak byś go wykluczył?

Podpowiedź: spójrz na `CompositeAgent`. Zastanów się, czy to, że typ implementuje `IAgent`, wystarczy do jego uruchomienia jako specjalisty. Wybór agentów po metadanych to temat lekcji 04 i kolejnego modułu.

**Odpowiedź:** Najbardziej oczywisty przypadek to `CompositeAgent`: implementuje `IAgent`, ale jest agregatorem, który łączy wiele innych agentów (`params IAgent[]`), a nie analitykiem. Wykluczyć go można metadanymi, czyli oznaczać atrybutem tylko specjalistów (lekcja 04), zamiast polegać wyłącznie na `IAgent`.

## 6. Pułapki

- `IsAssignableFrom` odpowiada na pytanie „czy typ jest zgodny z kontraktem”, a nie „czy typ dziedziczy po `IAgent` bezpośrednio”. Dlatego wykrywa też agentów pośrednich i kompozyty.
- Kolejność zwracana przez `Assembly.GetTypes()` nie jest gwarantowana. Nie opieraj na niej logiki i nie zakładaj, że wynik będzie zawsze w tej samej kolejności.
- Otwarte generyki (`class Foo<T> : IAgent`) mają `ContainsGenericParameters == true`. W tym repozytorium takiej klasy nie ma, więc warunek nie zmienia wyniku. Warto go jednak zostawić, bo zabezpiecza przed przyszłymi zmianami.
- `IsAssignableFrom` jest prawdziwe także dla samego interfejsu `IAgent`, dlatego warunki `IsClass` i `!IsAbstract` są potrzebne.

## 7. Oczekiwany rezultat

Lista może wypisać typy w innej kolejności niż poniżej, bo kolejność nie jest gwarantowana:

```
Discovered agent: AgentHub.Agents.CompositeAgent
Discovered agent: AgentHub.Agents.CustomerFeedbackAgent
Discovered agent: AgentHub.Agents.FinalcialAgent
Discovered agent: AgentHub.Agents.RiskAgent
Discovered agent: AgentHub.Agents.StatisticsAgent
Discovered agent: AgentHub.Agents.TechnicalAgent
Discovered agents: 6
```

## 8. Podsumowanie

- `Assembly.GetTypes()` zwraca wszystkie typy z assembly, więc filtr musi być precyzyjny.
- `IsAssignableFrom` sprawdza zgodność z kontraktem, a `IsClass`, `IsAbstract` i `ContainsGenericParameters` odrzucają typy, których nie da się utworzyć.
- Wykrywanie oparte na kontrakcie oznacza, że nowa klasa `IAgent` pojawi się w wyniku bez zmian w `Program.cs`.

## 9. Przejście dalej

Lekcja 03 – [Dynamiczne tworzenie obiektów](03-Activation.md). Tam zamienimy wykryte typy na instancje przez `Activator.CreateInstance` i `ConstructorInfo`.
