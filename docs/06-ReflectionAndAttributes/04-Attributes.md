# Lekcja 04 – Metadane agentów

> **Cel:** zdefiniować własny atrybut z `AttributeUsage`, zastosować go do klas agentów i odczytać przez `GetCustomAttribute<T>()`.

## 1. Wymaganie biznesowe

Każdy agent ma deklarować swoją nazwę, specjalizację i domyślną dostępność. Te informacje muszą być dostępne przed utworzeniem instancji, np. do wyboru agentów w kolejnym kroku.

## 2. Stan początkowy

- Agenci są wykrywani (lekcja 02) i tworzeni (lekcja 03).
- Nie ma jeszcze żadnych metadanych o agentach.
- Klasa `RiskAgent` przechowuje `AiClient` przekazany w konstruktorze. To stan instancji, nie metadane.

## 3. Diagram

![Metadane agentów](Diagrams/04-attributes.svg)

Klasa agenta → `AgentAttribute` → nazwa / specjalizacja / dostępność.

Uwaga do diagramu: na schemacie etykieta to `Description`, a w kodzie pole nazywa się `Specialization`, zgodnie z wymaganiem („specjalizacja”).

## 4. Zmiany w kodzie

### Krok 1. Nowy plik atrybutu

Utwórz plik `src/AgentHub/Agents/AgentAttribute.cs`:

```csharp
namespace AgentHub.Agents;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = false)]
public sealed class AgentAttribute(string name, string specialization) : Attribute
{
    public string Name { get; } = name;

    public string Specialization { get; } = specialization;

    public bool Enabled { get; init; } = true;
}
```

- `AttributeUsage` ogranicza atrybut do klas i nie pozwala go powtórzyć.
- `Inherited = false` oznacza, że atrybut nie przechodzi na klasy pochodne.
- `Enabled` ma `init`, więc ustawiamy go przy tworzeniu atrybutu, a potem nie zmieniamy.

### Krok 2. Oznacz agentów atrybutem

Dodaj atrybut nad deklaracją klasy w trzech plikach.

`src/AgentHub/Agents/FinalcialAgent.cs`:

```csharp
[Agent("Financial", "Analiza kosztów i zwrotu z inwestycji")]
public class FinalcialAgent(AiClient client) : IAgent
```

`src/AgentHub/Agents/RiskAgent.cs`:

```csharp
[Agent("Risk", "Analiza ryzyka i ochrony danych")]
public class RiskAgent(AiClient client) : IAgent
```

`src/AgentHub/Agents/TechnicalAgent.cs`:

```csharp
[Agent("Technical", "Analiza techniczna i integracje")]
public class TechnicalAgent(AiClient client) : IAgent
```

Pozostałych klas (`CompositeAgent`, `CustomerFeedbackAgent`, `StatisticsAgent`) nie oznaczamy. Dzięki temu w wyniku zobaczysz, co dzieje się z brakiem metadanych.

### Krok 3. Odczytaj metadane w `Program.cs`

Upewnij się, że na początku pliku jest `using System.Reflection;` (dodane w lekcji 01). Po bloku z lekcji 03 dodaj:

```csharp
// ===== Lekcja 04 – metadane agentów =====
foreach (var agentType in agentTypes)
{
    PrintAgentMetadata(agentType);
}
```

W sekcji funkcji lokalnych dodaj metodę:

```csharp
static void PrintAgentMetadata(Type type)
{
    var attribute = type.GetCustomAttribute<AgentAttribute>();

    if (attribute is null)
    {
        $"Metadata {type.Name}: missing [Agent]".WriteLine(MessageType.Diagnostic);
        return;
    }

    $"Metadata {type.Name}: name={attribute.Name}, specialization={attribute.Specialization}, enabled={attribute.Enabled}".WriteLine(MessageType.Diagnostic);
}
```

## 5. Zastanów się

**Pytanie:** Dlaczego `Enabled` znajduje się w atrybucie, a klient `AiClient` w klasie `RiskAgent`? Oba opisują agenta.

**Odpowiedź:** `Enabled` jest taki sam dla każdej instancji klasy i znany przed jej utworzeniem, więc należy do metadanych typu. `AiClient` należy do konkretnej instancji i zależy od tego, co przekazano do konstruktora, więc jest stanem obiektu.

**Pytanie:** Co zwróci `GetCustomAttribute<AgentAttribute>()` dla klasy bez atrybutu? Jak to obsłużyć?

**Odpowiedź:** Zwróci `null`. Wynik trzeba sprawdzić przed użyciem, tak jak w `PrintAgentMetadata`, gdzie brak atrybutu jest wypisywany jako `missing [Agent]`.

## 6. Pułapki

- `GetCustomAttribute` zwraca `null`, gdy atrybutu brak. Bez sprawdzenia `null` dostaniesz `NullReferenceException`.
- `Enabled` to parametr nazwany (`[Agent("X", "Y", Enabled = false)]`), a nie parametr konstruktora. Wygląda jak argument, ale ustawia właściwość.
- `Inherited = false` oznacza, że podklasa agenta nie odziedziczy atrybutu. Jest to świadoma decyzja, bo agent to konkretna klasa, a nie hierarchia.
- Atrybut sam w sobie nie zmienia zachowania agenta. Wpływa na nie tylko kod, który go odczyta.
- Nazwa klasy atrybutu kończy się na `Attribute`, ale w użyciu piszemy `[Agent]`. Kompilator dopisuje sufiks automatycznie.

## 7. Oczekiwany rezultat

Po uruchomieniu aplikacji zobaczysz (kolejność może się różnić):

```
Metadata CompositeAgent: missing [Agent]
Metadata CustomerFeedbackAgent: missing [Agent]
Metadata FinalcialAgent: name=Financial, specialization=Analiza kosztów i zwrotu z inwestycji, enabled=True
Metadata RiskAgent: name=Risk, specialization=Analiza ryzyka i ochrony danych, enabled=True
Metadata StatisticsAgent: missing [Agent]
Metadata TechnicalAgent: name=Technical, specialization=Analiza techniczna i integracje, enabled=True
```

## 8. Podsumowanie

- Atrybut jest deklaracją metadanych przypisaną do typu. Sam nie wykonuje żadnej logiki.
- `AttributeUsage` określa, gdzie i ile razy atrybut można zastosować.
- `GetCustomAttribute<T>()` zwraca instancję atrybutu albo `null`. Zawsze sprawdź wynik.
- Metadane (klasa) i stan (instancja) to różne rzeczy. Pierwsze znamy przed utworzeniem obiektu, drugie zależą od konstruktora.

## 9. Przejście dalej

Lekcja 05 (Wybór agentów) wykorzysta te metadane do uruchamiania tylko agentów dostępnych w danym scenariuszu. Materiał do tej lekcji jest w przygotowaniu.

Wróć do [Opisu modułu](README.md), aby zobaczyć pełną listę lekcji.
